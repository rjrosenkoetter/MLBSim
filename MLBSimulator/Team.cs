using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MLBSimulator
{
    public class Team
    {
        public string CityName { get; set; }

        public string TeamName { get; set; }

        public string Abbreviation { get; set; }

        public string Division { get; set; }

        public int ELO { get; set; }

        public string Rival { get; set; }

        public int FourGameSeries { get; set; } = 2;

        public int TotalSameLeagueSeries { get; set; } = 10;

        public int GamesLeftWithFirstDivision { get; set; } = 1;

        public int HomeFourGameDivisionSeries { get; set; } = 2;

        public int AwayFourGameDivisionSeries { get; set; } = 2;

        public List<int> DivisionMatesPlayed { get; set; } = new List<int>();

        public int HomeFourGameSameleagueSeries { get; set; } = 1;

        public int InterLeagueSeries { get; set; } = 7;
        public int[] GamesRemaining { get; set; } = new int[30];

        public int TeamCode { get; set; }

        public Team(string cityName, string teamName, string division, string abr, int elo, string rival, int code)
        {
            CityName = cityName;    
            TeamName = teamName;
            Division = division;
            Abbreviation = abr;
            ELO = elo;
            Rival = rival;
            TeamCode = code;
        }
    }
}
