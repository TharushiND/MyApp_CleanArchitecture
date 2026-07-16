using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Domain.entities
{
    public class PlayerMatchMapping
    {
        public int PlayerId { get; set; }
        public Player? Player { get; set; }

        public int MatchId { get; set; }
        public Match? Match { get; set; }

    }
}
