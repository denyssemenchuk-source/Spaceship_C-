using System.Net;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.Fleets;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Fleets;
using Xunit;

namespace Api.Tests.Integration.Fleets;

[Collection(IntegrationTestCollection.Name)]
public class FleetsControllerTests(IntegrationTestWebFactory factory) : BaseIntegrationTest(factory)
{
    private readonly Fleet _existingFleet = FleetsTestData.AlphaFleet();

    [Fact]
    public async Task CreateFleet_ShouldReturnCreated_AndPersistRow()
    {
        var request = FleetsTestData.CreateFleetRequest("Delta Fleet");

        var response = await Client.PostAsJsonAsync("/fleets", request);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var dto = await response.Content.ReadFromJsonAsync<FleetDto>();
        dto.Should().NotBeNull();
        dto!.Name.Should().Be("Delta Fleet");

        var row = await Context.Fleets.AsNoTracking().SingleOrDefaultAsync(x => x.Id == new FleetId(dto.Id));
        row.Should().NotBeNull();
        row!.Name.Should().Be("Delta Fleet");
        row.CreatedAt.Kind.Should().Be(DateTimeKind.Utc);
    }

    [Theory]
    [InlineData("Alpha Fleet")]
    [InlineData("ALPHA FLEET")]
    public async Task CreateFleet_WithExistingName_ShouldReturnConflict(string name)
    {
        var response = await Client.PostAsJsonAsync("/fleets", FleetsTestData.CreateFleetRequest(name));

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        (await Context.Fleets.CountAsync()).Should().Be(1);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateFleet_WithEmptyName_ShouldReturnBadRequest(string name)
    {
        var response = await Client.PostAsJsonAsync("/fleets", FleetsTestData.CreateFleetRequest(name));

        await AssertValidationProblem(response);
    }

    [Fact]
    public async Task CreateFleet_WithTooLongName_ShouldReturnBadRequest()
    {
        var response = await Client.PostAsJsonAsync("/fleets", FleetsTestData.CreateFleetRequest(new string('a', 256)));

        await AssertValidationProblem(response);
    }

    [Fact]
    public async Task CreateFleet_WithMissingBody_ShouldReturnBadRequest()
    {
        var response = await Client.PostAsJsonAsync("/fleets", new { });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetFleet_Existing_ShouldReturnOkWithData()
    {
        var response = await Client.GetAsync($"/fleets/{_existingFleet.Id.Value}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var dto = await response.Content.ReadFromJsonAsync<FleetDto>();
        dto.Should().NotBeNull();
        dto!.Id.Should().Be(_existingFleet.Id.Value);
        dto.Name.Should().Be(_existingFleet.Name);
    }

    [Fact]
    public async Task GetFleet_Unknown_ShouldReturnNotFound()
    {
        var response = await Client.GetAsync($"/fleets/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetFleet_WithEmptyId_ShouldReturnBadRequest()
    {
        var response = await Client.GetAsync($"/fleets/{Guid.Empty}");

        await AssertValidationProblem(response);
    }

    public override async Task InitializeAsync()
    {
        await base.InitializeAsync();

        await Context.Fleets.AddAsync(_existingFleet);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    private static async Task AssertValidationProblem(HttpResponseMessage response)
    {
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        problem.Should().NotBeNull();
        problem!.Errors.Should().NotBeEmpty();
    }
}
