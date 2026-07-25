using System.Net;
using System.Net.Http.Json;

namespace IntegrationTests.Todos;

public sealed class TodosTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    private sealed record TodoDto(Guid Id, Guid UserId, string Description, bool IsCompleted);

    private sealed record CreateTodoResponseDto(Guid Id);

    private sealed record CopyTodoResponseDto(Guid Id);

    [Fact]
    public async Task GetTodo_Should_ReturnUnauthorized_WhenTokenIsMissing()
    {
        HttpResponseMessage response = await HttpClient.GetAsync($"todos/{Guid.NewGuid()}");

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task CreateTodo_Should_PersistTodo_ThatCanBeRetrievedById()
    {
        (Guid userId, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);

        var createRequest = new
        {
            userId,
            description = "Integration test todo",
            labels = new[] { "integration" },
            priority = 2
        };

        HttpResponseMessage createResponse = await HttpClient.PostAsJsonAsync("todos", createRequest);

        createResponse.EnsureSuccessStatusCode();
        CreateTodoResponseDto? createdTodo = await createResponse.Content.ReadFromJsonAsync<CreateTodoResponseDto>();
        Guid todoId = createdTodo!.Id;
        todoId.ShouldNotBe(Guid.Empty);

        HttpResponseMessage getResponse = await HttpClient.GetAsync($"todos/{todoId}");
        getResponse.EnsureSuccessStatusCode();

        TodoDto? todo = await getResponse.Content.ReadFromJsonAsync<TodoDto>();
        todo!.Id.ShouldBe(todoId);
        todo.UserId.ShouldBe(userId);
        todo.Description.ShouldBe("Integration test todo");
        todo.IsCompleted.ShouldBeFalse();
    }

    [Fact]
    public async Task CompleteTodo_Should_MarkTodoAsCompleted()
    {
        (Guid userId, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);

        var createRequest = new
        {
            userId,
            description = "Todo to complete",
            labels = Array.Empty<string>(),
            priority = 1
        };
        HttpResponseMessage createResponse = await HttpClient.PostAsJsonAsync("todos", createRequest);
        createResponse.EnsureSuccessStatusCode();
        CreateTodoResponseDto? createdTodo = await createResponse.Content.ReadFromJsonAsync<CreateTodoResponseDto>();
        Guid todoId = createdTodo!.Id;

        HttpResponseMessage completeResponse = await HttpClient.PutAsync($"todos/{todoId}/complete", null);

        completeResponse.EnsureSuccessStatusCode();

        HttpResponseMessage getResponse = await HttpClient.GetAsync($"todos/{todoId}");
        getResponse.EnsureSuccessStatusCode();
        TodoDto? todo = await getResponse.Content.ReadFromJsonAsync<TodoDto>();
        todo!.IsCompleted.ShouldBeTrue();
    }

    [Fact]
    public async Task CopyTodo_Should_CreateNewTodoWithSameDescription()
    {
        (Guid userId, AccessTokens tokens) = await RegisterAndLoginAsync();
        Authenticate(tokens.AccessToken);

        var createRequest = new
        {
            userId,
            description = "Todo to copy",
            labels = new[] { "original" },
            priority = 1
        };
        HttpResponseMessage createResponse = await HttpClient.PostAsJsonAsync("todos", createRequest);
        createResponse.EnsureSuccessStatusCode();
        CreateTodoResponseDto? createdTodo = await createResponse.Content.ReadFromJsonAsync<CreateTodoResponseDto>();
        Guid todoId = createdTodo!.Id;

        var copyRequest = new { userId, todoId };

        HttpResponseMessage copyResponse = await HttpClient.PostAsJsonAsync($"todos/{todoId}/copy", copyRequest);

        copyResponse.EnsureSuccessStatusCode();
        CopyTodoResponseDto? copiedTodo = await copyResponse.Content.ReadFromJsonAsync<CopyTodoResponseDto>();
        copiedTodo!.Id.ShouldNotBe(Guid.Empty);
        copiedTodo.Id.ShouldNotBe(todoId);

        HttpResponseMessage getResponse = await HttpClient.GetAsync($"todos/{copiedTodo.Id}");
        getResponse.EnsureSuccessStatusCode();
        TodoDto? todo = await getResponse.Content.ReadFromJsonAsync<TodoDto>();
        todo!.Id.ShouldBe(copiedTodo.Id);
        todo.Description.ShouldBe("Todo to copy");
        todo.IsCompleted.ShouldBeFalse();
    }
}
