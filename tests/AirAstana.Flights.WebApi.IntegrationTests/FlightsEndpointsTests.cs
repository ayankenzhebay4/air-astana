using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using AirAstana.Flights.Application.Auth.Commands.Login;
using AirAstana.Flights.Application.Flights.Commands.CreateFlight;
using AirAstana.Flights.Application.Flights.Dtos;
using AirAstana.Flights.Domain.Enums;
using FluentAssertions;

namespace AirAstana.Flights.WebApi.IntegrationTests;

public class FlightsEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    public FlightsEndpointsTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Get_returns_401_without_token()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/flights");
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Get_returns_seeded_flights_for_authenticated_user()
    {
        var client = await CreateAuthenticatedClient("user", "user");

        var response = await client.GetAsync("/api/flights");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var flights = await response.Content.ReadFromJsonAsync<List<FlightDto>>(JsonOptions);
        flights.Should().NotBeNull();
        flights!.Should().HaveCountGreaterThan(0);
        flights.Should().BeInAscendingOrder(f => f.Arrival);
    }

    [Fact]
    public async Task Get_filters_by_origin()
    {
        var client = await CreateAuthenticatedClient("user", "user");

        var response = await client.GetAsync("/api/flights?origin=ALA");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var flights = await response.Content.ReadFromJsonAsync<List<FlightDto>>(JsonOptions);
        flights!.Should().OnlyContain(f => f.Origin == "ALA");
    }

    [Fact]
    public async Task Create_returns_403_for_non_moderator()
    {
        var client = await CreateAuthenticatedClient("user", "user");
        var command = NewFlightCommand();

        var response = await client.PostAsJsonAsync("/api/flights", command);
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Create_succeeds_for_moderator()
    {
        var client = await CreateAuthenticatedClient("admin", "admin");
        var command = NewFlightCommand();

        var response = await client.PostAsJsonAsync("/api/flights", command);
        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task UpdateStatus_succeeds_for_moderator_and_invalidates_cache()
    {
        var client = await CreateAuthenticatedClient("admin", "admin");

        var createResp = await client.PostAsJsonAsync("/api/flights", NewFlightCommand("ZZ1", "ZZ2"));
        createResp.StatusCode.Should().Be(HttpStatusCode.Created);
        var newId = await createResp.Content.ReadFromJsonAsync<int>();

        var patch = await client.PatchAsync($"/api/flights/{newId}/status",
            JsonContent.Create(new { status = FlightStatus.Cancelled }));
        patch.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var listResp = await client.GetAsync($"/api/flights?origin=ZZ1");
        var list = await listResp.Content.ReadFromJsonAsync<List<FlightDto>>(JsonOptions);
        list!.Single(f => f.Id == newId).Status.Should().Be(FlightStatus.Cancelled);
    }

    [Fact]
    public async Task UpdateStatus_returns_403_for_non_moderator()
    {
        var client = await CreateAuthenticatedClient("user", "user");
        var response = await client.PatchAsync("/api/flights/1/status",
            JsonContent.Create(new { status = FlightStatus.Delayed }));
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    private async Task<HttpClient> CreateAuthenticatedClient(string username, string password)
    {
        var client = _factory.CreateClient();
        var login = await client.PostAsJsonAsync("/api/auth/login", new LoginCommand(username, password));
        login.EnsureSuccessStatusCode();
        var payload = await login.Content.ReadFromJsonAsync<LoginResponse>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", payload!.Token);
        return client;
    }

    private static CreateFlightCommand NewFlightCommand(string origin = "ALA", string destination = "NQZ")
    {
        var dep = DateTimeOffset.UtcNow.AddHours(1);
        return new CreateFlightCommand(origin, destination, dep, dep.AddHours(2), FlightStatus.InTime);
    }
}
