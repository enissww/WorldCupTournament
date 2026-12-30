using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Linq;
using System.Management.Instrumentation;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace WorldCupTournament
{
    internal class Tournament
    {
        private GroupManager groupManager;
        private KnockoutManager knockoutManager;
        public Tournament()
        {
            groupManager = new GroupManager(Teams, matches);
            knockoutManager = new KnockoutManager(groupManager);
        }
        public Team[] Teams = new Team[32];
        public int teamCount = 0;
        private Random random = new Random();
        public Match[] matches = new Match[64];
        public int matchCount = 0;
        public bool matchesGenerated = false;
        private MatchManager matchManager = new MatchManager();
        Team[,] group = new Team[8, 4];

        public Team[] qualifiedTeams = new Team[16];
        public int qualifiedCount = 0;

        public Team[] roundOf16Winners = new Team[8];
        public int roundOf16WinnerCount = 0;

        public Team[] QuarterFinalsWinner = new Team[4];
        public int QuarterFinalsWinnerCount = 0;

        public Team[] SemiFinalsWinner = new Team[2];
        public int SemiFinalsWinnerCount = 0;

        public Team[] FinalsWinner = new Team[1];
        public void AddTeam(string name)
        {
            if (teamCount < 32)
            {
                Teams[teamCount] = new Team(name);
                teamCount++;

                matchesGenerated = false;
            }
            else
            {
                Console.WriteLine("Maximum number of teams reached");
            }
        }

        public void ShowTeams()
        {
            if (teamCount == 0)
            {
                Console.WriteLine("No teams registered!");
                return;
            }

            for (int i = 0; i < teamCount; i++)
            {
                Teams[i].ShowTeam();
            }
        }

        public Team FindTeam(string name)
        {
            for (int i = 0; i < teamCount; i++)
            {
                if (Teams[i].Name == name)
                {
                    return Teams[i];
                }
            }
            return null;
        }
        public void GenerateMatches()
        {
            groupManager.GenerateMatches(teamCount);

            matchCount = groupManager.MatchCount;
            matchesGenerated = groupManager.MatchesGenerated;
        }

        public void ShowGroups()
        {
            groupManager.ShowGroups();
        }
        public void ShowMatches()
        {
            Console.WriteLine("===== MATCHES =====");
            Console.WriteLine("Matches generated: " + matchesGenerated);
            Console.WriteLine("Match count: " + matchCount);


            if (!matchesGenerated)
            {
                Console.WriteLine("Generate them first!");
                return;
            }
            for (int i = 0; i < matchCount; i++)
            {
                matches[i].ShowResult();
            }
        }
       
        public void PlayAllMatches()
        {
            if (!matchesGenerated)
            {
                Console.WriteLine("Generate matches first!");
                return;
            }

            for (int i = 0; i < matchCount; i++)
            {
                if (!matches[i].isPlayed)
                {
                    matchManager.SimulateMatch(matches[i]);
                }
            }

            Console.WriteLine("All matches have been played!");
        }
        public void LoadTeams()
        {
            string[] lines = File.ReadAllLines("teams.txt");

            foreach (string line in lines)
            {
                string[] parts = line.Split(',');

                string name = parts[0];
                int strength = int.Parse(parts[1]);

                Team newTeam = new Team(name);
                newTeam.strength = strength;

                Teams[teamCount] = newTeam;
                teamCount++;
            }

            Console.WriteLine("Teams loaded successfully!");
        }

        public void ShowGroupStandings()
        {
            groupManager.ShowGroupStandings();
        }
        public Team[] SortGroup(int groupIndex)
        {
            return groupManager.SortGroup(groupIndex);
        }
        public void QualifiedTeams()
        {
            qualifiedCount = 0;

            for (int i = 0; i < 8; i++)
            {
                Team[] sortedTeams = groupManager.SortGroup(i);

                qualifiedTeams[qualifiedCount] = sortedTeams[0];
                qualifiedCount++;

                qualifiedTeams[qualifiedCount] = sortedTeams[1];
                qualifiedCount++;

            }
            knockoutManager.SetQualifiedTeams(qualifiedTeams, qualifiedCount);
        }

        public void ShowQualifiedTeams()
        {

            knockoutManager.ShowQualifiedTeams();
        }
        public void PlayRoundOf16()
        {
            knockoutManager.PlayRoundOf16();
        }
        public void PlayQuarterFinals()
        {
            knockoutManager.PlayQuarterFinals();
        }
        public void PlaySemiFinals()
        {
          knockoutManager.PlaySemiFinals();
        }
        public void PlayFinal()
        {
            knockoutManager.PlayFinal();
        }
        public void ShowRoundOf16Winners()
        {
            Console.WriteLine("===== ROUND OF 16 WINNERS =====");

            for (int i = 0; i < roundOf16WinnerCount; i++)
            {
                Console.WriteLine($"{i + 1}. {roundOf16Winners[i].Name}");
            }
        }

        public void ShowQuarterFinalsWinners()
        {
            Console.WriteLine("===== QUARTER-FINAL WINNERS =====");

            for (int i = 0; i < QuarterFinalsWinnerCount; i++)
            {
                Console.WriteLine($"{i + 1}. {QuarterFinalsWinner[i].Name}");
            }
        }

        public void ShowSemiFinalsWinners()
        {
            Console.WriteLine("===== SEMI-FINAL WINNERS =====");

            for (int i = 0; i < SemiFinalsWinnerCount; i++)
            {
                Console.WriteLine($"{i + 1}. {SemiFinalsWinner[i].Name}");
            }
        }
        public void LoadPlayers()
        {
            if (!File.Exists("players.txt"))
            {
                Console.WriteLine("Players file not found!");
                return;
            }

            string[] lines = File.ReadAllLines("players.txt");
            Team currentTeam = null;

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                if (!line.Contains(","))
                {
                    currentTeam = FindTeam(line.Trim());

                    if (currentTeam == null)
                        Console.WriteLine($"Team {line} not found!");

                    continue;
                }

                if (currentTeam == null)
                    continue;

                string[] data = line.Split(',');

                string name = data[0].Trim();
                string position = data[1].Trim();
                int number = int.Parse(data[2].Trim());

                Player player = new Player(name, position, number);

                currentTeam.AddPlayer(player);
            }
            Console.WriteLine("Players loaded successfully!");
        }

        public void ShowTopScorers()
        {
            Dictionary<Player, string> allPlayers = new Dictionary<Player, string>();

            for (int i = 0; i < teamCount; i++)
            {
                Team team = Teams[i];

                for (int j = 0; j < team.playerCount; j++)
                {
                    allPlayers.Add(team.players[j], team.Name);
                }
            }

            var sortedPlayers = allPlayers
                        .OrderByDescending(x => x.Key.Goals)
                        .ToList();

            Console.WriteLine();
            Console.WriteLine("============== TOP SCORERS ==============");
            Console.WriteLine($"{"Player",-20} {"Team",-20} {"Goals",-10} {"Assists",-10}");
            Console.WriteLine(new string('-', 42));

            for (int i = 0; i < Math.Min(10, sortedPlayers.Count); i++)
            {
                var entry = sortedPlayers[i];

                Player player = entry.Key;
                string teamName = entry.Value;

                Console.WriteLine(
                    $"{player.Name,-20} " +
                    $"{teamName,-20} " +
                    $"{player.Goals,-10} " +
                    $"{player.Assists,-10}");
            }
        }
    }
}
