using Domain.Spaceships;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories;

public interface ISpaceshipRepository
{
    Task<Option<Spaceship>> GetById(SpaceshipId id, CancellationToken cancellationToken);
    Task<Option<Spaceship>> GetByTitle(string title, CancellationToken cancellationToken);
    Task<Spaceship> Add(Spaceship spaceship, CancellationToken cancellationToken);
    Task<Spaceship> Update(Spaceship spaceship, CancellationToken cancellationToken);
    Task Delete(Spaceship spaceship, CancellationToken cancellationToken);
    Task<Attachment> AddAttachment(Attachment attachment, CancellationToken cancellationToken);
    Task DeleteAttachment(Attachment attachment, CancellationToken cancellationToken);
}
