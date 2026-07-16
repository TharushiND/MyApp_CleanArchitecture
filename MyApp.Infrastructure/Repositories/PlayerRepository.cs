using MyApp.Application.Interfaces;
using MyApp.Domain.entities;
using MyApp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Infrastructure.Repositories
{
    public class PlayerRepository :Repository<Player>,IPlayerRepository
    {
        private readonly AppDbContext _context;
        public PlayerRepository(AppDbContext context) : base(context) 
        { 
            _context = context;
        }

        public Player? GetPlayerById(int id)
        {
            return _context.Players
                .Include(s => s.PlayerMaches)
                .ThenInclude(sc => sc.Match)
                .FirstOrDefault(s => s.Id == id);
        }

        public void AssignPlayer(PlayerMatchMapping playerMatch)
        {
            _context.PlayerMatchMAppings.Add(playerMatch);
        }

        public List<Player> GetPlayersWithMatches()
        {
            return _context.Players
                .Include(s => s.PlayerMaches)
                .ThenInclude(sc => sc.Match)
                .ToList();
        }
    }
}
