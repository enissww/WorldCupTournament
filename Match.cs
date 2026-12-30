using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorldCupTournament
{
    internal class Match
    {
        public Team homeTeam;
        public Team awayTeam;
        public int homeGoals;
        public int awayGoals;
        public bool isPlayed;

        public Match(Team hTeam,Team aTeam)
        {
            homeTeam = hTeam;
            awayTeam = aTeam;
            homeGoals = 0;
            awayGoals = 0;
            isPlayed = false;
        }

        public void Result(int hGoals, int aGoals)
        {
            if (isPlayed)
            {
                Console.WriteLine("This match has already been played!");
                return;
            }

            if (hGoals < 0 || aGoals < 0)
            {
                Console.WriteLine("Invalid score!");
                return;
            }

            homeGoals = hGoals;
            awayGoals = aGoals;
            isPlayed = true;

            homeTeam.goalsScored += hGoals;
            homeTeam.goalsConceded += aGoals;

            awayTeam.goalsScored += aGoals;
            awayTeam.goalsConceded += hGoals;

            homeTeam.matchesPlayed++;
            awayTeam.matchesPlayed++;

            if (hGoals > aGoals)
            {
                homeTeam.points += 3;
                homeTeam.wins++;
                awayTeam.losses++;
            }
            else if (aGoals > hGoals)
            {
                awayTeam.points += 3;
                awayTeam.wins++;
                homeTeam.losses++;
            }
            else
            {
                homeTeam.points += 1;
                awayTeam.points += 1;

                awayTeam.draws++;
                homeTeam.draws++;
            }
        }
        public void ShowResult()
        {
            if (!isPlayed)
            {
                Console.WriteLine("Match has not been played yet!");
                return;
            }
            Console.WriteLine($"{homeTeam.Name} {homeGoals} - {awayGoals} {awayTeam.Name}");
        }
    }
}
