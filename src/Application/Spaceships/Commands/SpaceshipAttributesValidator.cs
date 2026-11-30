using FluentValidation;
using Domain.Spaceships;

namespace Application.Spaceships.Commands;

public class SpaceshipAttributesValidator : AbstractValidator<SpaceshipAttributes>
{
    public SpaceshipAttributesValidator()
    {
        RuleFor(x => x.MaxSpeedKmh!.Value).GreaterThan(0).When(x => x.MaxSpeedKmh.HasValue).WithName("MaxSpeedKmh");
        RuleFor(x => x.CrewCapacity!.Value).GreaterThan(0).When(x => x.CrewCapacity.HasValue).WithName("CrewCapacity");
        RuleFor(x => x.FuelType).MaximumLength(100);
        RuleFor(x => x.Manufacturer).MaximumLength(255);
    }
}
