using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasketballUI.Models
{
    class Schedule
    {
        public string? Location { get; set; }

        public DateTimeOffset GameDateTime { get; set; }

        public string HomeTeam { get; set; } = null!;

        public string AwayTeam { get; set; } = null!;
    }
}
