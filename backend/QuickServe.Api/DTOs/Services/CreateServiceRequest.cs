using System.ComponentModel.DataAnnotations;

namespace QuickServe.Api.DTOs.Services;

public class CreateServiceRequest
{
    [Required]
    [StringLength(100)]
    public string Name { get; init; } = string.Empty;

    [Range(1, 480)]
    public int DurationMinutes { get; init; }

    [Range(1, int.MaxValue)]
    public int BusinessId { get; init; }
}

