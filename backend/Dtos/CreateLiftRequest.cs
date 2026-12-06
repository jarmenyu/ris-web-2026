using System.ComponentModel.DataAnnotations;

namespace LiftService.Api.Dtos;

public sealed class CreateLiftRequest : IValidatableObject
{
    public string? Title { get; init; }
    public int LiftId { get; init; }
    public string? Description { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if ((Title?.Trim().Length ?? 0) is < 5 or > 80)
        {
            yield return new ValidationResult(
                "Заголовок должен содержать от 5 до 80 символов.", ["title"]);
        }

        if (LiftId < 1)
        {
            yield return new ValidationResult("Укажите положительный ID лифта.", ["liftId"]);
        }

        if ((Description?.Trim().Length ?? 0) is < 10 or > 500)
        {
            yield return new ValidationResult(
                "Описание должно содержать от 10 до 500 символов.", ["description"]);
        }
    }
}
