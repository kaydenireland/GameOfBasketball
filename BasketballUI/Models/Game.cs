using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasketballUI.Models
{
    class Game
    {
        public int Id { get; set; }

        public int HomeTeamId { get; set; }

        public int AwayTeamId { get; set; }

        public string? Location { get; set; }

        public DateTimeOffset GameDateTime { get; set; }

    }
}
