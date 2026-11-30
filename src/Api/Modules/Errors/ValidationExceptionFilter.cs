using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Api.Modules.Errors;

public static class ValidationProblemFactory
{
    public static ObjectResult ToObjectResult(this ValidationException exception)
    {
        var errors = exception.Errors
            .GroupBy(x => x.PropertyName)
            .ToDictionary(x => x.Key, x => x.Select(e => e.ErrorMessage).Distinct().ToArray());

        return Create(errors);
    }

    public static ObjectResult EmptyId(string name)
        => Create(new Dictionary<string, string[]> { [name] = [$"'{name}' must not be empty."] });

    public static ObjectResult Create(IDictionary<string, string[]> errors)
        => new(new ValidationProblemDetails(errors) { Status = StatusCodes.Status400BadRequest })
        {
            StatusCode = StatusCodes.Status400BadRequest
        };
}

/// <summary>Converts FluentValidation failures raised by the MediatR pipeline into 400 ValidationProblemDetails.</summary>
public class ValidationExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is not ValidationException exception) return;

        context.Result = exception.ToObjectResult();
        context.ExceptionHandled = true;
    }
}
