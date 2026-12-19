namespace Museum.Infrastructure.Models;

public class InventoryCardModel
{
    public Guid Id { get; set; }
    public string Number { get; set; } = "";
    public string Condition { get; set; } = "";

    public Guid ExhibitId { get; set; }
    public ExhibitModel? Exhibit { get; set; }
}
