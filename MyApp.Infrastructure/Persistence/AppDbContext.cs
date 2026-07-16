using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyApp.Domain.entities;
using Microsoft.EntityFrameworkCore;

namespace MyApp.Infrastructure.Persistence
{
    public class AppDbContext :DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Player> Players { get; set; }

        public DbSet<Match> Matches { get; set; }
        public DbSet<PlayerMatchMapping> PlayerMatchMAppings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PlayerMatchMapping>()
                .HasKey(pm => new { pm.PlayerId, pm.MatchId });

            base.OnModelCreating(modelBuilder);
        }
    }
}
