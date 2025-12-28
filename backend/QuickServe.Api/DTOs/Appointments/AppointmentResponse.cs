using QuickServe.Api.Entities;

namespace QuickServe.Api.DTOs.Appointments;

public class AppointmentResponse
{
    public int Id { get; init; }

    public string CustomerName { get; init; } = string.Empty;

    public string ServiceName { get; init; } = string.Empty;

    public DateTime AppointmentTime { get; init; }

    public AppointmentStatus Status { get; init; }
}

