using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment12._3._2.Models
{
    public class Leaderboard
    {
        public int Id { get; set; }
        public required string PlayerName { get; set; }
        public required int Score { get; set; }
    }
}
