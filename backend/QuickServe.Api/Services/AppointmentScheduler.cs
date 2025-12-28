using Microsoft.EntityFrameworkCore;
using QuickServe.Api.Data;
using QuickServe.Api.DTOs.Appointments;
using QuickServe.Api.Entities;
using QuickServe.Api.Exceptions;

namespace QuickServe.Api.Services;

public class AppointmentScheduler : IAppointmentScheduler
{
    private readonly QuickServeDbContext _context;

    public AppointmentScheduler(QuickServeDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyCollection<AppointmentResponse>> GetAllAsync()
    {
        var appointments = await _context.Appointments.AsNoTracking()
            .OrderBy(appointment => appointment.AppointmentTime)
            .ToListAsync();

        return appointments.Select(Map).ToList();
    }

    public async Task<IReadOnlyCollection<AppointmentResponse>> GetTodayAsync()
    {
        var today = DateTime.UtcNow.Date;
        var appointments = await _context.Appointments.AsNoTracking()
            .Where(appointment => appointment.AppointmentTime.Date == today)
            .OrderBy(appointment => appointment.AppointmentTime)
            .ToListAsync();

        return appointments.Select(Map).ToList();
    }

    public async Task<AppointmentResponse> GetByIdAsync(int id)
    {
        var appointment = await _context.Appointments.AsNoTracking().FirstOrDefaultAsync(appointment => appointment.Id == id);
        if (appointment == null)
        {
            throw new NotFoundException($"Appointment {id} not found");
        }

        return Map(appointment);
    }

    public async Task<AppointmentResponse> CreateAsync(CreateAppointmentRequest request)
    {
        var serviceExists = await _context.Services.AnyAsync(service => service.Name == request.ServiceName.Trim());
        if (!serviceExists)
        {
            throw new BadRequestException($"Service {request.ServiceName} not found");
        }

        var entity = new Appointment
        {
            CustomerName = request.CustomerName.Trim(),
            ServiceName = request.ServiceName.Trim(),
            AppointmentTime = DateTime.SpecifyKind(request.AppointmentTime, DateTimeKind.Utc),
            Status = AppointmentStatus.Booked
        };

        _context.Appointments.Add(entity);
        await _context.SaveChangesAsync();

        return Map(entity);
    }

    public async Task<AppointmentResponse> UpdateAsync(int id, UpdateAppointmentRequest request)
    {
        var appointment = await _context.Appointments.FirstOrDefaultAsync(appointment => appointment.Id == id);
        if (appointment == null)
        {
            throw new NotFoundException($"Appointment {id} not found");
        }

        var serviceExists = await _context.Services.AnyAsync(service => service.Name == request.ServiceName.Trim());
        if (!serviceExists)
        {
            throw new BadRequestException($"Service {request.ServiceName} not found");
        }

        appointment.CustomerName = request.CustomerName.Trim();
        appointment.ServiceName = request.ServiceName.Trim();
        appointment.AppointmentTime = DateTime.SpecifyKind(request.AppointmentTime, DateTimeKind.Utc);
        appointment.Status = request.Status;

        await _context.SaveChangesAsync();

        return Map(appointment);
    }

    public async Task DeleteAsync(int id)
    {
        var appointment = await _context.Appointments.FirstOrDefaultAsync(appointment => appointment.Id == id);
        if (appointment == null)
        {
            throw new NotFoundException($"Appointment {id} not found");
        }

        _context.Appointments.Remove(appointment);
        await _context.SaveChangesAsync();
    }

    private static AppointmentResponse Map(Appointment appointment) =>
        new AppointmentResponse
        {
            Id = appointment.Id,
            CustomerName = appointment.CustomerName,
            ServiceName = appointment.ServiceName,
            AppointmentTime = appointment.AppointmentTime,
            Status = appointment.Status
        };
}

