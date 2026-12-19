namespace Museum.Common;

public abstract class Exhibit : IEntity
{
    // делегат
    public delegate void PriceChangedHandler(Exhibit exhibit, double oldPrice);

    // подія
    public event PriceChangedHandler? PriceChanged;

    // статичне поле
    public static int CreatedCount;

    public Guid Id { get; set; }
    public string Title { get; set; } = "";
    public int Year { get; set; }
    public double Price { get; set; }

    // статичний конструктор
    static Exhibit()
    {
        CreatedCount = 0;
    }

    // конструктор
    protected Exhibit()
    {
        Id = Guid.NewGuid();
        Interlocked.Increment(ref CreatedCount);
    }

    // метод
    public void ChangePrice(double newPrice)
    {
        double oldPrice = Price;
        Price = newPrice;
        PriceChanged?.Invoke(this, oldPrice);
    }

    // статичний метод
    public static int GetAge(Exhibit exhibit)
    {
        return DateTime.Now.Year - exhibit.Year;
    }
}
