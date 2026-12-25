using Microsoft.Identity.Client.NativeInterop;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ConsoleApp3Home.Models
{
    public class Game
    {
        [Key]
        public int GameId { get; set; }
        public string? Title { get; set; }
        public string? Studio { get; set; }
        public string? Genre { get; set; }
        public DateTime ReleaseDate { get; set; }

        public virtual List<GameEdition> Editions { get; set; } = new List<GameEdition>();
    }
}
