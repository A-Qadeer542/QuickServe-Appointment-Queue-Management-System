namespace QuickServe.Api.Entities;

public class Appointment
{
    public int Id { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public string ServiceName { get; set; } = string.Empty;

    public DateTime AppointmentTime { get; set; }

    public AppointmentStatus Status { get; set; }
}

