using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Dto
{
    public class PlayerDetailsDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Level { get; set; }

        public List<PlayerMatchDto> Matches { get; set; }
            = new();
    }
}
