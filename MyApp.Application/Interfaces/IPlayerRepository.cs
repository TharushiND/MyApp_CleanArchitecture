using MyApp.Domain.entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Interfaces
{
    public interface IPlayerRepository :IRepository<Player>
    {
        Player? GetPlayerById(int id);

        List<Player> GetPlayersWithMatches();

        void AssignPlayer(PlayerMatchMapping playerMatch);
    }
}
