using Domain.Spaceships;

namespace Api.Dtos;

public record SpaceshipAttributesDto(int? MaxSpeedKmh, int? CrewCapacity, string? FuelType, string? Manufacturer)
{
    public static SpaceshipAttributesDto FromDomainModel(SpaceshipAttributes attributes)
        => new(attributes.MaxSpeedKmh, attributes.CrewCapacity, attributes.FuelType, attributes.Manufacturer);

    public SpaceshipAttributes ToDomainModel()
        => SpaceshipAttributes.New(MaxSpeedKmh, CrewCapacity, FuelType, Manufacturer);
}

public record AttachmentDto(Guid Id, string OriginalName, Guid SpaceshipId, DateTime CreatedAt)
{
    public static AttachmentDto FromDomainModel(Attachment attachment)
        => new(attachment.Id.Value, attachment.OriginalName, attachment.SpaceshipId.Value, attachment.CreatedAt);
}

public record SpaceshipDto(
    Guid Id,
    string Title,
    string Description,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    SpaceshipAttributesDto Attributes,
    IReadOnlyList<FleetDto> Fleets,
    IReadOnlyList<AttachmentDto> Images)
{
    public static SpaceshipDto FromDomainModel(Spaceship spaceship)
        => new(
            spaceship.Id.Value,
            spaceship.Title,
            spaceship.Description,
            spaceship.CreatedAt,
            spaceship.UpdatedAt,
            SpaceshipAttributesDto.FromDomainModel(spaceship.Attributes),
            spaceship.Fleets
                .Where(link => link.Fleet is not null)
                .Select(link => FleetDto.FromDomainModel(link.Fleet!))
                .OrderBy(fleet => fleet.Name)
                .ToList(),
            spaceship.Attachments.Select(AttachmentDto.FromDomainModel).ToList());
}

public record CreateSpaceshipDto(
    string Title,
    string Description,
    IReadOnlyList<Guid> FleetIds,
    SpaceshipAttributesDto? Attributes);

public record UpdateSpaceshipDto(
    Guid Id,
    string Title,
    string Description,
    IReadOnlyList<Guid> FleetIds,
    SpaceshipAttributesDto? Attributes);
