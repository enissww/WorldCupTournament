using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorldCupTournament
{
    internal class KnockoutManager
    {
        private MatchManager matchManager = new MatchManager();
        private GroupManager groupManager;

        private Team[] qualifiedTeams;
        private int qualifiedCount;
        private Random random = new Random();
        private int roundOf16WinnerCount = 0;

        private Team[] roundOf16Winners = new Team[8];
        private int roundOf16Count = 0;
        private Team[] QuarterFinalsWinner = new Team[4];
        private int QuarterFinalsWinnerCount = 0;

        private Team[] SemiFinalsWinner = new Team[2];
        private int SemiFinalsWinnerCount = 0;

        private Team[] FinalsWinner = new Team[1];

        public KnockoutManager(GroupManager groupManager)
        {
            this.groupManager = groupManager;
        }
        
        public void SetQualifiedTeams(Team[] teams, int count)
        {
            qualifiedTeams = teams;
            qualifiedCount = count;
        }
        public void ShowQualifiedTeams()
        {

            Console.WriteLine("===== QUALIFIED TEAMS =====");

            for (int i = 0; i < qualifiedCount; i++)
            {
                Console.WriteLine($"{i + 1}. {qualifiedTeams[i].Name}");
            }
        }
        public void PlayRoundOf16()
        {
            if (qualifiedCount != 16)
            {
                Console.WriteLine("Not enough teams");
                return;
            }

            for (int i = 0; i < qualifiedCount; i += 2)
            {
                Team team1 = qualifiedTeams[i];
                Team team2 = qualifiedTeams[i + 1];

                Match Round16 = new Match(team1, team2);
                matchManager.SimulateMatch(Round16);

                if (Round16.homeGoals > Round16.awayGoals)
                {
                    team1.wins++;
                    team2.losses++;
                    roundOf16Winners[roundOf16WinnerCount] = team1;
                    roundOf16WinnerCount++;
                }
                else if (Round16.homeGoals < Round16.awayGoals)
                {
                    team1.losses++;
                    team2.wins++;

                    roundOf16Winners[roundOf16WinnerCount] = team2;
                    roundOf16WinnerCount++;
                }
                else
                {
                    int penaltiesWinner = random.Next(0, 2);

                    if (penaltiesWinner == 0)
                    {
                        roundOf16Winners[roundOf16WinnerCount] = team1;
                        roundOf16WinnerCount++;
                    }
                    else
                    {
                        roundOf16Winners[roundOf16WinnerCount] = team2;
                        roundOf16WinnerCount++;
                    }
                }
            }
        }
        public void PlayQuarterFinals()
        {
            if (roundOf16WinnerCount != 8)
            {
                Console.WriteLine("not enough teams");
                return;
            }

            for (int i = 0; i < roundOf16WinnerCount; i += 2)
            {
                Team team1 = roundOf16Winners[i];
                Team team2 = roundOf16Winners[i + 1];
                Match QuarterFinals = new Match(team1, team2);

                matchManager.SimulateMatch(QuarterFinals);

                if (QuarterFinals.awayGoals < QuarterFinals.homeGoals)
                {
                    team1.wins++;
                    team2.losses++;

                    QuarterFinalsWinner[QuarterFinalsWinnerCount] = team1;
                    QuarterFinalsWinnerCount++;
                }
                else if (QuarterFinals.awayGoals > QuarterFinals.homeGoals)
                {
                    team1.losses++;
                    team2.wins++;

                    QuarterFinalsWinner[QuarterFinalsWinnerCount] = team2;
                    QuarterFinalsWinnerCount++;
                }
                else
                {
                    int penaltiesWinner = random.Next(0, 2);

                    if (penaltiesWinner == 0)
                    {
                        QuarterFinalsWinner[QuarterFinalsWinnerCount] = team1;
                        QuarterFinalsWinnerCount++;
                    }
                    else
                    {
                        QuarterFinalsWinner[QuarterFinalsWinnerCount] = team2;
                        QuarterFinalsWinnerCount++;
                    }
                }
            }
        }
        public void PlaySemiFinals()
        {
            if (QuarterFinalsWinnerCount != 4)
            {
                Console.WriteLine("not enough teams");
                return;
            }

            for (int i = 0; i < QuarterFinalsWinnerCount; i += 2)
            {
                Team team1 = QuarterFinalsWinner[i];
                Team team2 = QuarterFinalsWinner[i + 1];
                Match SemiFinals = new Match(team1, team2);

                matchManager.SimulateMatch(SemiFinals);

                if (SemiFinals.awayGoals < SemiFinals.homeGoals)
                {
                    team1.wins++;
                    team2.losses++;

                    SemiFinalsWinner[SemiFinalsWinnerCount] = team1;
                    SemiFinalsWinnerCount++;
                }
                else if (SemiFinals.awayGoals > SemiFinals.homeGoals)
                {
                    team1.losses++;
                    team2.wins++;

                    SemiFinalsWinner[SemiFinalsWinnerCount] = team2;
                    SemiFinalsWinnerCount++;
                }
                else
                {
                    int penaltiesWinner = random.Next(0, 2);

                    if (penaltiesWinner == 0)
                    {
                        SemiFinalsWinner[SemiFinalsWinnerCount] = team1;
                        SemiFinalsWinnerCount++;
                    }
                    else
                    {
                        SemiFinalsWinner[SemiFinalsWinnerCount] = team2;
                        SemiFinalsWinnerCount++;
                    }
                }


            }
        }
        public void PlayFinal()
        {
            if (SemiFinalsWinnerCount != 2)
            {
                Console.WriteLine("not enough teams");
                return;
            }

            Team team1 = SemiFinalsWinner[0];
            Team team2 = SemiFinalsWinner[1];

            Match Final = new Match(team1, team2);

            matchManager.SimulateMatch(Final);

            if (Final.homeGoals > Final.awayGoals)
            {
                team1.wins++;
                team2.losses++;

                FinalsWinner[0] = team1;
            }
            else if (Final.awayGoals > Final.homeGoals)
            {
                team1.losses++;
                team2.wins++;

                FinalsWinner[0] = team2;
            }
            else
            {
                int penaltiesWinner = random.Next(0, 2);

                if (penaltiesWinner == 0)
                {
                    FinalsWinner[0] = team1;
                }
                else
                {
                    FinalsWinner[0] = team2;
                }
            }

            Console.WriteLine($"WORLD CUP CHAMPION: {FinalsWinner[0].Name}");
        }
    }
}
