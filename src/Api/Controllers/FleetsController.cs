using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.Fleets.Commands;
using Domain.Fleets;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("fleets")]
[ApiController]
public class FleetsController(ISender sender, IFleetQueries fleetQueries, ILogger<FleetsController> logger) : ControllerBase
{
    [HttpGet("{id:guid}")]
    [ProducesResponseType<FleetDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetFleet(Guid id, CancellationToken cancellationToken)
    {
        if (id == Guid.Empty) return ValidationProblemFactory.EmptyId("id");

        var fleet = await fleetQueries.GetById(new FleetId(id), cancellationToken);

        return fleet.Match<IActionResult>(
            f => Ok(FleetDto.FromDomainModel(f)),
            () => NotFound());
    }

    [HttpPost]
    [ProducesResponseType<FleetDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateFleet([FromBody] CreateFleetDto request, CancellationToken cancellationToken)
    {
        var command = new CreateFleetCommand { Name = request.Name };

        var result = await sender.Send(command, cancellationToken);

        return result.Match<IActionResult>(
            fleet => CreatedAtAction(nameof(GetFleet), new { id = fleet.Id.Value }, FleetDto.FromDomainModel(fleet)),
            error =>
            {
                if (error is Application.Fleets.Exceptions.FleetUnhandledException)
                {
                    logger.LogError(error.InnerException ?? error, "Unhandled error while creating a fleet");
                }

                return error.ToObjectResult();
            });
    }
}
