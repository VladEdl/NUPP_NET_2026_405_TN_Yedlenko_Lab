using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Museum.Common;
using Museum.Infrastructure.Models;
using Museum.REST.Models;

namespace Museum.REST.Controllers;

[ApiController]
[Route("api/inventory-cards")]
[Authorize(Roles = $"{Roles.Visitor},{Roles.Curator},{Roles.Admin}")]
public class InventoryCardsController : ControllerBase
{
    private readonly ICrudServiceAsync<InventoryCardModel> _service;

    public InventoryCardsController(ICrudServiceAsync<InventoryCardModel> service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<InventoryCardDto>>> GetAll([Range(1, 100000)] int page = 1, [Range(1, 100)] int amount = 10)
    {
        var items = await _service.ReadAllAsync(page, amount);
        return Ok(items.Select(ToDto));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<InventoryCardDto>> GetById(Guid id)
    {
        var card = await _service.ReadAsync(id);
        if (card == null)
            return NotFound("Картку не знайдено");
        return Ok(ToDto(card));
    }

    [HttpPost]
    [Authorize(Roles = $"{Roles.Curator},{Roles.Admin}")]
    public async Task<ActionResult<InventoryCardDto>> Create(InventoryCardEditDto dto)
    {
        var card = new InventoryCardModel
        {
            Number = dto.Number,
            Condition = dto.Condition,
            ExhibitId = dto.ExhibitId
        };
        await _service.CreateAsync(card);
        if (!await _service.SaveAsync())
            return Conflict("Експонат не існує або вже має картку");
        return CreatedAtAction(nameof(GetById), new { id = card.Id }, ToDto(card));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = $"{Roles.Curator},{Roles.Admin}")]
    public async Task<IActionResult> Update(Guid id, InventoryCardEditDto dto)
    {
        var card = await _service.ReadAsync(id);
        if (card == null)
            return NotFound("Картку не знайдено");
        card.Number = dto.Number;
        card.Condition = dto.Condition;
        card.ExhibitId = dto.ExhibitId;
        await _service.UpdateAsync(card);
        if (!await _service.SaveAsync())
            return Conflict("Експонат не існує або вже має картку");
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var card = await _service.ReadAsync(id);
        if (card == null)
            return NotFound("Картку не знайдено");
        await _service.RemoveAsync(card);
        if (!await _service.SaveAsync())
            return Conflict("Не вдалося видалити картку");
        return NoContent();
    }

    private static InventoryCardDto ToDto(InventoryCardModel card)
    {
        return new InventoryCardDto
        {
            Id = card.Id,
            Number = card.Number,
            Condition = card.Condition,
            ExhibitId = card.ExhibitId
        };
    }
}
