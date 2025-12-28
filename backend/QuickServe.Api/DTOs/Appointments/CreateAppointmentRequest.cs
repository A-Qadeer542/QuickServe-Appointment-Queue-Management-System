using System.ComponentModel.DataAnnotations;

namespace QuickServe.Api.DTOs.Appointments;

public class CreateAppointmentRequest
{
    [Required]
    [StringLength(100)]
    public string CustomerName { get; init; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string ServiceName { get; init; } = string.Empty;

    [Required]
    public DateTime AppointmentTime { get; init; }
}

