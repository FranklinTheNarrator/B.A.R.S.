using System.ComponentModel.DataAnnotations;

namespace backend.Dtos;

public sealed class CreateTicketRequest : IValidatableObject
{
    [Required]
    [StringLength(80, MinimumLength = 5)]
    public string Title { get; init; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int SiteId { get; init; }

    [Required]
    [StringLength(500, MinimumLength = 10)]
    public string Description { get; init; } = string.Empty;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if ((Title?.Trim().Length ?? 0) < 5)
        {
            yield return new ValidationResult(
                "Тема должна содержать от 5 до 80 символов.",
                [nameof(Title)]);
        }

        if ((Description?.Trim().Length ?? 0) < 10)
        {
            yield return new ValidationResult(
                "Описание должно содержать от 10 до 500 символов.",
                [nameof(Description)]);
        }
    }
}
