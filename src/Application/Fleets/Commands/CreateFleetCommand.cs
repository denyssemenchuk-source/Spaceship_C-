using Application.Common.Interfaces.Repositories;
using Application.Fleets.Exceptions;
using Domain.Fleets;
using LanguageExt;
using MediatR;

namespace Application.Fleets.Commands;

public record CreateFleetCommand : IRequest<Either<FleetException, Fleet>>
{
    public required string Name { get; init; }
}

public class CreateFleetCommandHandler(IFleetRepository repository)
    : IRequestHandler<CreateFleetCommand, Either<FleetException, Fleet>>
{
    public async Task<Either<FleetException, Fleet>> Handle(CreateFleetCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var existing = await repository.GetByName(request.Name, cancellationToken);

            return await existing.Match(
                fleet => Task.FromResult<Either<FleetException, Fleet>>(new FleetAlreadyExistsException(fleet.Id)),
                () => CreateEntity(request, cancellationToken));
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return new FleetUnhandledException(FleetId.Empty(), exception);
        }
    }

    private async Task<Either<FleetException, Fleet>> CreateEntity(CreateFleetCommand request, CancellationToken cancellationToken)
    {
        var fleet = Fleet.New(FleetId.New(), request.Name);
        return await repository.Add(fleet, cancellationToken);
    }
}
