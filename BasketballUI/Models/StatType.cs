using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasketballUI.Models
{
    class StatType
    {
        public int Id { get; set; }

        public string StatName { get; set; } = null!;

        public string StatNameAbr { get; set; } = null!;

        public virtual ICollection<Stat> Stats { get; set; } = new List<Stat>();
    }
}
