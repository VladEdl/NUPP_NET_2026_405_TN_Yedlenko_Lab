namespace Museum.Infrastructure.Models;

public abstract class ExhibitModel
{
    public Guid Id { get; set; }
    public string Title { get; set; } = "";
    public int Year { get; set; }
    public double Price { get; set; }

    public Guid HallId { get; set; }
    public HallModel? Hall { get; set; }

    public InventoryCardModel? InventoryCard { get; set; }
}
