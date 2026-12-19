namespace Museum.REST.Models;

public class InventoryCardDto
{
    public Guid Id { get; set; }
    public string Number { get; set; } = "";
    public string Condition { get; set; } = "";
    public Guid ExhibitId { get; set; }
}
