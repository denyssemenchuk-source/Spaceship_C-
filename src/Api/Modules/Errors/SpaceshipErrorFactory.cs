using Application.Spaceships.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class SpaceshipErrorFactory
{
    public static ObjectResult ToObjectResult(this SpaceshipException error)
    {
        var status = error switch
        {
            SpaceshipAlreadyExistsException => StatusCodes.Status409Conflict,
            SpaceshipNotFoundException or FleetsNotFoundException => StatusCodes.Status404NotFound,
            SpaceshipUnhandledException => StatusCodes.Status500InternalServerError,
            _ => throw new NotImplementedException("Spaceship error handler is not implemented.")
        };

        var problem = new ProblemDetails { Status = status, Title = error.GetType().Name, Detail = error.Message };

        if (error is FleetsNotFoundException fleetsNotFound)
        {
            problem.Extensions["missingFleetIds"] = fleetsNotFound.MissingFleetIds.Select(x => x.Value).ToList();
        }

        return new ObjectResult(problem) { StatusCode = status };
    }
}
