using System.ComponentModel.DataAnnotations;
using QuickServe.Api.Entities;

namespace QuickServe.Api.DTOs.Appointments;

public class UpdateAppointmentRequest
{
    [Required]
    [StringLength(100)]
    public string CustomerName { get; init; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string ServiceName { get; init; } = string.Empty;

    [Required]
    public DateTime AppointmentTime { get; init; }

    [Range((int)AppointmentStatus.Booked, (int)AppointmentStatus.Completed)]
    public AppointmentStatus Status { get; init; }
}

