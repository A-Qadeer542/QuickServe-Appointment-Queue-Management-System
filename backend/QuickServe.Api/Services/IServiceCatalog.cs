using QuickServe.Api.DTOs.Services;

namespace QuickServe.Api.Services;

public interface IServiceCatalog
{
    Task<IReadOnlyCollection<ServiceResponse>> GetAllAsync();

    Task<ServiceResponse> GetByIdAsync(int id);

    Task<ServiceResponse> CreateAsync(CreateServiceRequest request);

    Task<ServiceResponse> UpdateAsync(int id, UpdateServiceRequest request);

    Task DeleteAsync(int id);
}

