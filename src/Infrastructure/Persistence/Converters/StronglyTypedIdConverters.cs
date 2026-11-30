using Domain.Fleets;
using Domain.Spaceships;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Infrastructure.Persistence.Converters;

public class SpaceshipIdConverter() : ValueConverter<SpaceshipId, Guid>(
    id => id.Value,
    value => new SpaceshipId(value));

public class FleetIdConverter() : ValueConverter<FleetId, Guid>(
    id => id.Value,
    value => new FleetId(value));

public class AttachmentIdConverter() : ValueConverter<AttachmentId, Guid>(
    id => id.Value,
    value => new AttachmentId(value));
