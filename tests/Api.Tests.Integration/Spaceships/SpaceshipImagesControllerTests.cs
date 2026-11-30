using System.Net;
using System.Net.Http.Headers;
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
public class SpaceshipImagesControllerTests(IntegrationTestWebFactory factory) : BaseIntegrationTest(factory)
{
    private readonly Fleet _alpha = FleetsTestData.AlphaFleet();
    private Spaceship _enterprise = null!;

    [Fact]
    public async Task UploadImage_ToExistingSpaceship_ShouldReturnCreated_AndPersistAttachment()
    {
        var content = new byte[] { 1, 2, 3, 4, 5 };

        var response = await Client.PostAsync($"/spaceships/{_enterprise.Id.Value}/images", FileContent("ship.png", content));

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var dto = await response.Content.ReadFromJsonAsync<AttachmentDto>();
        dto.Should().NotBeNull();
        dto!.OriginalName.Should().Be("ship.png");
        dto.SpaceshipId.Should().Be(_enterprise.Id.Value);

        var row = await Context.Attachments.AsNoTracking().SingleOrDefaultAsync(x => x.Id == new AttachmentId(dto.Id));
        row.Should().NotBeNull();
        row!.SpaceshipId.Should().Be(_enterprise.Id);
        row.OriginalName.Should().Be("ship.png");

        // the file is stored at {itemId}/{attachmentId}{extension}
        var expectedPath = $"{_enterprise.Id.Value}/{dto.Id}.png";
        FileStorage.Files.Should().ContainKey(expectedPath);
        FileStorage.Files[expectedPath].Should().Equal(content);
    }

    [Fact]
    public async Task UploadImage_ToUnknownSpaceship_ShouldReturnNotFound()
    {
        var response = await Client.PostAsync($"/spaceships/{Guid.NewGuid()}/images", FileContent("ship.png", [1, 2, 3]));

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        (await Context.Attachments.CountAsync()).Should().Be(0);
        FileStorage.Files.Should().BeEmpty();
    }

    [Fact]
    public async Task UploadImage_WithoutFile_ShouldReturnBadRequest()
    {
        var response = await Client.PostAsync($"/spaceships/{_enterprise.Id.Value}/images", new MultipartFormDataContent());

        await AssertValidationProblem(response);
        (await Context.Attachments.CountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task UploadImage_WithEmptyFile_ShouldReturnBadRequest()
    {
        var response = await Client.PostAsync($"/spaceships/{_enterprise.Id.Value}/images", FileContent("empty.png", []));

        await AssertValidationProblem(response);
        (await Context.Attachments.CountAsync()).Should().Be(0);
    }

    public override async Task InitializeAsync()
    {
        await base.InitializeAsync();

        _enterprise = SpaceshipsTestData.Enterprise(_alpha);

        await Context.Fleets.AddAsync(_alpha);
        await Context.Spaceships.AddAsync(_enterprise);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    private static MultipartFormDataContent FileContent(string fileName, byte[] bytes)
    {
        var file = new ByteArrayContent(bytes);
        file.Headers.ContentType = new MediaTypeHeaderValue("image/png");

        return new MultipartFormDataContent { { file, "file", fileName } };
    }

    private static async Task AssertValidationProblem(HttpResponseMessage response)
    {
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        problem.Should().NotBeNull();
        problem!.Errors.Should().NotBeEmpty();
    }
}
