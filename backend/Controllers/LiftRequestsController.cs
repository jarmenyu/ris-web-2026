using LiftService.Api.Dtos;
using LiftService.Api.Models;
using LiftService.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace LiftService.Api.Controllers;

[ApiController]
[Route("api/lift-requests")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
public sealed class LiftRequestsController(LiftRequestService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<LiftRequestResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public ActionResult<IReadOnlyList<LiftRequestResponse>> GetAll([FromQuery] string? status)
    {
        if (status is null)
        {
            return Ok(service.GetAll(null));
        }

        if (!TryReadStatus(status, out var parsed))
        {
            return InvalidField("status", "Укажите New, InProgress, Closed или Cancelled.");
        }

        return Ok(service.GetAll(parsed));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<LiftRequestResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public ActionResult<LiftRequestResponse> GetById(int id)
    {
        var ticket = service.GetById(id);
        return ticket is null
            ? Problem(statusCode: StatusCodes.Status404NotFound, title: "Заявка не найдена.")
            : Ok(ticket);
    }

    [HttpPost]
    [ProducesResponseType<LiftRequestResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public ActionResult<LiftRequestResponse> CreateLiftRequest(CreateLiftRequest request)
    {
        var result = service.Create(request.Title!.Trim(), request.LiftId, request.Description!.Trim());
        return result.Ticket is { } ticket
            ? CreatedAtAction(nameof(GetById), new { id = ticket.Id }, ticket)
            : Failure(result);
    }

    [HttpPatch("{id:int}/assignee")]
    [ProducesResponseType<LiftRequestResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public ActionResult<LiftRequestResponse> Assign(int id, UpdateAssigneeRequest request)
    {
        var result = service.Assign(id, request.AssigneeUserId);
        return result.Ticket is { } ticket ? Ok(ticket) : Failure(result);
    }

    [HttpPatch("{id:int}/status")]
    [ProducesResponseType<LiftRequestResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public ActionResult<LiftRequestResponse> ChangeStatus(
        int id, UpdateStatusRequest request, [FromHeader(Name = "X-User-Id")] int? userId)
    {
        if (!TryReadStatus(request.Status, out var parsed))
        {
            return InvalidField("status", "Укажите New, InProgress, Closed или Cancelled.");
        }

        var result = service.ChangeStatus(id, parsed, userId);
        return result.Ticket is { } ticket ? Ok(ticket) : Failure(result);
    }

    private static bool TryReadStatus(string? value, out LiftRequestStatus status) =>
        Enum.TryParse(value, out status) && Enum.GetName(status) == value;

    private ActionResult Failure(LiftRequestResult result) =>
        result.Error switch
        {
            LiftRequestError.InvalidLift => InvalidField("liftId", result.Detail!),
            LiftRequestError.InvalidAssignee => InvalidField("assigneeUserId", result.Detail!),
            LiftRequestError.NotFound => Problem(
                statusCode: StatusCodes.Status404NotFound, title: result.Detail),
            LiftRequestError.Conflict => Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Действие запрещено в текущем состоянии заявки.",
                detail: result.Detail),
            _ => throw new InvalidOperationException("Отсутствует результат операции с заявкой.")
        };

    private ActionResult InvalidField(string field, string message)
    {
        ModelState.AddModelError(field, message);
        return ValidationProblem(ModelState);
    }
}
