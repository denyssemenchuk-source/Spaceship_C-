using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Spaceships;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class SpaceshipRepository(ApplicationDbContext context) : ISpaceshipRepository, ISpaceshipQueries
{
    public async Task<IReadOnlyList<Spaceship>> GetAll(CancellationToken cancellationToken)
    {
        return await context.Spaceships
            .AsNoTracking()
            .Include(x => x.Fleets).ThenInclude(x => x.Fleet)
            .Include(x => x.Attachments)
            .AsSplitQuery()
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Option<Spaceship>> GetById(SpaceshipId id, CancellationToken cancellationToken)
    {
        var entity = await context.Spaceships
            .Include(x => x.Fleets).ThenInclude(x => x.Fleet)
            .Include(x => x.Attachments)
            .AsSplitQuery()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity ?? Option<Spaceship>.None;
    }

    public async Task<Option<Spaceship>> GetByTitle(string title, CancellationToken cancellationToken)
    {
        var normalised = title.ToLower();
        var entity = await context.Spaceships
            .FirstOrDefaultAsync(x => x.Title.ToLower() == normalised, cancellationToken);

        return entity ?? Option<Spaceship>.None;
    }

    public async Task<Spaceship> Add(Spaceship spaceship, CancellationToken cancellationToken)
    {
        await context.Spaceships.AddAsync(spaceship, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return spaceship;
    }

    public async Task<Spaceship> Update(Spaceship spaceship, CancellationToken cancellationToken)
    {
        // The entity is tracked (loaded through this context), so EF detects the changes itself.
        await context.SaveChangesAsync(cancellationToken);
        return spaceship;
    }

    public async Task Delete(Spaceship spaceship, CancellationToken cancellationToken)
    {
        context.Spaceships.Remove(spaceship);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<Attachment> AddAttachment(Attachment attachment, CancellationToken cancellationToken)
    {
        await context.Attachments.AddAsync(attachment, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return attachment;
    }

    public async Task DeleteAttachment(Attachment attachment, CancellationToken cancellationToken)
    {
        context.Attachments.Remove(attachment);
        await context.SaveChangesAsync(cancellationToken);
    }
}
