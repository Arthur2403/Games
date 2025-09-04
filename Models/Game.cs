using Games.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Games.Models
{
    public enum GameType { SinglePlayer, MultiPlayer }

    public class Game
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public long DownloadsCount { get; set; } = 0;
        public GameType Type { get; set; }
        public int StudioId { get; set; }
        public Studio? Studio { get; set; }
    }
}
