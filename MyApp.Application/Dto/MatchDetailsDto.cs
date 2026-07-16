using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Dto
{
    public class MatchDetailsDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }

        public List<MatchPlayerDto> Players { get; set; }
            = new();
    }
}
