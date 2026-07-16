using MyApp.Domain.entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Interfaces
{
    public interface IMatchRepository :IRepository<Match>
    {
        Match? GetMatchById(int id);

        List<Match> GetMatchwithPlayers();
    }
}
