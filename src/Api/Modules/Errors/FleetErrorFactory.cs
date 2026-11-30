using Application.Fleets.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class FleetErrorFactory
{
    public static ObjectResult ToObjectResult(this FleetException error)
    {
        var status = error switch
        {
            FleetAlreadyExistsException => StatusCodes.Status409Conflict,
            FleetNotFoundException => StatusCodes.Status404NotFound,
            FleetUnhandledException => StatusCodes.Status500InternalServerError,
            _ => throw new NotImplementedException("Fleet error handler is not implemented.")
        };

        return new ObjectResult(new ProblemDetails { Status = status, Title = error.GetType().Name, Detail = error.Message })
        {
            StatusCode = status
        };
    }
}
