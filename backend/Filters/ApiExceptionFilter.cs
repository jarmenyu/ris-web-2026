using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace LiftService.Api.Filters;

public sealed class ApiExceptionFilter(ILogger<ApiExceptionFilter> logger) : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        var operation = context.ActionDescriptor.RouteValues["action"];
        var ticketId = context.RouteData.Values["id"];
        logger.LogError("{Operation} failed; ticketId={TicketId}; error={ErrorType}",
            operation, ticketId, context.Exception.GetType().Name);

        var problem = new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "Не удалось обработать запрос."
        };
        context.Result = new ObjectResult(problem)
        {
            StatusCode = problem.Status,
            ContentTypes = { "application/problem+json" }
        };
        context.ExceptionHandled = true;
    }
}
