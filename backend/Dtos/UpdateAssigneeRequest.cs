using System.ComponentModel.DataAnnotations;

namespace LiftService.Api.Dtos;

public sealed class UpdateAssigneeRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Укажите положительный ID исполнителя.")]
    public int AssigneeUserId { get; init; }
}
