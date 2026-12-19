namespace Museum.Common;

public class InventoryCard : IEntity
{
    public Guid Id { get; set; }
    public Guid ExhibitId { get; set; }
    public string Number { get; set; } = "";
    public string Condition { get; set; } = "";

    // конструктор
    public InventoryCard()
    {
        Id = Guid.NewGuid();
    }

    public override string ToString()
    {
        return $"Інвентарна картка {Number}, стан: {Condition}";
    }
}
