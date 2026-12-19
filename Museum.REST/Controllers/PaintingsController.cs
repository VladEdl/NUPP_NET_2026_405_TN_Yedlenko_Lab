using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Museum.Common;
using Museum.Infrastructure.Models;
using Museum.REST.Models;

namespace Museum.REST.Controllers;

[ApiController]
[Route("api/paintings")]
public class PaintingsController : ControllerBase
{
    private readonly ICrudServiceAsync<PaintingModel> _service;

    public PaintingsController(ICrudServiceAsync<PaintingModel> service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PaintingDto>>> GetAll([Range(1, 100000)] int page = 1, [Range(1, 100)] int amount = 10)
    {
        var items = await _service.ReadAllAsync(page, amount);
        return Ok(items.Select(ToDto));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PaintingDto>> GetById(Guid id)
    {
        var painting = await _service.ReadAsync(id);
        if (painting == null)
            return NotFound("Картину не знайдено");
        return Ok(ToDto(painting));
    }

    [HttpPost]
    [Authorize(Roles = $"{Roles.Curator},{Roles.Admin}")]
    public async Task<ActionResult<PaintingDto>> Create(PaintingEditDto dto)
    {
        var painting = new PaintingModel
        {
            Title = dto.Title,
            Artist = dto.Artist,
            Year = dto.Year,
            Technique = dto.Technique,
            Width = dto.Width,
            Height = dto.Height,
            Price = dto.Price,
            HallId = dto.HallId
        };
        await _service.CreateAsync(painting);
        if (!await _service.SaveAsync())
            return Conflict("Зал із таким HallId не існує");
        return CreatedAtAction(nameof(GetById), new { id = painting.Id }, ToDto(painting));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = $"{Roles.Curator},{Roles.Admin}")]
    public async Task<IActionResult> Update(Guid id, PaintingEditDto dto)
    {
        var painting = await _service.ReadAsync(id);
        if (painting == null)
            return NotFound("Картину не знайдено");
        painting.Title = dto.Title;
        painting.Artist = dto.Artist;
        painting.Year = dto.Year;
        painting.Technique = dto.Technique;
        painting.Width = dto.Width;
        painting.Height = dto.Height;
        painting.Price = dto.Price;
        painting.HallId = dto.HallId;
        await _service.UpdateAsync(painting);
        if (!await _service.SaveAsync())
            return Conflict("Зал із таким HallId не існує");
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var painting = await _service.ReadAsync(id);
        if (painting == null)
            return NotFound("Картину не знайдено");
        await _service.RemoveAsync(painting);
        if (!await _service.SaveAsync())
            return Conflict("Не вдалося видалити картину");
        return NoContent();
    }

    private static PaintingDto ToDto(PaintingModel painting)
    {
        return new PaintingDto
        {
            Id = painting.Id,
            Title = painting.Title,
            Artist = painting.Artist,
            Year = painting.Year,
            Technique = painting.Technique,
            Width = painting.Width,
            Height = painting.Height,
            Price = painting.Price,
            HallId = painting.HallId
        };
    }
}
