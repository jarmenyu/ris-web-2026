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
    public async Task<ActionResult<IReadOnlyList<LiftRequestResponse>>> GetAll(
        [FromQuery] string? status, CancellationToken cancellationToken)
    {
        if (status is null)
        {
            return Ok(await service.GetAll(null, cancellationToken));
        }

        if (!TryReadStatus(status, out var parsed))
        {
            return InvalidField("status", "Укажите New, InProgress, Closed или Cancelled.");
        }

        return Ok(await service.GetAll(parsed, cancellationToken));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<LiftRequestResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LiftRequestResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var ticket = await service.GetById(id, cancellationToken);
        return ticket is null
            ? Problem(statusCode: StatusCodes.Status404NotFound, title: "Заявка не найдена.")
            : Ok(ticket);
    }

    [HttpPost]
    [ProducesResponseType<LiftRequestResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<LiftRequestResponse>> CreateLiftRequest(
        CreateLiftRequest request, CancellationToken cancellationToken)
    {
        var result = await service.Create(
            request.Title!.Trim(), request.LiftId, request.Description!.Trim(), cancellationToken);
        return result.Ticket is { } ticket
            ? CreatedAtAction(nameof(GetById), new { id = ticket.Id }, ticket)
            : Failure(result);
    }

    [HttpPatch("{id:int}/assignee")]
    [ProducesResponseType<LiftRequestResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<LiftRequestResponse>> Assign(
        int id, UpdateAssigneeRequest request, CancellationToken cancellationToken)
    {
        var result = await service.Assign(id, request.AssigneeUserId, cancellationToken);
        return result.Ticket is { } ticket ? Ok(ticket) : Failure(result);
    }

    [HttpPatch("{id:int}/status")]
    [ProducesResponseType<LiftRequestResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<LiftRequestResponse>> ChangeStatus(
        int id, UpdateStatusRequest request, [FromHeader(Name = "X-User-Id")] int? userId,
        CancellationToken cancellationToken)
    {
        if (!TryReadStatus(request.Status, out var parsed))
        {
            return InvalidField("status", "Укажите New, InProgress, Closed или Cancelled.");
        }

        var result = await service.ChangeStatus(id, parsed, userId, cancellationToken);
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
            LiftRequestError.DuplicateNumber => Problem(
                statusCode: StatusCodes.Status409Conflict, title: result.Detail),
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
