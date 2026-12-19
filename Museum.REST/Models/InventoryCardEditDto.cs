using System.ComponentModel.DataAnnotations;

namespace Museum.REST.Models;

public class InventoryCardEditDto
{
    [Required]
    public string Number { get; set; } = "";
    [Required]
    public string Condition { get; set; } = "";
    public Guid ExhibitId { get; set; }
}
