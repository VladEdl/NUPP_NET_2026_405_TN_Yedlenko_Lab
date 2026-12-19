using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Museum.Common;
using Museum.Infrastructure.Models;
using Museum.REST.Models;

namespace Museum.REST.Controllers;

[ApiController]
[Route("api/halls")]
public class HallsController : ControllerBase
{
    private readonly ICrudServiceAsync<HallModel> _service;

    public HallsController(ICrudServiceAsync<HallModel> service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<HallDto>>> GetAll([Range(1, 100000)] int page = 1, [Range(1, 100)] int amount = 10)
    {
        var items = await _service.ReadAllAsync(page, amount);
        return Ok(items.Select(ToDto));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<HallDto>> GetById(Guid id)
    {
        var hall = await _service.ReadAsync(id);
        if (hall == null)
            return NotFound("Зал не знайдено");
        return Ok(ToDto(hall));
    }

    [HttpPost]
    [Authorize(Roles = $"{Roles.Curator},{Roles.Admin}")]
    public async Task<ActionResult<HallDto>> Create(HallEditDto dto)
    {
        var hall = new HallModel
        {
            Name = dto.Name,
            Floor = dto.Floor,
            Capacity = dto.Capacity
        };
        await _service.CreateAsync(hall);
        if (!await _service.SaveAsync())
            return Conflict("Не вдалося зберегти зал");
        return CreatedAtAction(nameof(GetById), new { id = hall.Id }, ToDto(hall));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = $"{Roles.Curator},{Roles.Admin}")]
    public async Task<IActionResult> Update(Guid id, HallEditDto dto)
    {
        var hall = await _service.ReadAsync(id);
        if (hall == null)
            return NotFound("Зал не знайдено");
        hall.Name = dto.Name;
        hall.Floor = dto.Floor;
        hall.Capacity = dto.Capacity;
        await _service.UpdateAsync(hall);
        if (!await _service.SaveAsync())
            return Conflict("Не вдалося зберегти зал");
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var hall = await _service.ReadAsync(id);
        if (hall == null)
            return NotFound("Зал не знайдено");
        await _service.RemoveAsync(hall);
        if (!await _service.SaveAsync())
            return Conflict("Зал містить експонати, видалення неможливе");
        return NoContent();
    }

    private static HallDto ToDto(HallModel hall)
    {
        return new HallDto
        {
            Id = hall.Id,
            Name = hall.Name,
            Floor = hall.Floor,
            Capacity = hall.Capacity
        };
    }
}
