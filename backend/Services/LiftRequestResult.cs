using LiftService.Api.Dtos;

namespace LiftService.Api.Services;

public enum LiftRequestError
{
    InvalidLift,
    InvalidAssignee,
    NotFound,
    Conflict
}

public sealed record LiftRequestResult(
    LiftRequestResponse? Ticket,
    LiftRequestError? Error = null,
    string? Detail = null);
