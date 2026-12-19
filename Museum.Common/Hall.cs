namespace Museum.Common;

public class Hall : IEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public int Floor { get; set; }
    public int Capacity { get; set; }

    // конструктор
    public Hall()
    {
        Id = Guid.NewGuid();
    }

    public override string ToString()
    {
        return $"Зал \"{Name}\", поверх {Floor}, місткість {Capacity}";
    }

    // статичний метод
    public static Hall CreateNew()
    {
        return new Hall
        {
            Name = $"Зал {Random.Shared.Next(1, 100)}",
            Floor = Random.Shared.Next(1, 4),
            Capacity = Random.Shared.Next(10, 100)
        };
    }
}
