using System.Net;
using System.Net.Http.Json;
using AirAstana.Flights.Application.Auth.Commands.Login;
using FluentAssertions;

namespace AirAstana.Flights.WebApi.IntegrationTests;

public class AuthEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AuthEndpointsTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Login_returns_token_for_seeded_admin()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login", new LoginCommand("admin", "admin"));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var payload = await response.Content.ReadFromJsonAsync<LoginResponse>();
        payload!.Token.Should().NotBeNullOrEmpty();
        payload.Role.Should().Be("Moderator");
    }

    [Fact]
    public async Task Login_returns_401_for_invalid_credentials()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login", new LoginCommand("admin", "wrong"));
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Login_returns_400_when_username_empty()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login", new LoginCommand("", "admin"));
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
