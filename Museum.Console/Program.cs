using System.Text;
using Microsoft.EntityFrameworkCore;
using Museum.Common;
using Museum.Infrastructure;
using Museum.Infrastructure.Models;
using Museum.Infrastructure.Repositories;

Console.OutputEncoding = Encoding.UTF8;

using var context = new MuseumContext();
await context.Database.MigrateAsync();

var halls = new CrudServiceAsync<HallModel>(new MuseumRepository<HallModel>(context));
var paintings = new CrudServiceAsync<PaintingModel>(new MuseumRepository<PaintingModel>(context));
var sculptures = new CrudServiceAsync<SculptureModel>(new MuseumRepository<SculptureModel>(context));
var cards = new CrudServiceAsync<InventoryCardModel>(new MuseumRepository<InventoryCardModel>(context));

Console.WriteLine("=== Create ===");
var hall = new HallModel { Name = "Українське мистецтво", Floor = 1, Capacity = 40 };
await halls.CreateAsync(hall);

for (int i = 1; i <= 5; i++)
{
    var painting = new PaintingModel
    {
        Title = $"Картина {i}",
        Artist = $"Художник {i}",
        Year = 1850 + i * 10,
        Technique = "олія",
        Width = 60 + i * 10,
        Height = 40 + i * 10,
        Price = 10000 * i,
        Hall = hall
    };
    await paintings.CreateAsync(painting);
    await cards.CreateAsync(new InventoryCardModel { Number = $"К-{i}", Condition = "добрий", Exhibit = painting });
}

var sculpture = new SculptureModel
{
    Title = "Кобзар",
    Sculptor = "Іван Петренко",
    Year = 1925,
    Material = "бронза",
    Weight = 45,
    Price = 80000,
    Hall = hall
};
await sculptures.CreateAsync(sculpture);
await cards.CreateAsync(new InventoryCardModel { Number = "С-1", Condition = "задовільний", Exhibit = sculpture });
Console.WriteLine($"Збережено в БД: {await halls.SaveAsync()}");

Console.WriteLine("\n=== ReadAll ===");
foreach (var h in await halls.ReadAllAsync())
    Console.WriteLine($"Зал \"{h.Name}\", поверх {h.Floor}, експонатів: {h.Exhibits.Count}");
foreach (var p in await paintings.ReadAllAsync())
    Console.WriteLine($"{p.Title}, {p.Artist}, {p.Year} р., {p.Price} грн, картка {p.InventoryCard?.Number}");
foreach (var s in await sculptures.ReadAllAsync())
    Console.WriteLine($"{s.Title}, {s.Sculptor}, {s.Year} р., {s.Material}, картка {s.InventoryCard?.Number}");

Console.WriteLine("\n=== Пагінація: сторінка 2, по 2 елементи ===");
foreach (var p in await paintings.ReadAllAsync(2, 2))
    Console.WriteLine(p.Title);

Console.WriteLine("\n=== Update ===");
sculpture.Price = 95000;
await sculptures.UpdateAsync(sculpture);
await sculptures.SaveAsync();
var updated = await sculptures.ReadAsync(sculpture.Id);
Console.WriteLine($"{updated?.Title}: нова ціна {updated?.Price} грн");

Console.WriteLine("\n=== Remove ===");
var last = (await paintings.ReadAllAsync()).Last();
await paintings.RemoveAsync(last);
await paintings.SaveAsync();
Console.WriteLine($"Видалено: {last.Title}");
Console.WriteLine($"Залишилось картин: {(await paintings.ReadAllAsync()).Count()}");
