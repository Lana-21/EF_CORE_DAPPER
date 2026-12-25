using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3Home.Models
{
    public class GamesContext : DbContext
    {
        public GamesContext() { }

        public virtual DbSet<Game> Games { get; set; }
        public virtual DbSet<GameEdition> GameEditions { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            => optionsBuilder.UseSqlServer(
                "data source=(localdb)\\MSSQLLocalDB;initial catalog=_DBGames;integrated security=True;MultipleActiveResultSets=true;TrustServerCertificate=True");
    }
}
