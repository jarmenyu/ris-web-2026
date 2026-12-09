using LiftService.Api.Dtos;

namespace LiftService.Api.Services;

public enum LiftRequestError
{
    InvalidLift,
    InvalidAssignee,
    Forbidden,
    NotFound,
    DuplicateNumber,
    Conflict
}

public sealed record LiftRequestResult(
    LiftRequestResponse? Ticket,
    LiftRequestError? Error = null,
    string? Detail = null);
