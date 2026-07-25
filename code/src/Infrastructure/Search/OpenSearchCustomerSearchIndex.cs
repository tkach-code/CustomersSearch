using Application.Abstractions.Data;
using Application.Abstractions.Search;
using Domain.Customers;
using Microsoft.EntityFrameworkCore;
using OpenSearch.Client;

namespace Infrastructure.Search;

internal sealed class OpenSearchCustomerSearchIndex(IOpenSearchClient client, IApplicationDbContext context)
    : ICustomerSearchIndex
{
    public const string IndexName = "customer_search";

    private const string NGramFilterName = "customer_search_ngram_filter";
    private const string NGramAnalyzerName = "customer_search_ngram_analyzer";

    private const int BulkBatchSize = 5000;

    private const string SelectAllSql = """
        SELECT
            "CustomerId" AS "customer_id",
            "TenantId" AS "tenant_id",
            "Type" AS "type",
            "Name" AS "name",
            COALESCE("TradingName", '') AS "trading_name",
            "CreatedDate" AS "created_date"
        FROM "CustomerSearch"
        """;

    private const string SelectByIdSql = """
        SELECT
            "CustomerId" AS "customer_id",
            "TenantId" AS "tenant_id",
            "Type" AS "type",
            "Name" AS "name",
            COALESCE("TradingName", '') AS "trading_name",
            "CreatedDate" AS "created_date"
        FROM "CustomerSearch"
        WHERE "CustomerId" = {0}
        """;

    public async Task<IReadOnlyList<CustomerSearchIndexResult>> SearchAsync(
        Guid tenantId,
        string searchTerm,
        CancellationToken cancellationToken = default)
    {
        ISearchResponse<CustomerSearchDocument> response = await client.SearchAsync<CustomerSearchDocument>(s => s
            .Index(IndexName)
            .Size(1000)
            .Sort(sort => sort.Descending(d => d.CreatedDate))
            .Query(q => q
                .Bool(b => b
                    .Filter(
                        f => f.Term(t => t.Field(d => d.TenantId).Value(tenantId)),
                        f => f.Terms(t => t.Field(d => d.Type).Terms(
                            nameof(CustomerType.Person),
                            nameof(CustomerType.Company),
                            nameof(CustomerType.School),
                            nameof(CustomerType.Government))))
                    .Must(m => m
                        .Bool(inner => inner
                            .Should(
                                sh => sh.Match(mt => mt.Field(d => d.Name).Query(searchTerm)),
                                sh => sh.Match(mt => mt.Field(d => d.TradingName).Query(searchTerm)))
                            .MinimumShouldMatch(1))))),
            cancellationToken);

        if (!response.IsValid)
        {
            if (response.ServerError?.Error?.Type == "index_not_found_exception")
            {
                return [];
            }

            throw new InvalidOperationException($"OpenSearch query failed: {response.DebugInformation}");
        }

        return response.Documents
            .Select(d => new CustomerSearchIndexResult(
                Enum.Parse<CustomerType>(d.Type),
                d.CustomerId,
                d.Name,
                d.TradingName,
                d.CreatedDate,
                d.TenantId))
            .ToList();
    }

    public async Task<int> IndexAllAsync(CancellationToken cancellationToken = default)
    {
        await EnsureIndexAsync(cancellationToken);
        await ClearAsync(cancellationToken);

        List<CustomerSearchDocument> documents = await context.Database
            .SqlQueryRaw<CustomerSearchDocument>(SelectAllSql)
            .ToListAsync(cancellationToken);

        if (documents.Count == 0)
        {
            return 0;
        }

        foreach (CustomerSearchDocument[] batch in documents.Chunk(BulkBatchSize))
        {
            BulkResponse bulkResponse = await client.BulkAsync(b => b
                .Index(IndexName)
                .IndexMany(batch, (descriptor, document) => descriptor.Id(document.CustomerId.ToString())),
                cancellationToken);

            if (!bulkResponse.IsValid || bulkResponse.Errors)
            {
                throw new InvalidOperationException($"OpenSearch bulk index failed: {bulkResponse.DebugInformation}");
            }
        }

        await client.Indices.RefreshAsync(IndexName, ct: cancellationToken);

        return documents.Count;
    }

    public async Task<int> ClearAsync(CancellationToken cancellationToken = default)
    {
        ExistsResponse existsResponse = await client.Indices.ExistsAsync(IndexName, ct: cancellationToken);

        if (!existsResponse.Exists)
        {
            return 0;
        }

        DeleteByQueryResponse response = await client.DeleteByQueryAsync<CustomerSearchDocument>(d => d
            .Index(IndexName)
            .Query(q => q.MatchAll()),
            cancellationToken);

        if (!response.IsValid)
        {
            throw new InvalidOperationException($"OpenSearch clear failed: {response.DebugInformation}");
        }

        await client.Indices.RefreshAsync(IndexName, ct: cancellationToken);

        return (int)response.Deleted;
    }

    public async Task IndexCustomerAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        await EnsureIndexAsync(cancellationToken);

        List<CustomerSearchDocument> documents = await context.Database
            .SqlQueryRaw<CustomerSearchDocument>(SelectByIdSql, customerId)
            .ToListAsync(cancellationToken);

        CustomerSearchDocument? document = documents.SingleOrDefault();

        if (document is null)
        {
            return;
        }

        IndexResponse response = await client.IndexAsync(document, d => d
            .Index(IndexName)
            .Id(document.CustomerId.ToString())
            .Refresh(OpenSearch.Net.Refresh.WaitFor),
            cancellationToken);

        if (!response.IsValid)
        {
            throw new InvalidOperationException($"OpenSearch index failed: {response.DebugInformation}");
        }
    }

    public async Task DeleteCustomerAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        DeleteResponse response = await client.DeleteAsync<CustomerSearchDocument>(
            customerId.ToString(),
            d => d.Index(IndexName).Refresh(OpenSearch.Net.Refresh.WaitFor),
            cancellationToken);

        if (!response.IsValid)
        {
            if (response.ServerError?.Error?.Type == "index_not_found_exception")
            {
                return;
            }

            throw new InvalidOperationException($"OpenSearch delete failed: {response.DebugInformation}");
        }
    }

    public async Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        ExistsResponse existsResponse = await client.Indices.ExistsAsync(IndexName, ct: cancellationToken);

        if (!existsResponse.Exists)
        {
            return 0;
        }

        CountResponse response = await client.CountAsync<CustomerSearchDocument>(
            c => c.Index(IndexName),
            cancellationToken);

        if (!response.IsValid)
        {
            throw new InvalidOperationException($"OpenSearch count failed: {response.DebugInformation}");
        }

        return (int)response.Count;
    }

    private async Task EnsureIndexAsync(CancellationToken cancellationToken)
    {
        ExistsResponse existsResponse = await client.Indices.ExistsAsync(IndexName, ct: cancellationToken);

        if (existsResponse.Exists)
        {
            return;
        }

        CreateIndexResponse createResponse = await client.Indices.CreateAsync(IndexName, c => c
            .Settings(s => s
                .Setting("index.max_ngram_diff", 15)
                .Analysis(a => a
                    .TokenFilters(tf => tf
                        .NGram(NGramFilterName, n => n
                            .MinGram(2)
                            .MaxGram(15)))
                    .Analyzers(an => an
                        .Custom(NGramAnalyzerName, ca => ca
                            .Tokenizer("standard")
                            .Filters("lowercase", NGramFilterName)))))
            .Map<CustomerSearchDocument>(m => m
                .Properties(p => p
                    .Keyword(k => k.Name(d => d.CustomerId))
                    .Keyword(k => k.Name(d => d.TenantId))
                    .Keyword(k => k.Name(d => d.Type))
                    .Text(t => t.Name(d => d.Name)
                        .Analyzer(NGramAnalyzerName)
                        .SearchAnalyzer("standard"))
                    .Text(t => t.Name(d => d.TradingName)
                        .Analyzer(NGramAnalyzerName)
                        .SearchAnalyzer("standard"))
                    .Date(d => d.Name(x => x.CreatedDate)))),
            cancellationToken);

        if (!createResponse.IsValid)
        {
            throw new InvalidOperationException($"Failed to create OpenSearch index: {createResponse.DebugInformation}");
        }
    }
}

public sealed class CustomerSearchDocument
{
    public Guid CustomerId { get; set; }
    public Guid TenantId { get; set; }
    public string Type { get; set; }
    public string Name { get; set; }
    public string TradingName { get; set; }
    public DateTime CreatedDate { get; set; }
}
