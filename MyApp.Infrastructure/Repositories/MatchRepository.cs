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
    public class MatchRepository : Repository<Match>, IMatchRepository
    {
        private readonly AppDbContext _context;
        public MatchRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public Match? GetMatchById(int id)
        {
            return _context.Matches
                .Include(c => c.PlayerMatches)
                .ThenInclude(sc => sc.Player)
                .FirstOrDefault(c => c.Id == id);
        }

        public List<Match> GetMatchwithPlayers()
        {
            return _context.Matches
                .Include(c => c.PlayerMatches)
                .ThenInclude(sc => sc.Player)
                .ToList();
        }
    }
}
