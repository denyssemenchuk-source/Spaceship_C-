using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Fleets;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class FleetRepository(ApplicationDbContext context) : IFleetRepository, IFleetQueries
{
    public async Task<Option<Fleet>> GetById(FleetId id, CancellationToken cancellationToken)
    {
        var entity = await context.Fleets.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        return entity ?? Option<Fleet>.None;
    }

    public async Task<Option<Fleet>> GetByName(string name, CancellationToken cancellationToken)
    {
        var normalised = name.ToLower();
        var entity = await context.Fleets.FirstOrDefaultAsync(x => x.Name.ToLower() == normalised, cancellationToken);
        return entity ?? Option<Fleet>.None;
    }

    public async Task<IReadOnlyList<Fleet>> GetByIds(IReadOnlyCollection<FleetId> ids, CancellationToken cancellationToken)
    {
        var idList = ids.ToList();
        return await context.Fleets.Where(x => idList.Contains(x.Id)).ToListAsync(cancellationToken);
    }

    public async Task<Fleet> Add(Fleet fleet, CancellationToken cancellationToken)
    {
        await context.Fleets.AddAsync(fleet, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return fleet;
    }
}
