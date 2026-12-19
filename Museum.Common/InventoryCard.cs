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

    // статичний метод
    public static InventoryCard CreateNew()
    {
        return new InventoryCard
        {
            Number = $"ІН-{Random.Shared.Next(1, 10000)}",
            Condition = "добрий"
        };
    }
}
