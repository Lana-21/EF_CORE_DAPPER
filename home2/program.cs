using static System.Console;
using System.Data;
using ConsoleApp2Home.Models;
OutputEncoding = System.Text.Encoding.UTF8;

try
{
    CountriesContext db = new();
    WriteLine("query1...Відобразити всю інформацію про країни");
    var query1 = db.Countries
    .Select(c => new
    {
        c.Name,
        Capital = c.Cities
            .Where(ci => ci.IsCapital)
            .Select(ci => ci.Name)
            .FirstOrDefault(),
        c.AreaSqKm,
        Continent = c.Continent.Name,
        Population = c.Cities.Sum(ci => ci.Population)
    })
    .OrderBy(res => res.Name);
    foreach (var item in query1)
    {
        WriteLine($"{item.Name} {item.Capital} {item.AreaSqKm} {item.Continent} {item.Population}");
    }
    ReadKey();

    WriteLine("query2...Відображати назви столиць;");
    var query2 = db.Countries
        .Select(c => new
        {
            c.Name,
            Capital = c.Cities
                .Where(ci => ci.IsCapital)
                .Select(ci => ci.Name)
                .FirstOrDefault()
        });
    foreach (var item in query2)
    {
        WriteLine($"{item.Name} {item.Capital}");
    }
    ReadKey();

    WriteLine("query3...Відображати назви всіх європейських країн;");
    var query3 = db.Countries
        .Where(c => c.Continent.Name == "Europe")
        .Select(c => new
        {
            c.Name,
            Continent = c.Continent.Name
        });
    foreach (var item in query3)
    {
        WriteLine($"{item.Name} {item.Continent}");
    }
    ReadKey();

    WriteLine("query4...Покажіть усі країни, у назвах яких є літери a, u;");
    var query4 = db.Countries
        .Where(c => c.Name.Contains("a") && c.Name.Contains("u"))
        .Select(c => c.Name);
    foreach (var name in query4)
    {  
        WriteLine(name); 
    }
    ReadKey();

    WriteLine("query5...Відображати назви країн, територія яких знаходиться в межах зазначеного діапазону;");
    var query5 = db.Countries
        .Where(c => c.AreaSqKm >= 200000 && c.AreaSqKm <= 700000)
        .Select(c => new 
        { 
            c.Name,
            c.AreaSqKm
        });
    foreach (var item in query5)
    {
        WriteLine($"{item.Name} {item.AreaSqKm}");
    }
    ReadKey();

    WriteLine("query6...Відображати назви країн з кількістю жителів більше зазначеної;");
    int minPopulation = 500000;
    var query6 = db.Countries
        .Where(c => c.Cities.Sum(ci => ci.Population) > minPopulation)
        .Select(c => new
        {
            c.Name,
            Population = c.Cities.Sum(ci => ci.Population)
        })
        .OrderByDescending(res => res.Population);
    foreach (var item in query6)
    {
        WriteLine($"{item.Name} {item.Population}");
    }
    ReadKey();

    WriteLine("query7...Показати топ-5 країн за кількістю жителів;");
    var query7 = db.Countries
        .Select(c => new
        {
            c.Name,
            Population = c.Cities.Sum(ci => ci.Population)
        })
        .OrderByDescending(x => x.Population)
        .Take(5);
    foreach (var item in query7)
    {
        WriteLine($"{item.Name} {item.Population}");
    }
    ReadKey();

    WriteLine("query8...Покажіть країну з найбільшою кількістю жителів;");
    var query8 = db.Countries
        .Select(c => new
        {
            c.Name,
            Population = c.Cities.Sum(ci => ci.Population)
        })
        .OrderByDescending(x => x.Population)
        .FirstOrDefault();
    if (query8 != null) WriteLine($"{query8.Name} {query8.Population}");
    else WriteLine("No data available");
    ReadKey();

    WriteLine("query9...Показати країну з найменшою площею в Африці;");
    var query9 = db.Countries
        .Where(c => c.Continent.Name == "Africa")
        .OrderBy(c => c.AreaSqKm)
        .Select(c => new
        {
            c.Name,
            c.AreaSqKm
        })
        .FirstOrDefault();
    if (query9 != null) WriteLine($"{query9.Name} — {query9.AreaSqKm}");
    else WriteLine("No African countries");
    ReadKey();

    WriteLine("query10...Показати загальну кількість країн;");
    int sumCountries = db.Countries.Count();
    WriteLine($"All countries: {sumCountries}");
    ReadKey();

    WriteLine("query11...Показати частину світу з максимальною кількістю країн;");
    var query11 = db.Countries
        .GroupBy(c => c.Continent.Name)
        .OrderByDescending(gr => gr.Count())
        .Select(gr => gr.Key)
        .FirstOrDefault();
    if (query11 != null) WriteLine(query11);
    else WriteLine("No data available");
    ReadKey();

    WriteLine("query12...Показати кількість країн у кожній частині світу;");
    var query12 = db.Countries
        .GroupBy(c => c.Continent.Name)
        .Select(gr => new
        {
            Continent = gr.Key,
            CountriesCount = gr.Count()
        });
    foreach (var item in query12)
    {
        WriteLine($"{item.Continent} {item.CountriesCount}");
    }
    ReadKey();

    WriteLine("query13...Показати кількість жителів у кожній частині світу;");
    var query13 = db.Countries
        .GroupBy(c => c.Continent.Name)
        .Select(gr => new
        {
            Continent = gr.Key,
            Population = gr.Sum(c => c.Cities.Sum(ci => ci.Population))
        });
    foreach (var item in query13)
    {
        WriteLine($"{item.Continent} {item.Population}");
    }
    ReadKey();

       // Create 
   var cont = new Continent { Name = "America" };
   if (!db.Continents.Any(c => c.Name == cont.Name))
   {
       db.Continents.Add(cont);
       db.SaveChanges();
       WriteLine("Added");
   }
   else WriteLine("Already exists");
       // Update 
       var country = db.Countries.FirstOrDefault(c => c.Name == "Ukraine");
   if (country != null)
   {
       country.AreaSqKm = 603628.00m;
       db.SaveChanges();
       WriteLine("Updated");
   }
   else WriteLine("Not found");
       // Delete 
       var toDelete = db.Continents.FirstOrDefault(c => c.Name == "America");
   if (toDelete != null)
   {
       db.Continents.Remove(toDelete);
       db.SaveChanges();
       WriteLine("Deleted");
   }
   else WriteLine("Not found");
}
catch (Exception ex)
{ WriteLine(ex.Message); ReadKey(); }
