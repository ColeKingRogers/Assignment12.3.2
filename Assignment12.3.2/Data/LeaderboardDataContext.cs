using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment12._3._2.Data
{
    public class LeaderboardDataContext :DbContext
    {
        public LeaderboardDataContext(DbContextOptions<LeaderboardDataContext> options) : base(options)
        {
        }
        public DbSet<Models.Leaderboard> Leaderboards { get; set; }
    }
}
