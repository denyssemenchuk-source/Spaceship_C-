using FluentValidation;

namespace Application.Spaceships.Commands;

public class UpdateSpaceshipCommandValidator : AbstractValidator<UpdateSpaceshipCommand>
{
    public UpdateSpaceshipCommandValidator()
    {
        RuleFor(x => x.SpaceshipId).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().Length(3, 255);
        RuleFor(x => x.Description).NotEmpty().Length(3, 500);
        RuleFor(x => x.FleetIds).NotNull().NotEmpty();
        RuleForEach(x => x.FleetIds).NotEmpty();
        RuleFor(x => x.Attributes!).SetValidator(new SpaceshipAttributesValidator()).When(x => x.Attributes is not null);
    }
}
