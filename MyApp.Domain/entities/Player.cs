using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Domain.entities
{
    public class Player
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;    

        public string Level { get; set; }

        public ICollection<PlayerMatchMapping> PlayerMaches { get; set; }
         = new List<PlayerMatchMapping>();
    }
}
