using FluentValidation;

namespace Application.Spaceships.Commands;

public class CreateSpaceshipCommandValidator : AbstractValidator<CreateSpaceshipCommand>
{
    public CreateSpaceshipCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().Length(3, 255);
        RuleFor(x => x.Description).NotEmpty().Length(3, 500);
        RuleFor(x => x.FleetIds).NotNull().NotEmpty();
        RuleForEach(x => x.FleetIds).NotEmpty();
        RuleFor(x => x.Attributes!).SetValidator(new SpaceshipAttributesValidator()).When(x => x.Attributes is not null);
    }
}
