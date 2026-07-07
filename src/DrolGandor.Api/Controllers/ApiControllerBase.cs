using DrolGandor.Application.Common.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DrolGandor.Api.Controllers;

/// <summary>
/// Base controller providing the shared Result -> ActionResult mapping,
/// so every endpoint gets consistent HTTP status codes for each Error
/// type without repeating switch statements.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public abstract class ApiControllerBase : ControllerBase
{
    protected IMediator Mediator { get; }

    protected ApiControllerBase(IMediator mediator)
    {
        Mediator = mediator;
    }

    protected ActionResult HandleResult(Result result)
    {
        if (result.IsSuccess)
            return Ok();

        return MapError(result.Error);
    }

    protected ActionResult<TValue> HandleResult<TValue>(Result<TValue> result)
    {
        if (result.IsSuccess)
            return Ok(result.Value);

        return MapError(result.Error);
    }

    private ActionResult MapError(Error error)
    {
        var problem = new ProblemDetails
        {
            Title = error.Code,
            Detail = error.Message
        };

        return error.Type switch
        {
            ErrorType.Validation => BadRequest(problem),
            ErrorType.NotFound => NotFound(problem),
            ErrorType.Conflict => Conflict(problem),
            ErrorType.Unauthorized => Unauthorized(problem),
            _ => StatusCode(StatusCodes.Status500InternalServerError, problem)
        };
    }
}
