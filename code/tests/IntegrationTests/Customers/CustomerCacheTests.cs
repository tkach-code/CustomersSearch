using System.Net.Http.Json;
using Application.Abstractions.Messaging;
using Application.Customers.SyncCustomer;
using Microsoft.Extensions.DependencyInjection;
using SharedKernel;

namespace IntegrationTests.Customers;

public sealed class CustomerCacheTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    private sealed record PersonDto(Guid Id, Guid TenantId, string Status, string FirstName, string LastName);

    private sealed record CreatePersonResponseDto(Guid Id);

    [Fact]
    public async Task GetPersonById_Should_ServeStaleCachedValue_UntilSyncCustomerCommandInvalidatesIt()
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);
        var tenantId = Guid.NewGuid();

        HttpResponseMessage createResponse = await HttpClient.PostAsJsonAsync("customers/persons", new
        {
            tenantId,
            status = "Active",
            firstName = "Ada",
            lastName = "Lovelace"
        });
        createResponse.EnsureSuccessStatusCode();
        CreatePersonResponseDto? created = await createResponse.Content.ReadFromJsonAsync<CreatePersonResponseDto>();
        Guid personId = created!.Id;

        PersonDto? firstRead = await GetPersonAsync(personId, tenantId);
        firstRead!.FirstName.ShouldBe("Ada");

        HttpResponseMessage updateResponse = await HttpClient.PutAsJsonAsync(
            $"customers/persons/{personId}?tenantId={tenantId}",
            new { status = "Active", firstName = "Grace", lastName = "Hopper" });
        updateResponse.EnsureSuccessStatusCode();

        PersonDto? staleRead = await GetPersonAsync(personId, tenantId);

        staleRead!.FirstName.ShouldBe("Ada");

        using IServiceScope scope = Services.CreateScope();
        ICommandHandler<SyncCustomerCommand, SyncCustomerResponse> handler = scope.ServiceProvider
            .GetRequiredService<ICommandHandler<SyncCustomerCommand, SyncCustomerResponse>>();
        await handler.Handle(
            new SyncCustomerCommand(personId, CustomerSyncEventType.Updated), CancellationToken.None);

        PersonDto? freshRead = await GetPersonAsync(personId, tenantId);

        freshRead!.FirstName.ShouldBe("Grace");
        freshRead.LastName.ShouldBe("Hopper");
    }

    [Fact]
    public async Task GetPersons_Should_ServeStaleCachedList_UntilTenantWideTagInvalidatesIt()
    {
        (_, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);
        var tenantId = Guid.NewGuid();

        HttpResponseMessage firstCreateResponse = await HttpClient.PostAsJsonAsync("customers/persons", new
        {
            tenantId,
            status = "Active",
            firstName = "Ada",
            lastName = "Lovelace"
        });
        firstCreateResponse.EnsureSuccessStatusCode();

        List<PersonDto>? firstRead = await GetPersonsAsync(tenantId);
        firstRead.ShouldNotBeNull();
        firstRead.Count.ShouldBe(1);

        HttpResponseMessage secondCreateResponse = await HttpClient.PostAsJsonAsync("customers/persons", new
        {
            tenantId,
            status = "Active",
            firstName = "Grace",
            lastName = "Hopper"
        });
        secondCreateResponse.EnsureSuccessStatusCode();
        CreatePersonResponseDto? secondPerson =
            await secondCreateResponse.Content.ReadFromJsonAsync<CreatePersonResponseDto>();

        List<PersonDto>? staleRead = await GetPersonsAsync(tenantId);

        staleRead!.Count.ShouldBe(1);

        using IServiceScope scope = Services.CreateScope();
        ICommandHandler<SyncCustomerCommand, SyncCustomerResponse> handler = scope.ServiceProvider
            .GetRequiredService<ICommandHandler<SyncCustomerCommand, SyncCustomerResponse>>();
        await handler.Handle(
            new SyncCustomerCommand(secondPerson!.Id, CustomerSyncEventType.Created), CancellationToken.None);

        List<PersonDto>? freshRead = await GetPersonsAsync(tenantId);

        freshRead!.Count.ShouldBe(2);
    }

    private async Task<PersonDto?> GetPersonAsync(Guid personId, Guid tenantId)
    {
        HttpResponseMessage response = await HttpClient.GetAsync($"customers/persons/{personId}?tenantId={tenantId}");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<PersonDto>();
    }

    private async Task<List<PersonDto>?> GetPersonsAsync(Guid tenantId)
    {
        HttpResponseMessage response = await HttpClient.GetAsync($"customers/persons?tenantId={tenantId}");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<PersonDto>>();
    }
}
