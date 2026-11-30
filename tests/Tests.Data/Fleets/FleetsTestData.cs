using Api.Dtos;
using Domain.Fleets;

namespace Tests.Data.Fleets;

public static class FleetsTestData
{
    public static Fleet AlphaFleet() => Fleet.New(FleetId.New(), "Alpha Fleet");

    public static Fleet BetaFleet() => Fleet.New(FleetId.New(), "Beta Fleet");

    public static Fleet GammaFleet() => Fleet.New(FleetId.New(), "Gamma Fleet");

    public static CreateFleetDto CreateFleetRequest(string name = "Delta Fleet") => new(name);
}
