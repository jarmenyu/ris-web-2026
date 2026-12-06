using LiftService.Api.Models;

namespace LiftService.Api.Dtos;

public sealed record LiftRequestResponse(
    int Id,
    string Number,
    string Title,
    string Description,
    LiftRequestStatus Status,
    int LiftId,
    string LiftName,
    int CreatedByUserId,
    int? AssigneeUserId,
    string? AssigneeFullName);
