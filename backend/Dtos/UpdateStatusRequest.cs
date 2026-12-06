using System.ComponentModel.DataAnnotations;

namespace LiftService.Api.Dtos;

public sealed class UpdateStatusRequest
{
    [Required(ErrorMessage = "Укажите статус заявки.")]
    public string? Status { get; init; }
}
