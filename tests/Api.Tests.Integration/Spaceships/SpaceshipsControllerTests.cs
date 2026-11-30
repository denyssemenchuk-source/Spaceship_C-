using System.Net;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.Fleets;
using Domain.Spaceships;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Fleets;
using Tests.Data.Spaceships;
using Xunit;

namespace Api.Tests.Integration.Spaceships;

[Collection(IntegrationTestCollection.Name)]
public class SpaceshipsControllerTests(IntegrationTestWebFactory factory) : BaseIntegrationTest(factory)
{
    private readonly Fleet _alpha = FleetsTestData.AlphaFleet();
    private readonly Fleet _beta = FleetsTestData.BetaFleet();
    private readonly Fleet _gamma = FleetsTestData.GammaFleet();
    private Spaceship _enterprise = null!;

    // ---------- List ----------

    [Fact]
    public async Task GetSpaceships_ShouldReturnOk_WithAssignedFleetsIncluded()
    {
        var response = await Client.GetAsync("/spaceships");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var spaceships = await response.Content.ReadFromJsonAsync<List<SpaceshipDto>>();
        spaceships.Should().ContainSingle();

        var dto = spaceships![0];
        dto.Id.Should().Be(_enterprise.Id.Value);
        dto.Title.Should().Be(_enterprise.Title);
        dto.Fleets.Select(x => x.Name).Should().BeEquivalentTo(_alpha.Name, _beta.Name);
        dto.Attributes.CrewCapacity.Should().Be(430);
    }

    // ---------- Create ----------

    [Fact]
    public async Task CreateSpaceship_ShouldReturnCreated_AndPersistItemLinksAndAttributes()
    {
        var request = SpaceshipsTestData.CreateSpaceshipRequest([_beta.Id.Value, _gamma.Id.Value]);

        var response = await Client.PostAsJsonAsync("/spaceships", request);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var dto = await response.Content.ReadFromJsonAsync<SpaceshipDto>();
        dto.Should().NotBeNull();
        dto!.Fleets.Should().HaveCount(2);

        var row = await Context.Spaceships.AsNoTracking()
            .Include(x => x.Fleets)
            .SingleAsync(x => x.Id == new SpaceshipId(dto.Id));

        row.Title.Should().Be(request.Title);
        row.Description.Should().Be(request.Description);
        row.CreatedAt.Kind.Should().Be(DateTimeKind.Utc);
        row.UpdatedAt.Should().BeNull();
        row.Fleets.Select(x => x.FleetId).Should().BeEquivalentTo([_beta.Id, _gamma.Id]);
        row.Attributes.MaxSpeedKmh.Should().Be(request.Attributes!.MaxSpeedKmh);
        row.Attributes.CrewCapacity.Should().Be(request.Attributes.CrewCapacity);
        row.Attributes.FuelType.Should().Be(request.Attributes.FuelType);
        row.Attributes.Manufacturer.Should().Be(request.Attributes.Manufacturer);
    }

    [Fact]
    public async Task CreateSpaceship_ShouldSendNotification()
    {
        var request = SpaceshipsTestData.CreateSpaceshipRequest([_alpha.Id.Value]);

        var response = await Client.PostAsJsonAsync("/spaceships", request);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var dto = await response.Content.ReadFromJsonAsync<SpaceshipDto>();
        Notifications.SentForSpaceships.Should().ContainSingle().Which.Value.Should().Be(dto!.Id);
    }

    [Fact]
    public async Task CreateSpaceship_WithoutAttributes_ShouldPersistEmptyAttributes()
    {
        var request = new CreateSpaceshipDto("NCC-2000", "Ship without attributes", [_alpha.Id.Value], null);

        var response = await Client.PostAsJsonAsync("/spaceships", request);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var dto = await response.Content.ReadFromJsonAsync<SpaceshipDto>();
        var row = await Context.Spaceships.AsNoTracking().SingleAsync(x => x.Id == new SpaceshipId(dto!.Id));
        row.Attributes.Should().NotBeNull();
        row.Attributes.MaxSpeedKmh.Should().BeNull();
        row.Attributes.CrewCapacity.Should().BeNull();
    }

