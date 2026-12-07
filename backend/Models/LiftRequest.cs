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

public sealed class LiftRequest
{
    public int Id { get; set; }
    public required string Number { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public LiftRequestStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public int LiftId { get; set; }
    public Lift Lift { get; set; } = null!;
    public int CreatedByUserId { get; set; }
    public int? AssigneeUserId { get; set; }
    public User? Assignee { get; set; }
}
