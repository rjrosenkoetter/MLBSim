
namespace MLBSimulator
{
    // This class will include the necessary tools to build the schedule of an MLB season.
    // Currently will only build a schedule based on the real 2025 schedule building process
    // and only accept 30 teams in the team list.
    public class ScheduleBuilder
    {
        public Team[] TeamArray { get; set; } = new Team[30];
        public ScheduleBuilder(string fileName)
        {
            StreamReader sr = new StreamReader(fileName);
            int count = 0;
            Random rand = new Random();
            while (!sr.EndOfStream)
            {
                string line = sr.ReadLine();
                string[] components = line.Split(',');
                TeamArray[count++] = new Team(components[0], components[1], components[3], components[2], Convert.ToInt32(components[4]), components[5], Convert.ToInt32(components[6]));
            }
            for (int i = 0; i < 29; i++) // 29 because once the 29th team's array is completed, all arrays will be zeroed out
            {
                int div1 = 0;
                int div2 = 0;
                bool div1Active = true;
                for(int j = 0; j < 30; j++)
                {
                    if (TeamArray[i].GamesRemaining[j] == 0 && i != j)
                    {
                        if (TeamArray[i].Division == TeamArray[j].Division) // if they are in the same division..
                        {
                            SetGamesRemainingArray(i, j, 13, 0, 0);
                        }
                        else if (TeamArray[i].Division[0] == TeamArray[j].Division[0]) // if they are in the same league (American League/National League)
                        {
                            if (TeamArray[i].FourGameSeries == 0 || TeamArray[j].FourGameSeries == 0)
                            {
                                SetGamesRemainingArray(i, j, 6, 1, 0);
                            }
                            else
                            {
                                int start = 0;
                                if (TeamArray[i].Division[0] == 'N') start = 15;

                                int firstDivisionStop = ReturnFirstDivisionStop(TeamArray[i], start);
                                int secondDivisionStop = ReturnSecondDivisionStop(TeamArray[i], start);
                                bool inFirstDivision = j <= firstDivisionStop;
                                int end = 0;
                                if(inFirstDivision)
                                {
                                    end = firstDivisionStop + 1;
                                }
                                else
                                {
                                    end = secondDivisionStop + 1;
                                }
                                int numOfTeamsLeft = 0;
                                int gamesForThisDivision = 0;
                                if(inFirstDivision)
                                {
                                    gamesForThisDivision = TeamArray[i].FourGameSeries - 1;
                                }
                                else
                                {
                                    gamesForThisDivision = TeamArray[i].FourGameSeries;
                                }
                                bool otherTeamInFirstDivision = false;
                                if (((TeamArray[j].Division[2] == 'C' || TeamArray[j].Division[2] == 'W') && TeamArray[i].Division[2] == 'E') || TeamArray[j].Division[2] == 'E' && TeamArray[i].Division[2] == 'C')
                                {
                                    otherTeamInFirstDivision = true;
                                }
                                bool isSecondToLastTeamInDiv = i % 5 == 3;
                                int forcedTeam = -1;
                                for (int k = j; k < end; k++)
                                {
                                    if (TeamArray[k].GamesLeftWithFirstDivision != 0 && otherTeamInFirstDivision) numOfTeamsLeft++;
                                    else if (TeamArray[k].FourGameSeries != 0 && !otherTeamInFirstDivision) numOfTeamsLeft++;

                                    if(isSecondToLastTeamInDiv && ((TeamArray[k].GamesLeftWithFirstDivision == 1 && otherTeamInFirstDivision) || TeamArray[k].FourGameSeries == 1 && !otherTeamInFirstDivision))
                                    {
                                        forcedTeam = k;
                                    }
                                }
                                int seriesLength = rand.Next(1, TeamArray[i].TotalSameLeagueSeries);
                                if (((seriesLength <= TeamArray[i].FourGameSeries || numOfTeamsLeft == gamesForThisDivision || forcedTeam == j) && !(gamesForThisDivision == 1 && forcedTeam != -1 && j != forcedTeam)) && !DoneWithFirstDivision(TeamArray[i], j) && (TeamArray[j].GamesLeftWithFirstDivision != 0 || !otherTeamInFirstDivision))
                                {
                                    SetGamesRemainingArray(i, j, 7, 1, 1);
                                    if(inFirstDivision)
                                    {
                                        TeamArray[i].GamesLeftWithFirstDivision -= 1;
                                    }
                                    if(otherTeamInFirstDivision)
                                    {
                                        TeamArray[j].GamesLeftWithFirstDivision -= 1;
                                    }
                                }
                                else
                                {
                                    SetGamesRemainingArray(i, j, 6, 1, 0);
                                }
                            }
                        }
                        else if (TeamArray[i].Rival == TeamArray[j].Abbreviation)
                        {
                            SetGamesRemainingArray(i, j, 6, 0, 0);
                        }
                        else
                        {
                            SetGamesRemainingArray(i, j, 3, 0, 0);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// This method reduces duplicate code by setting the GamesRemaining and its associated properties in one place.
        /// This method will be called whenever the logic has finished and the program has determined how many games and
        /// if there are any intraleague considerations.
        /// </summary>
        /// <param name="index1">The index of the first team</param>
        /// <param name="index2">The index of the second team</param>
        /// <param name="gamesRemaining">Setting the specific index of the gamesRemaining array</param>
        /// <param name="totalSameLeagueSeries">Modifying this team's amount of remaining intraleague series if needed</param>
        /// <param name="fourGameSeries">Modifying this team's amount of remaining four game series if needed</param>
        public void SetGamesRemainingArray(int index1, int index2, int gamesRemaining,  int totalSameLeagueSeries, int fourGameSeries)
        {
            TeamArray[index1].GamesRemaining[index2] = gamesRemaining;
            TeamArray[index2].GamesRemaining[index1] = gamesRemaining;
            TeamArray[index1].TotalSameLeagueSeries -= totalSameLeagueSeries;
            TeamArray[index2].TotalSameLeagueSeries -= totalSameLeagueSeries;
            TeamArray[index1].FourGameSeries -= fourGameSeries;
            TeamArray[index2].FourGameSeries -= fourGameSeries;
        }
        public bool DoneWithFirstDivision(Team team, int currentNum)
        {
            int boost = 0;
            if(team.Division[0] == 'N')
            {
                boost += 15;
            }
            int firstDivisionStop = ReturnFirstDivisionStop(team, boost);

            if(currentNum <= firstDivisionStop && team.FourGameSeries == 1)
            {
                return true;
            }
            return false;
        }
        public int ReturnFirstDivisionStop(Team team, int boost)
        {
            int firstDivisionStop = boost;
            if (team.Division[2] == 'E')
            {
                firstDivisionStop += 9;
            }
            else
            {
                firstDivisionStop += 4;
            }
            return firstDivisionStop;
        }

        public int ReturnSecondDivisionStop(Team team, int boost)
        {
            int secondDivisionStop = boost;
            if (team.Division[2] == 'W')
            {
                secondDivisionStop += 9;
            }
            else
            {
                secondDivisionStop += 14;
            }
            return secondDivisionStop;
        }
        public (Game[,], int) BuildSchedule()
        {
            int teamArrayLength = TeamArray.Length;
            Game[,] schedule = new Game[teamArrayLength, 210];
            bool[] temporaryTeamArray = new bool[teamArrayLength];
            int day = 0;
            int opposingTeam; int seriesLength; int whenToSchedule;
            Random rand = new Random();
            while(day < 162 || !IsScheduleComplete())
            {
                temporaryTeamArray = FindTempArray(schedule, day);
                int currentTeam = rand.Next(0, teamArrayLength);
                for(int i = 0; i < teamArrayLength; i++)
                {
                    if (!temporaryTeamArray[currentTeam])
                    {
                        (opposingTeam, seriesLength, whenToSchedule) = FindSeries(TeamArray[currentTeam], temporaryTeamArray, currentTeam, day, schedule);
                        if(seriesLength == -1)
                        {
                            break;
                        }
                        (Team awayTeam, Team homeTeam) = DetermineHomeTeam(schedule, TeamArray[currentTeam], TeamArray[opposingTeam], seriesLength);
                        for (int k = whenToSchedule; k < seriesLength + whenToSchedule; k++)
                        {
                            schedule[currentTeam, k] = new Game(awayTeam, homeTeam);
                            schedule[opposingTeam, k] = new Game(awayTeam, homeTeam);
                        }
                        TeamArray[currentTeam].GamesRemaining[opposingTeam] -= seriesLength;
                        TeamArray[opposingTeam].GamesRemaining[currentTeam] -= seriesLength;
                        temporaryTeamArray[currentTeam] = true;
                        temporaryTeamArray[opposingTeam] = true;
                    }
                    currentTeam++;
                    if(currentTeam >= teamArrayLength)
                    {
                        currentTeam = 0;
                    }
                }
                day++;
            }
            return (schedule, day);
        }

        public bool IsScheduleComplete()
        {
            for(int i = 0; i < TeamArray.Length; i++)
            {
                if (TeamArray[i].GamesRemaining.Sum() != 0)
                {
                    return false;
                }
            }
            return true;
        }

        public (int, int, int) FindSeries(Team searchingTeam, bool[] tempTeamArray, int teamNumber, int day, Game[,] schedule)
        {
            int gamesLeft = searchingTeam.GamesRemaining.Sum();
            Random rand = new Random();
            int randomGame = rand.Next(1, gamesLeft + 1);
            int gameSum = 0;
            for(int i = 0; i < searchingTeam.GamesRemaining.Length; i++)
            {
                gameSum += searchingTeam.GamesRemaining[i];
                if(gameSum >= randomGame)
                {
                    if (!CheckIfAvailableGame(searchingTeam, tempTeamArray)) 
                    {
                        return FindSeries(searchingTeam, FindTempArray(schedule, day + 1), teamNumber, day + 1, schedule);
                    }
                    if (tempTeamArray[i])
                    {
                        int j = i;
                        while (tempTeamArray[j] || searchingTeam.GamesRemaining[j] == 0 || teamNumber == j)
                        {
                            if(j + 1 == searchingTeam.GamesRemaining.Length)
                            {
                                j = 0;
                            }
                            else
                            {
                                j++;
                            }
                        }

                        return (j, CalculateSeriesLength(searchingTeam.GamesRemaining[j]), day);
                    }
                    else
                    {
                        return (i, CalculateSeriesLength(searchingTeam.GamesRemaining[i]), day);
                    }
                }
            }
            return (-1, -1, day);
        }

        public bool[] FindTempArray(Game[,] schedule, int day)
        {
            bool[] temporaryTeamArray = new bool[30];
            for (int teams = 0; teams < temporaryTeamArray.Length; teams++)
            {
                temporaryTeamArray[teams] = schedule[teams, day] != null;
                if (!temporaryTeamArray[teams]) 
                {
                    for (int i = 0; i < 11; i++)
                    {
                        if (schedule[teams, i + day] != null)
                        {
                            temporaryTeamArray[teams] = true;
                        }
                    }
                }
                if (day > 161 && TeamArray[teams].GamesRemaining.Sum() == 0)
                {
                    temporaryTeamArray[teams] = true;
                }
            }
            return temporaryTeamArray;
        }

        public bool CheckIfAvailableGame(Team team, bool[] tempTeamArray)
        {
            for(int i = 0; i < tempTeamArray.Length; i++)
            {
                if (!tempTeamArray[i] && team.GamesRemaining[i] != 0)
                {
                    return true;
                }
            }
            return false;
        }

        public int CalculateSeriesLength(int gamesRemaining)
        {
            if(gamesRemaining % 3 == 0)
            {
                return 3;
            }
            else
            {
                Random rand = new Random();
                int randomNumber = rand.Next(1, gamesRemaining / 3 + 1);
                return randomNumber == 1 ? 4 : 3;
            }
        }

        public (Team, Team) DetermineHomeTeam(Game[,] schedule, Team firstTeam, Team secondTeam, int seriesLength)
        {
            Random rand = new Random();
            if(firstTeam.Division == secondTeam.Division)
            {
                if(seriesLength == 3)
                {
                    (int firstTeamHomeGames, int secondTeamHomeGames) = DetermineHomeGamesLeft(schedule, firstTeam, secondTeam);
                    if (firstTeamHomeGames > secondTeamHomeGames)
                    {
                        return (firstTeam, secondTeam);
                    }
                    else if(firstTeamHomeGames < secondTeamHomeGames)
                    {
                        return (secondTeam, firstTeam);
                    }
                    if(rand.Next(0, 2) == 0)
                    {
                        return (firstTeam, secondTeam);
                    }
                    return (secondTeam, firstTeam);
                }

                if(firstTeam.HomeFourGameDivisionSeries == 0 || secondTeam.AwayFourGameDivisionSeries == 0) // need to add logic for same league four game series
                {
                    firstTeam.AwayFourGameDivisionSeries--;
                    secondTeam.HomeFourGameDivisionSeries--;
                    firstTeam.DivisionMatesPlayed.Add(secondTeam.TeamCode);
                    secondTeam.DivisionMatesPlayed.Add(firstTeam.TeamCode);
                    return (firstTeam, secondTeam);
                }
                if(secondTeam.HomeFourGameDivisionSeries == 0 || firstTeam.AwayFourGameDivisionSeries == 0)
                {
                    secondTeam.AwayFourGameDivisionSeries--;
                    firstTeam.HomeFourGameDivisionSeries--;
                    firstTeam.DivisionMatesPlayed.Add(secondTeam.TeamCode);
                    secondTeam.DivisionMatesPlayed.Add(firstTeam.TeamCode);
                    return (secondTeam, firstTeam);
                }
                int forcedFirstTeamGame = IsADivisionRoadOrHomeGameForced(firstTeam);
                int forcedSecondTeamGame = IsADivisionRoadOrHomeGameForced(secondTeam);
                if (forcedFirstTeamGame == 0 || forcedSecondTeamGame == 1 || rand.Next(0, 2) == 0 && forcedFirstTeamGame != 1 && forcedSecondTeamGame != 0)
                {
                    firstTeam.AwayFourGameDivisionSeries--;
                    secondTeam.HomeFourGameDivisionSeries--;
                    firstTeam.DivisionMatesPlayed.Add(secondTeam.TeamCode);
                    secondTeam.DivisionMatesPlayed.Add(firstTeam.TeamCode);
                    return (firstTeam, secondTeam);
                }
                secondTeam.AwayFourGameDivisionSeries--;
                firstTeam.HomeFourGameDivisionSeries--;
                firstTeam.DivisionMatesPlayed.Add(secondTeam.TeamCode);
                secondTeam.DivisionMatesPlayed.Add(firstTeam.TeamCode);
                return (secondTeam, firstTeam);

            }
            return (firstTeam, secondTeam);
        }

        private (int, int) DetermineHomeGamesLeft(Game[,] schedule, Team firstTeam, Team secondTeam)
        {
            int firstTeamHomeGames = 0;
            int secondTeamHomeGames = 0;
            for(int i = 0; i < 210; i++) 
            {
                if (schedule[firstTeam.TeamCode, i] != null && schedule[firstTeam.TeamCode, i].VistingTeam == firstTeam && schedule[firstTeam.TeamCode, i].HomeTeam == secondTeam)
                {
                    firstTeamHomeGames++;
                }
                else if (schedule[firstTeam.TeamCode, i] != null && schedule[firstTeam.TeamCode, i].HomeTeam == firstTeam && schedule[firstTeam.TeamCode, i].VistingTeam == secondTeam)
                {
                    secondTeamHomeGames++;
                }
            }

            return (firstTeamHomeGames, secondTeamHomeGames);
        }

        private int IsADivisionRoadOrHomeGameForced(Team team)
        {
            List<Team> TeamDivisionMates = new List<Team>();
            for(int i = 0; i < 30; i++)
            {
                if (TeamArray[i].Division == team.Division)
                {
                    if (i == team.TeamCode) continue;
                    TeamDivisionMates.Add(TeamArray[i]);
                    if (TeamDivisionMates.Count == 4) break;
                }
            }
            for(int i = 0; i < TeamDivisionMates.Count; i++)
            {
                if (!team.DivisionMatesPlayed.Contains(TeamDivisionMates[i].TeamCode) && TeamDivisionMates[i].HomeFourGameDivisionSeries == 0 && team.HomeFourGameDivisionSeries == 1)
                {
                    return 0;
                }
                if (!team.DivisionMatesPlayed.Contains(TeamDivisionMates[i].TeamCode) && TeamDivisionMates[i].AwayFourGameDivisionSeries == 0 && team.AwayFourGameDivisionSeries == 1)
                {
                    return 1;
                }
            }
            return 2;
        }
    }
}