    [Fact]
    public async Task CreateSpaceship_WithUnknownFleet_ShouldReturnNotFound_NamingMissingIds()
    {
        var missing1 = Guid.NewGuid();
        var missing2 = Guid.NewGuid();
        var request = SpaceshipsTestData.CreateSpaceshipRequest([_alpha.Id.Value, missing1, missing2]);

        var response = await Client.PostAsJsonAsync("/spaceships", request);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        var body = await response.Content.ReadAsStringAsync();
        body.Should().Contain(missing1.ToString()).And.Contain(missing2.ToString());
        body.Should().NotContain(_alpha.Id.Value.ToString());
        (await Context.Spaceships.CountAsync()).Should().Be(1);
        Notifications.SentForSpaceships.Should().BeEmpty();
    }

    [Theory]
    [InlineData("NCC-1701")]
    [InlineData("ncc-1701")]
    public async Task CreateSpaceship_WithExistingTitle_ShouldReturnConflict(string title)
    {
        var request = SpaceshipsTestData.CreateSpaceshipRequest([_alpha.Id.Value], title: title);

        var response = await Client.PostAsJsonAsync("/spaceships", request);

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        (await Context.Spaceships.CountAsync()).Should().Be(1);
        Notifications.SentForSpaceships.Should().BeEmpty();
    }

    [Theory]
    [InlineData("ab", "Valid description", "valid")]
    [InlineData("", "Valid description", "valid")]
    [InlineData("Valid title", "ab", "valid")]
    [InlineData("Valid title", "", "valid")]
    [InlineData("Valid title", "Valid description", "empty")]
    [InlineData("Valid title", "Valid description", "emptyGuid")]
    public async Task CreateSpaceship_WithInvalidInput_ShouldReturnBadRequest(string title, string description, string fleets)
    {
        IReadOnlyList<Guid> fleetIds = fleets switch
        {
            "empty" => [],
            "emptyGuid" => [Guid.Empty],
            _ => [_alpha.Id.Value]
        };

        var response = await Client.PostAsJsonAsync("/spaceships", new CreateSpaceshipDto(title, description, fleetIds, null));

        await AssertValidationProblem(response);
    }

    [Fact]
    public async Task CreateSpaceship_WithTooLongTitleOrDescription_ShouldReturnBadRequest()
    {
        var longTitle = SpaceshipsTestData.CreateSpaceshipRequest([_alpha.Id.Value], title: new string('t', 256));
        var longDescription = SpaceshipsTestData.CreateSpaceshipRequest([_alpha.Id.Value], description: new string('d', 501));

        await AssertValidationProblem(await Client.PostAsJsonAsync("/spaceships", longTitle));
        await AssertValidationProblem(await Client.PostAsJsonAsync("/spaceships", longDescription));
    }

    [Fact]
    public async Task CreateSpaceship_WithInvalidAttributes_ShouldReturnBadRequest()
    {
        var request = SpaceshipsTestData.CreateSpaceshipRequest(
            [_alpha.Id.Value],
            attributes: new SpaceshipAttributesDto(-5, 0, null, null));

        await AssertValidationProblem(await Client.PostAsJsonAsync("/spaceships", request));
    }

    // ---------- Update ----------

