using System.ComponentModel.DataAnnotations;

namespace ConsoleApp3Home.Models
{
    public class GameEdition
    {
        [Key]
        public int GameEditionId { get; set; }
        public bool IsSinglePlayer { get; set; }
        public bool IsMultiplayer { get; set; }
        public int CopiesSold { get; set; }
        public int GameId { get; set; }

        public Game? Game { get; set; }
    }
}
