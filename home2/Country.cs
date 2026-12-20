using System;
using System.Collections.Generic;

namespace ConsoleApp2Home.Models;

public partial class Country
{
    public int Id { get; set; }

    public int ContinentId { get; set; }

    public string Name { get; set; } = null!;

    public decimal AreaSqKm { get; set; }

    public virtual ICollection<City> Cities { get; set; } = new List<City>();

    public virtual Continent Continent { get; set; } = null!;
}
