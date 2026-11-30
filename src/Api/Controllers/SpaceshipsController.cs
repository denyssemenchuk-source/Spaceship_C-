using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.Spaceships.Commands;
using Application.Spaceships.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("spaceships")]
[ApiController]
public class SpaceshipsController(ISender sender, ISpaceshipQueries spaceshipQueries, ILogger<SpaceshipsController> logger)
    : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<SpaceshipDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSpaceships(CancellationToken cancellationToken)
    {
        var spaceships = await spaceshipQueries.GetAll(cancellationToken);
        return Ok(spaceships.Select(SpaceshipDto.FromDomainModel).ToList());
    }

    [HttpPost]
    [ProducesResponseType<SpaceshipDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateSpaceship([FromBody] CreateSpaceshipDto request, CancellationToken cancellationToken)
    {
        var command = new CreateSpaceshipCommand
        {
            Title = request.Title,
            Description = request.Description,
            FleetIds = request.FleetIds,
            Attributes = request.Attributes?.ToDomainModel()
        };

        var result = await sender.Send(command, cancellationToken);

        return result.Match<IActionResult>(
            spaceship => StatusCode(StatusCodes.Status201Created, SpaceshipDto.FromDomainModel(spaceship)),
            Fail);
    }

    [HttpPut]
    [ProducesResponseType<SpaceshipDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateSpaceship([FromBody] UpdateSpaceshipDto request, CancellationToken cancellationToken)
    {
        var command = new UpdateSpaceshipCommand
        {
            SpaceshipId = request.Id,
            Title = request.Title,
            Description = request.Description,
            FleetIds = request.FleetIds,
            Attributes = request.Attributes?.ToDomainModel()
        };

        var result = await sender.Send(command, cancellationToken);

        return result.Match<IActionResult>(
            spaceship => Ok(SpaceshipDto.FromDomainModel(spaceship)),
            Fail);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteSpaceship(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DeleteSpaceshipCommand { SpaceshipId = id }, cancellationToken);

        return result.Match<IActionResult>(
            _ => NoContent(),
            Fail);
    }

    [HttpPost("{id:guid}/images")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<AttachmentDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UploadImage(Guid id, IFormFile? file, CancellationToken cancellationToken)
    {
        if (file is null)
        {
            return ValidationProblemFactory.Create(new Dictionary<string, string[]>
            {
                ["file"] = ["A file must be uploaded as multipart/form-data in the 'file' field."]
            });
        }

        await using var stream = file.OpenReadStream();

        var command = new UploadSpaceshipImageCommand
        {
            SpaceshipId = id,
            OriginalName = Path.GetFileName(file.FileName),
            Length = file.Length,
            Content = stream
        };

        var result = await sender.Send(command, cancellationToken);

        return result.Match<IActionResult>(
            attachment => StatusCode(StatusCodes.Status201Created, AttachmentDto.FromDomainModel(attachment)),
            Fail);
    }

    private IActionResult Fail(SpaceshipException error)
    {
        if (error is SpaceshipUnhandledException)
        {
            logger.LogError(error.InnerException ?? error, "Unhandled error for spaceship {SpaceshipId}", error.SpaceshipId);
        }

        return error.ToObjectResult();
    }
}
