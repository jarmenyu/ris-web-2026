using System.Text.Json.Serialization;

namespace LiftService.Api.Models;

[JsonConverter(typeof(JsonStringEnumConverter<LiftRequestStatus>))]
public enum LiftRequestStatus
{
    New,
    InProgress,
    Closed,
    Cancelled
}

public sealed record LiftRequest(
    int Id,
    string Number,
    string Title,
    string Description,
    LiftRequestStatus Status,
    int LiftId,
    int CreatedByUserId,
    int? AssigneeUserId);
