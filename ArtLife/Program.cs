using ArtLife.Data;
using ArtLife.Services;
using Microsoft.EntityFrameworkCore;

var options = new DbContextOptionsBuilder<ArtLifeDbContext>()
    .UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=ArtLife;Trusted_Connection=True;")
    .Options;

var context = new ArtLifeDbContext(options);
var service = new ArtworkService(context);

while (true)
{
    Console.WriteLine("\n=== ArtLife Menu ===");
    Console.WriteLine("1. Add artwork");
    Console.WriteLine("2. Show all");
    Console.WriteLine("3. Search by author");
    Console.WriteLine("0. Exit");
    Console.Write("Choice: ");

    var choice = Console.ReadLine();

    if (choice == "1")
    {
        Console.Write("Title: ");
        var title = Console.ReadLine();

        Console.Write("Description: ");
        var desc = Console.ReadLine();

        Console.Write("Author: ");
        var author = Console.ReadLine();

        service.AddArtwork(title!, desc!, author!);
    }
    else if (choice == "2")
    {
        var all = service.GetAll();
        foreach (var a in all)
        {
            Console.WriteLine($"{a.Title} - {a.Author}");
        }
    }
    else if (choice == "3")
    {
        Console.Write("Author: ");
        var author = Console.ReadLine();

        var result = service.SearchByAuthor(author!);

        foreach (var a in result)
        {
            Console.WriteLine($"{a.Title} - {a.Author}");
        }
    }
    else if (choice == "0")
    {
        break;
    }
}
