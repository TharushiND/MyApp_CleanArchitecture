using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Domain.entities
{
    public class Match
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public ICollection<PlayerMatchMapping> PlayerMatches { get; set; }
         = new List<PlayerMatchMapping>();
    }
}
