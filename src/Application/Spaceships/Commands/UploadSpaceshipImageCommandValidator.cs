using FluentValidation;

namespace Application.Spaceships.Commands;

public class UploadSpaceshipImageCommandValidator : AbstractValidator<UploadSpaceshipImageCommand>
{
    private const long MaxFileSizeBytes = 10 * 1024 * 1024;

    public UploadSpaceshipImageCommandValidator()
    {
        RuleFor(x => x.SpaceshipId).NotEmpty();
        RuleFor(x => x.OriginalName).NotEmpty().MaximumLength(255);
        RuleFor(x => x.Length).GreaterThan(0).WithMessage("File must not be empty.")
            .LessThanOrEqualTo(MaxFileSizeBytes).WithMessage("File must not exceed 10 MB.");
        RuleFor(x => x.Content).NotNull();
    }
}
