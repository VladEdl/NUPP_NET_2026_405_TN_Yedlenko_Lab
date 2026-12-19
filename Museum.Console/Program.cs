using System.Text;
using Museum.Common;

Console.OutputEncoding = Encoding.UTF8;

var exhibits = new CrudService<Exhibit>();
var halls = new CrudService<Hall>();
var cards = new CrudService<InventoryCard>();

var painting = new Painting
{
    Title = "Козак Мамай",
    Artist = "Невідомий майстер",
    Year = 1850,
    Technique = "олія",
    Width = 90,
    Height = 70,
    Price = 120000
};
var sculpture = new Sculpture
{
    Title = "Кобзар",
    Sculptor = "Іван Петренко",
    Year = 1925,
    Material = "бронза",
    Weight = 45,
    Price = 80000
};
var hall = new Hall { Name = "Українське мистецтво", Floor = 1, Capacity = 40 };
var card = new InventoryCard { ExhibitId = painting.Id, Number = "ІН-001", Condition = "добрий" };

Console.WriteLine("=== Create ===");
exhibits.Create(painting);
exhibits.Create(sculpture);
halls.Create(hall);
cards.Create(card);
PrintAll(exhibits);
PrintAll(halls);
PrintAll(cards);

Console.WriteLine("\n=== Read ===");
Console.WriteLine(exhibits.Read(painting.Id));

Console.WriteLine("\n=== Update ===");
painting.PriceChanged += (exhibit, oldPrice) =>
    Console.WriteLine($"Подія: ціна \"{exhibit.Title}\" змінилась з {oldPrice} на {exhibit.Price} грн");
painting.ChangePrice(150000);
exhibits.Update(painting);
PrintAll(exhibits);

Console.WriteLine("\n=== Методи ===");
Console.WriteLine($"Площа картини: {painting.GetArea()} кв. см");
Console.WriteLine($"Вік картини (статичний метод): {Exhibit.GetAge(painting)} років");
Console.WriteLine($"Метод розширення: {sculpture.Title} - {sculpture.GetCentury()}");
Console.WriteLine($"Статичне поле: створено експонатів - {Exhibit.CreatedCount}");

Console.WriteLine("\n=== Remove ===");
exhibits.Remove(sculpture);
PrintAll(exhibits);

static void PrintAll<T>(ICrudService<T> service)
{
    foreach (var item in service.ReadAll())
        Console.WriteLine(item);
}
