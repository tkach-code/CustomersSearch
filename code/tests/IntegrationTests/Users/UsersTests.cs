using System.Net;
using System.Net.Http.Json;

namespace IntegrationTests.Users;

public sealed class UsersTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    [Fact]
    public async Task Register_Should_ReturnUserId()
    {
        Guid userId = await RegisterUserAsync(UniqueEmail());

        userId.ShouldNotBe(Guid.Empty);
    }

    [Fact]
    public async Task Register_Should_ReturnIdAndEmail()
    {
        string email = UniqueEmail();
        var request = new
        {
            email,
            firstName = "Test",
            lastName = "User",
            password = "Password123"
        };

        HttpResponseMessage response = await HttpClient.PostAsJsonAsync("users/register", request);

        response.EnsureSuccessStatusCode();
        RegisteredUser? registeredUser = await response.Content.ReadFromJsonAsync<RegisteredUser>();
        registeredUser!.Id.ShouldNotBe(Guid.Empty);
        registeredUser.Email.ShouldBe(email);
    }

    [Fact]
    public async Task Login_Should_ReturnAccessAndRefreshTokens()
    {
        string email = UniqueEmail();
        await RegisterUserAsync(email);

        AccessTokens tokens = await LoginAsync(email);

        tokens.AccessToken.ShouldNotBeNullOrWhiteSpace();
        tokens.RefreshToken.ShouldNotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task Login_Should_ReturnProblem_WhenPasswordIsInvalid()
    {
        string email = UniqueEmail();
        await RegisterUserAsync(email);

        HttpResponseMessage response = await HttpClient.PostAsJsonAsync(
            "users/login",
            new { email, password = "WrongPassword1" });

        response.IsSuccessStatusCode.ShouldBeFalse();
    }

    [Fact]
    public async Task RefreshToken_Should_ReturnNewTokens()
    {
        string email = UniqueEmail();
        await RegisterUserAsync(email);
        AccessTokens tokens = await LoginAsync(email);

        HttpResponseMessage response = await HttpClient.PostAsJsonAsync(
            "users/refresh-token",
            new { refreshToken = tokens.RefreshToken });

        response.EnsureSuccessStatusCode();
        AccessTokens? rotated = await response.Content.ReadFromJsonAsync<AccessTokens>();
        rotated!.AccessToken.ShouldNotBeNullOrWhiteSpace();
        rotated.RefreshToken.ShouldNotBe(tokens.RefreshToken);
    }

    [Fact]
    public async Task RefreshToken_Should_ReturnProblem_WhenTokenIsInvalid()
    {
        HttpResponseMessage response = await HttpClient.PostAsJsonAsync(
            "users/refresh-token",
            new { refreshToken = "this-token-does-not-exist" });

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }
}