    [Fact]
    public async Task UpdateSpaceship_ShouldReturnOk_AndResyncFleetLinks()
    {
        // Enterprise is currently in alpha + beta; move it to beta + gamma.
        var request = SpaceshipsTestData.UpdateSpaceshipRequest(
            _enterprise.Id.Value,
            [_beta.Id.Value, _gamma.Id.Value],
            title: "NCC-1701-A",
            description: "Refit flagship explorer");

        var response = await Client.PutAsJsonAsync("/spaceships", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var dto = await response.Content.ReadFromJsonAsync<SpaceshipDto>();
        dto!.Fleets.Select(x => x.Name).Should().BeEquivalentTo(_beta.Name, _gamma.Name);

        var row = await Context.Spaceships.AsNoTracking()
            .Include(x => x.Fleets)
            .SingleAsync(x => x.Id == _enterprise.Id);

        row.Title.Should().Be("NCC-1701-A");
        row.Description.Should().Be("Refit flagship explorer");
        row.UpdatedAt.Should().NotBeNull();
        row.UpdatedAt!.Value.Kind.Should().Be(DateTimeKind.Utc);
        row.Attributes.MaxSpeedKmh.Should().Be(request.Attributes!.MaxSpeedKmh);
        row.Attributes.CrewCapacity.Should().Be(request.Attributes.CrewCapacity);
        row.Attributes.Manufacturer.Should().BeNull();

        // removed group is gone, new group is linked, kept group stays
        row.Fleets.Select(x => x.FleetId).Should().BeEquivalentTo([_beta.Id, _gamma.Id]);
        (await Context.SpaceshipFleets.CountAsync()).Should().Be(2);
    }

    [Fact]
    public async Task UpdateSpaceship_KeepingOwnTitle_ShouldReturnOk()
    {
        var request = SpaceshipsTestData.UpdateSpaceshipRequest(_enterprise.Id.Value, [_alpha.Id.Value], title: _enterprise.Title);

        var response = await Client.PutAsJsonAsync("/spaceships", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task UpdateSpaceship_WithUnknownFleet_ShouldReturnNotFound_AndRollBack()
    {
        var request = SpaceshipsTestData.UpdateSpaceshipRequest(
            _enterprise.Id.Value,
            [_gamma.Id.Value, Guid.NewGuid()],
            title: "Should not be saved");

        var response = await Client.PutAsJsonAsync("/spaceships", request);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var row = await Context.Spaceships.AsNoTracking()
            .Include(x => x.Fleets)
            .SingleAsync(x => x.Id == _enterprise.Id);
        row.Title.Should().Be(_enterprise.Title);
        row.UpdatedAt.Should().BeNull();
        row.Fleets.Select(x => x.FleetId).Should().BeEquivalentTo([_alpha.Id, _beta.Id]);
    }

    [Fact]
    public async Task UpdateSpaceship_Unknown_ShouldReturnNotFound()
    {
        var request = SpaceshipsTestData.UpdateSpaceshipRequest(Guid.NewGuid(), [_alpha.Id.Value]);

        var response = await Client.PutAsJsonAsync("/spaceships", request);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdateSpaceship_WithTitleTakenByAnotherSpaceship_ShouldReturnConflict()
    {
        var gamma = await Context.Fleets.SingleAsync(x => x.Id == _gamma.Id);
        var voyager = SpaceshipsTestData.Voyager(gamma);
        await Context.Spaceships.AddAsync(voyager);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        var request = SpaceshipsTestData.UpdateSpaceshipRequest(voyager.Id.Value, [_gamma.Id.Value], title: _enterprise.Title);

        var response = await Client.PutAsJsonAsync("/spaceships", request);

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        var row = await Context.Spaceships.AsNoTracking().SingleAsync(x => x.Id == voyager.Id);
        row.Title.Should().Be(voyager.Title);
    }

    [Fact]
    public async Task UpdateSpaceship_WithEmptyId_ShouldReturnBadRequest()
    {
        var request = SpaceshipsTestData.UpdateSpaceshipRequest(Guid.Empty, [_alpha.Id.Value]);

        await AssertValidationProblem(await Client.PutAsJsonAsync("/spaceships", request));
    }

    // ---------- Delete ----------

    [Fact]
    public async Task DeleteSpaceship_ShouldReturnNoContent_AndRemoveItemLinksAndAttachments()
    {
        await Context.Attachments.AddAsync(Attachment.New(AttachmentId.New(), _enterprise.Id, "photo.png"));
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        var response = await Client.DeleteAsync($"/spaceships/{_enterprise.Id.Value}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        (await Context.Spaceships.AnyAsync(x => x.Id == _enterprise.Id)).Should().BeFalse();
        (await Context.SpaceshipFleets.AnyAsync(x => x.SpaceshipId == _enterprise.Id)).Should().BeFalse();
        (await Context.Attachments.AnyAsync(x => x.SpaceshipId == _enterprise.Id)).Should().BeFalse();

        // the groups themselves must stay untouched
        (await Context.Fleets.CountAsync()).Should().Be(3);
    }

    [Fact]
    public async Task DeleteSpaceship_Unknown_ShouldReturnNotFound()
    {
        var response = await Client.DeleteAsync($"/spaceships/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task DeleteSpaceship_WithEmptyId_ShouldReturnBadRequest()
    {
        await AssertValidationProblem(await Client.DeleteAsync($"/spaceships/{Guid.Empty}"));
    }

    public override async Task InitializeAsync()
    {
        await base.InitializeAsync();

        _enterprise = SpaceshipsTestData.Enterprise(_alpha, _beta);

        await Context.Fleets.AddRangeAsync(_alpha, _beta, _gamma);
        await Context.Spaceships.AddAsync(_enterprise);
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
