using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AvanceWayze.DTOs;
using AvanceWayze.Services;

namespace AvanceWayze.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EventsController : ControllerBase
{
    private readonly IEventService _eventService;

    public EventsController(IEventService eventService)
    {
        _eventService = eventService;
    }

    private int GetUserId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<ActionResult<EventListResponse>> GetAll()
    {
        var result = await _eventService.GetUserEventsAsync(GetUserId());
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<EventResponse>> GetById(int id)
    {
        var result = await _eventService.GetByIdAsync(id, GetUserId());
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<EventResponse>> Create([FromBody] CreateEventRequest request)
    {
        var result = await _eventService.CreateAsync(GetUserId(), request);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<EventResponse>> Update(int id, [FromBody] UpdateEventRequest request)
    {
        var result = await _eventService.UpdateAsync(id, GetUserId(), request);
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var result = await _eventService.DeleteAsync(id, GetUserId());
        if (!result) return NotFound();
        return NoContent();
    }

    [HttpPost("{id}/complete")]
    public async Task<ActionResult<EventResponse>> Complete(int id)
    {
        var result = await _eventService.UpdateAsync(id, GetUserId(),
            new UpdateEventRequest { Completed = true });
        if (result == null) return NotFound();
        return Ok(result);
    }
}
