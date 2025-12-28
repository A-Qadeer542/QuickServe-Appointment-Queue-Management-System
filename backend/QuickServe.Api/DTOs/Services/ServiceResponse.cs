namespace QuickServe.Api.DTOs.Services;

public class ServiceResponse
{
    public int Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public int DurationMinutes { get; init; }

    public int BusinessId { get; init; }
}

