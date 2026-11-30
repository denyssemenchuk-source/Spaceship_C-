using Domain.Fleets;

namespace Api.Dtos;

public record FleetDto(Guid Id, string Name, DateTime CreatedAt)
{
    public static FleetDto FromDomainModel(Fleet fleet)
        => new(fleet.Id.Value, fleet.Name, fleet.CreatedAt);
}

public record CreateFleetDto(string Name);
