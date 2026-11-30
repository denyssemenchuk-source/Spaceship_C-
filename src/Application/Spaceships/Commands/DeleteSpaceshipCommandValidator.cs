using FluentValidation;

namespace Application.Spaceships.Commands;

public class DeleteSpaceshipCommandValidator : AbstractValidator<DeleteSpaceshipCommand>
{
    public DeleteSpaceshipCommandValidator()
    {
        RuleFor(x => x.SpaceshipId).NotEmpty();
    }
}
