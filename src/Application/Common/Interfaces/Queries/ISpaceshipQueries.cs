using Domain.Spaceships;

namespace Application.Common.Interfaces.Queries;

public interface ISpaceshipQueries
{
    /// <summary>Returns all spaceships with their assigned fleets and attachments.</summary>
    Task<IReadOnlyList<Spaceship>> GetAll(CancellationToken cancellationToken);
}
