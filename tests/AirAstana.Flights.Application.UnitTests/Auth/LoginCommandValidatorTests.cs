using AirAstana.Flights.Application.Auth.Commands.Login;
using FluentAssertions;

namespace AirAstana.Flights.Application.UnitTests.Auth;

public class LoginCommandValidatorTests
{
    private readonly LoginCommandValidator _validator = new();

    [Fact]
    public async Task Valid_credentials_pass()
    {
        var result = await _validator.ValidateAsync(new LoginCommand("admin", "secret"));
        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("", "x")]
    [InlineData("user", "")]
    public async Task Empty_fields_fail(string username, string password)
    {
        var result = await _validator.ValidateAsync(new LoginCommand(username, password));
        result.IsValid.Should().BeFalse();
    }
}
