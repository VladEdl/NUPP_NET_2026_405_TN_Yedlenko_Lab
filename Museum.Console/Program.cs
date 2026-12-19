using System.Text;
using Museum.Common;

Console.OutputEncoding = Encoding.UTF8;

var service = new CrudServiceAsync<Painting>("paintings.json");

Console.WriteLine("=== Паралельне створення ===");
await Parallel.ForAsync(0, 1000, async (i, token) =>
{
    await service.CreateAsync(Painting.CreateNew());
});
Console.WriteLine($"Створено картин: {service.Count()}");

Console.WriteLine("\n=== LINQ: мінімум, максимум, середнє ===");
Console.WriteLine($"Ціна:   {service.Min(p => p.Price)} / {service.Max(p => p.Price)} / {service.Average(p => p.Price):F2}");
Console.WriteLine($"Рік:    {service.Min(p => p.Year)} / {service.Max(p => p.Year)} / {service.Average(p => p.Year):F2}");
Console.WriteLine($"Ширина: {service.Min(p => p.Width)} / {service.Max(p => p.Width)} / {service.Average(p => p.Width):F2}");
Console.WriteLine($"Висота: {service.Min(p => p.Height)} / {service.Max(p => p.Height)} / {service.Average(p => p.Height):F2}");

Console.WriteLine("\n=== Пагінація: сторінка 2, по 5 елементів ===");
foreach (var item in await service.ReadAllAsync(2, 5))
    Console.WriteLine(item);

Console.WriteLine("\n=== Read, Update, Remove ===");
var painting = service.First();
painting.ChangePrice(999999);
Console.WriteLine($"Оновлено: {await service.UpdateAsync(painting)}");
Console.WriteLine(await service.ReadAsync(painting.Id));
Console.WriteLine($"Видалено: {await service.RemoveAsync(painting)}");
Console.WriteLine($"Залишилось картин: {service.Count()}");

Console.WriteLine("\n=== Збереження у файл ===");
Console.WriteLine($"Збережено: {await service.SaveAsync()}");
Console.WriteLine($"Файл {service.FilePath}, розмір {new FileInfo(service.FilePath).Length} байт");

Console.WriteLine("\n=== lock ===");
int visitors = 0;
object locker = new();
Parallel.For(0, 1000, i =>
{
    lock (locker)
    {
        visitors++;
    }
});
Console.WriteLine($"Кількість відвідувачів: {visitors}");

Console.WriteLine("\n=== Semaphore ===");
using var semaphore = new Semaphore(2, 2);
var threads = new List<Thread>();
for (int i = 1; i <= 4; i++)
{
    int number = i;
    var thread = new Thread(() =>
    {
        semaphore.WaitOne();
        Console.WriteLine($"Група {number} зайшла до залу");
        Thread.Sleep(200);
        Console.WriteLine($"Група {number} вийшла із залу");
        semaphore.Release();
    });
    threads.Add(thread);
    thread.Start();
}
foreach (var thread in threads)
    thread.Join();

Console.WriteLine("\n=== AutoResetEvent ===");
using var museumOpened = new AutoResetEvent(false);
var visitor = new Thread(() =>
{
    Console.WriteLine("Відвідувач чекає на відкриття музею");
    museumOpened.WaitOne();
    Console.WriteLine("Відвідувач зайшов до музею");
});
visitor.Start();
Thread.Sleep(200);
Console.WriteLine("Музей відкрито");
museumOpened.Set();
visitor.Join();
