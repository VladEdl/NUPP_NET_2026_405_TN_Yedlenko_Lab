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
}
