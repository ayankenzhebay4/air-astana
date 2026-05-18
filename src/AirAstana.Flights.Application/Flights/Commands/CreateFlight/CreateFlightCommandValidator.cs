using FluentValidation;

namespace AirAstana.Flights.Application.Flights.Commands.CreateFlight;

public class CreateFlightCommandValidator : AbstractValidator<CreateFlightCommand>
{
    public CreateFlightCommandValidator()
    {
        RuleFor(x => x.Origin)
            .NotEmpty()
            .MaximumLength(256);

        RuleFor(x => x.Destination)
            .NotEmpty()
            .MaximumLength(256);

        RuleFor(x => x.Departure)
            .NotEmpty();

        RuleFor(x => x.Arrival)
            .NotEmpty()
            .GreaterThan(x => x.Departure)
            .WithMessage("Arrival must be after Departure.");

        RuleFor(x => x.Status)
            .IsInEnum();
    }
}
