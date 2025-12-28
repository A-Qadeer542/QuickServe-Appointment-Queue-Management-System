using Microsoft.AspNetCore.Mvc;
using QuickServe.Api.DTOs.Appointments;
using QuickServe.Api.Services;

namespace QuickServe.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentScheduler _appointmentScheduler;

    public AppointmentsController(IAppointmentScheduler appointmentScheduler)
    {
        _appointmentScheduler = appointmentScheduler;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AppointmentResponse>>> GetAll()
    {
        var appointments = await _appointmentScheduler.GetAllAsync();
        return Ok(appointments);
    }

    [HttpGet("today")]
    public async Task<ActionResult<IEnumerable<AppointmentResponse>>> GetToday()
    {
        var appointments = await _appointmentScheduler.GetTodayAsync();
        return Ok(appointments);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AppointmentResponse>> Get(int id)
    {
        var appointment = await _appointmentScheduler.GetByIdAsync(id);
        return Ok(appointment);
    }

    [HttpPost]
    public async Task<ActionResult<AppointmentResponse>> Create([FromBody] CreateAppointmentRequest request)
    {
        var created = await _appointmentScheduler.CreateAsync(request);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<AppointmentResponse>> Update(int id, [FromBody] UpdateAppointmentRequest request)
    {
        var updated = await _appointmentScheduler.UpdateAsync(id, request);
        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _appointmentScheduler.DeleteAsync(id);
        return NoContent();
    }
}

