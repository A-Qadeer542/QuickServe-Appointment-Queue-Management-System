using Microsoft.EntityFrameworkCore;
using QuickServe.Api.Data;
using QuickServe.Api.DTOs.Services;
using QuickServe.Api.Entities;
using QuickServe.Api.Exceptions;

namespace QuickServe.Api.Services;

public class ServiceCatalog : IServiceCatalog
{
    private readonly QuickServeDbContext _context;

    public ServiceCatalog(QuickServeDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyCollection<ServiceResponse>> GetAllAsync()
    {
        var services = await _context.Services.AsNoTracking().OrderBy(service => service.Name).ToListAsync();
        return services.Select(Map).ToList();
    }

    public async Task<ServiceResponse> GetByIdAsync(int id)
    {
        var service = await _context.Services.AsNoTracking().FirstOrDefaultAsync(service => service.Id == id);
        if (service == null)
        {
            throw new NotFoundException($"Service {id} not found");
        }

        return Map(service);
    }

    public async Task<ServiceResponse> CreateAsync(CreateServiceRequest request)
    {
        var businessExists = await _context.Businesses.AnyAsync(business => business.Id == request.BusinessId);
        if (!businessExists)
        {
            throw new NotFoundException($"Business {request.BusinessId} not found");
        }

        var entity = new Service
        {
            Name = request.Name.Trim(),
            DurationMinutes = request.DurationMinutes,
            BusinessId = request.BusinessId
        };

        _context.Services.Add(entity);
        await _context.SaveChangesAsync();

        return Map(entity);
    }

    public async Task<ServiceResponse> UpdateAsync(int id, UpdateServiceRequest request)
    {
        var service = await _context.Services.FirstOrDefaultAsync(service => service.Id == id);
        if (service == null)
        {
            throw new NotFoundException($"Service {id} not found");
        }

        var businessExists = await _context.Businesses.AnyAsync(business => business.Id == request.BusinessId);
        if (!businessExists)
        {
            throw new NotFoundException($"Business {request.BusinessId} not found");
        }

        service.Name = request.Name.Trim();
        service.DurationMinutes = request.DurationMinutes;
        service.BusinessId = request.BusinessId;

        await _context.SaveChangesAsync();

        return Map(service);
    }

    public async Task DeleteAsync(int id)
    {
        var service = await _context.Services.FirstOrDefaultAsync(service => service.Id == id);
        if (service == null)
        {
            throw new NotFoundException($"Service {id} not found");
        }

        _context.Services.Remove(service);
        await _context.SaveChangesAsync();
    }

    private static ServiceResponse Map(Service service) =>
        new ServiceResponse
        {
            Id = service.Id,
            Name = service.Name,
            DurationMinutes = service.DurationMinutes,
            BusinessId = service.BusinessId
        };
}

