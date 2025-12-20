using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MLBSimulator
{
    public class Game
    {
        public Team VistingTeam { get; set; }

        public Team HomeTeam { get; set; }

        public int WinningTeam { get; set; }

        public Game( Team Visitor, Team Home)
        {
            VistingTeam = Visitor;
            HomeTeam = Home;
        }
    }
}
