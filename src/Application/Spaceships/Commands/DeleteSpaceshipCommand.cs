using Application.Common.Interfaces.Repositories;
using Application.Spaceships.Exceptions;
using Domain.Spaceships;
using LanguageExt;
using MediatR;

namespace Application.Spaceships.Commands;

public record DeleteSpaceshipCommand : IRequest<Either<SpaceshipException, Spaceship>>
{
    public required Guid SpaceshipId { get; init; }
}

public class DeleteSpaceshipCommandHandler(ISpaceshipRepository repository)
    : IRequestHandler<DeleteSpaceshipCommand, Either<SpaceshipException, Spaceship>>
{
    public async Task<Either<SpaceshipException, Spaceship>> Handle(DeleteSpaceshipCommand request, CancellationToken cancellationToken)
    {
        var spaceshipId = new SpaceshipId(request.SpaceshipId);

        try
        {
            var existing = await repository.GetById(spaceshipId, cancellationToken);

            return await existing.Match(
                spaceship => DeleteEntity(spaceship, cancellationToken),
                () => Task.FromResult<Either<SpaceshipException, Spaceship>>(new SpaceshipNotFoundException(spaceshipId)));
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return new SpaceshipUnhandledException(spaceshipId, exception);
        }
    }

    // Links and attachments are removed by cascade.
    private async Task<Either<SpaceshipException, Spaceship>> DeleteEntity(Spaceship spaceship, CancellationToken cancellationToken)
    {
        await repository.Delete(spaceship, cancellationToken);
        return spaceship;
    }
}
