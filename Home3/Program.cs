using ConsoleApp3Home.Models;
using Microsoft.EntityFrameworkCore;
using static System.Console;
OutputEncoding = System.Text.Encoding.UTF8;

using (GamesContext context = new GamesContext())
{
    try
    {
        Game? game1 =
            context.Games.FirstOrDefault(g => g.Title == "Spider-Man");
        if (game1 == null)
        {
            game1 = new Game
            {
                Title = "Spider-Man",
                Studio = "Insomniac Games",
                Genre = "Adventure",
                ReleaseDate = new DateTime(2018, 9, 7),
            };
            context.Games.Add(game1);
        }
        Game? game2 = 
            context.Games.FirstOrDefault(g => g.Title == "Roblox");
        if (game2 == null)
        {
            game2 = new Game
            {
                Title = "Roblox",
                Studio = "Roblox Corporation",
                Genre = "Sandbox",
                ReleaseDate = new DateTime(2006, 9, 1),
            };
            context.Games.Add(game2);
        }
        context.SaveChanges();
        GameEdition edition1 = new GameEdition();
        edition1.IsSinglePlayer = true;
        edition1.IsMultiplayer = false;
        edition1.CopiesSold = 50000000;
        GameEdition edition2 = new GameEdition();
        edition2.IsSinglePlayer = false;
        edition2.IsMultiplayer = true;
        edition2.CopiesSold = 1000000;
        game1.Editions.Add(edition1);
        game2.Editions.Add(edition2);
        context.SaveChanges();

        WriteLine("query1...Пошук інформації за назвою гри");
        var query1 = context.Games
            .Where(g => g.Title == "Spider-Man")
            .ToList();
        foreach (var g in query1)
            WriteLine(g.Title + " " + g.Studio + " " + g.Genre + " " + g.ReleaseDate);
        WriteLine("query2...Пошук ігор за назвою студії");
        var query2 = context.Games
            .Where(g => g.Studio == "Insomniac Games")
            .ToList();
        foreach (var g in query2)
            WriteLine(g.Title + " " + g.Studio);
        WriteLine("query3...Пошук інформації за назвою студії та гри");
        var query3 = context.Games
            .Where(g => g.Studio == "Insomniac Games" && g.Title == "Spider-Man")
            .ToList();
        foreach (var g in query3)
            WriteLine(g.Title + " " + g.Studio + " " + g.ReleaseDate);
        WriteLine("query4...Пошук ігор за жанром");
        var query4 = context.Games
            .Where(g => g.Genre == "Adventure")
            .ToList();
        foreach (var g in query4)
            WriteLine(g.Title + " " + g.Genre);
        WriteLine("query5...Пошук ігор за роком релізу");
        var query5 = context.Games
            .Where(g => g.ReleaseDate.Year == 2018)
            .ToList();
        foreach (var g in query5)
            WriteLine(g.Title + " " + g.ReleaseDate.Year);
        WriteLine("query6...Відображення інформації про всі однокористувацькі ігри");
        var query6 = context.GameEditions
            .Include("Game")
            .Where(e => e.IsSinglePlayer)
            .ToList();
        foreach (var e in query6)
            WriteLine(e.Game?.Title + " " + e.Game?.Studio + " " + e.Game?.Genre + " " + e.CopiesSold);
        WriteLine("query7...Відображення інформації про всі багатокористувацькі ігри");
        var query7 = context.GameEditions
            .Include("Game")
            .Where(e => e.IsMultiplayer)
            .ToList();
        foreach (var e in query7)
            WriteLine(e.Game?.Title + " " + e.Game?.Studio + " " + e.Game?.Genre + " " + e.CopiesSold);
        WriteLine("query8...Показати гру з максимальною кількістю проданих ігор");
        var query8 = context.GameEditions
            .Include("Game")
            .OrderByDescending(e => e.CopiesSold)
            .FirstOrDefault();
        if (query8 != null)
            WriteLine(query8.Game?.Title + " " + query8.CopiesSold);
        else WriteLine("Ігор не знайдено");
        WriteLine("query9...Відображення Топ-3 найнепопулярніших ігор");
        var query9 = context.GameEditions
            .Include("Game")
            .OrderBy(e => e.CopiesSold)
            .Take(3)
            .ToList();
        foreach (var e in query9)
            WriteLine(e.Game?.Title + " " + e.CopiesSold);

        WriteLine("CRUD");
        Game newGame = new Game
        {
            Title = "Elden Ring",
            Studio = "FromSoftware",
            Genre = "Action",
            ReleaseDate = new DateTime(2025, 12, 25),
        };
        if (!context.Games.Any(g => g.Title == newGame.Title && g.Studio == newGame.Studio))
        {
            context.Games.Add(newGame);
            context.SaveChanges();
            WriteLine($"\nAdded game {newGame.Title}");
        }
        else WriteLine("\nGame already exists");
        ReadKey();

        WriteLine("Enter game title to edit:");
        string title = ReadLine();
        var gameEdit = context.Games.Where(g => g.Title == title).SingleOrDefault();
        if (gameEdit != null)
        {
            WriteLine("What to change? 1 - title, 2 - studio, 3 - genre, 4 - release date: ");
            string choice = ReadLine();
            WriteLine("Enter new value: ");
            string val = ReadLine();
            switch (choice)
            {
                case "1":
                    if (!string.IsNullOrWhiteSpace(val)) gameEdit.Title = val;
                    break;
                case "2":
                    if (!string.IsNullOrWhiteSpace(val)) gameEdit.Studio = val;
                    break;
                case "3":
                    if (!string.IsNullOrWhiteSpace(val)) gameEdit.Genre = val;
                    break;
                case "4":
                    if (DateTime.TryParse(val, out DateTime d)) gameEdit.ReleaseDate = d;
                    break;
                default:
                    WriteLine("Invalid choice");
                    break;
            }
            context.SaveChanges();
            WriteLine($"Game {gameEdit.Title} updated");
        }
        else WriteLine("Game not found");
        ReadKey();

        WriteLine("Enter game title to delete: ");
        string delTitle = ReadLine();
        WriteLine("Enter game studio to delete: ");
        string delStudio = ReadLine();
        var gameDelete = context.Games.Where(g => g.Title == delTitle && g.Studio == delStudio).SingleOrDefault();
        if (gameDelete != null)
        {
            WriteLine($"Delete game {gameDelete.Title} (y/n): ");
            if (ReadLine().ToLower() == "y")
            {
                context.Games.Remove(gameDelete);
                context.SaveChanges();
                WriteLine($"Game {gameDelete.Title} deleted");
            }
            else WriteLine("Deletion cancelled");
        }
        else WriteLine("Game not found");
        ReadKey();
    }
    catch (Exception ex)
    { WriteLine(ex.Message); ReadKey(); }
}
