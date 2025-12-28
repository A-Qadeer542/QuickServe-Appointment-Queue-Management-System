using QuickServe.Api.DTOs.Appointments;

namespace QuickServe.Api.Services;

public interface IAppointmentScheduler
{
    Task<IReadOnlyCollection<AppointmentResponse>> GetAllAsync();

    Task<IReadOnlyCollection<AppointmentResponse>> GetTodayAsync();

    Task<AppointmentResponse> GetByIdAsync(int id);

    Task<AppointmentResponse> CreateAsync(CreateAppointmentRequest request);

    Task<AppointmentResponse> UpdateAsync(int id, UpdateAppointmentRequest request);

    Task DeleteAsync(int id);
}

