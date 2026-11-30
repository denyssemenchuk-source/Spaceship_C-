using Domain.Fleets;
using LanguageExt;

namespace Application.Common.Interfaces.Queries;

public interface IFleetQueries
{
    Task<Option<Fleet>> GetById(FleetId id, CancellationToken cancellationToken);
}
