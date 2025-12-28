using Microsoft.AspNetCore.Mvc;
using QuickServe.Api.DTOs.Services;
using QuickServe.Api.Services;

namespace QuickServe.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServicesController : ControllerBase
{
    private readonly IServiceCatalog _serviceCatalog;

    public ServicesController(IServiceCatalog serviceCatalog)
    {
        _serviceCatalog = serviceCatalog;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ServiceResponse>>> GetAll()
    {
        var services = await _serviceCatalog.GetAllAsync();
        return Ok(services);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ServiceResponse>> Get(int id)
    {
        var service = await _serviceCatalog.GetByIdAsync(id);
        return Ok(service);
    }

    [HttpPost]
    public async Task<ActionResult<ServiceResponse>> Create([FromBody] CreateServiceRequest request)
    {
        var created = await _serviceCatalog.CreateAsync(request);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ServiceResponse>> Update(int id, [FromBody] UpdateServiceRequest request)
    {
        var updated = await _serviceCatalog.UpdateAsync(id, request);
        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _serviceCatalog.DeleteAsync(id);
        return NoContent();
    }
}

