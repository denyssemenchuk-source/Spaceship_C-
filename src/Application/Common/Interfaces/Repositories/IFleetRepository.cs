using Domain.Fleets;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories;

public interface IFleetRepository
{
    Task<Option<Fleet>> GetByName(string name, CancellationToken cancellationToken);
    Task<IReadOnlyList<Fleet>> GetByIds(IReadOnlyCollection<FleetId> ids, CancellationToken cancellationToken);
    Task<Fleet> Add(Fleet fleet, CancellationToken cancellationToken);
}
