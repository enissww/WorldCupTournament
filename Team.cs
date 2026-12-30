using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading.Tasks;

namespace WorldCupTournament
{
    internal class Team
    {
        public string Name;
        public int strength;
        public int goalsScored;
        public int goalsConceded;
        public int points;
        public int wins;
        public int losses;
        public int draws;
        public int matchesPlayed;

        public Player[] players = new Player[26];
        public int playerCount = 0;

        public Team(string name)
        {
            Name = name;
            strength = 0;
            goalsScored = 0;
            goalsConceded = 0;
            points = 0;
            wins = 0;
            losses = 0;
            draws = 0;
            matchesPlayed = 0;
        }
        public Team(string N, int str, int gS, int gC, int P, int W,int L, int D)
        {
            Name = N;
            strength = str;
            goalsScored = gS;
            goalsConceded = gC;
            points = P; wins = W; losses = L; draws = D;
            matchesPlayed = W + L + D;
        }
        public void AddPlayer(Player player)
        {
            if (playerCount >= players.Length)
            {
                Console.WriteLine("Team is full!");
                return;
            }

            players[playerCount] = player;
            playerCount++;
        }
        
        public void ShowPlayers()
        {
            for (int i = 0; i < playerCount; i++)
            {
                Console.WriteLine($"{players[i].Number}. {players[i].Name} - {players[i].Position}");
            }
        }
        public Player FindPlayer(string name)
        {
            for (int i = 0; i < playerCount; i++)
            {
                if (players[i].Name == name)
                {
                    return players[i];
                }
            }
            return null;
        }
        public void ShowPlayerStats()
        {
            if(playerCount == 0)
            {
                Console.WriteLine("No players in this team!");
                return;
            }

            Console.WriteLine($"===== {Name} - PLAYER STATISTICS =====");
            
            for (int i = 0;i < playerCount;i++)
            {
                Player player = players[i];

                Console.WriteLine(
            $"{player.Name} | #{player.Number} | " +
            $"Goals: {player.Goals} | " +
            $"Assists: {player.Assists} | " +
            $"Yellow Cards: {player.YellowCards} | " +
            $"Red Cards: {player.RedCards}");
            }
        }
        public void ShowTeam()
        {
            Console.WriteLine();
            Console.WriteLine("================================");
            Console.WriteLine($"           {Name}");
            Console.WriteLine("================================");
            Console.WriteLine($"{"Strength:",-20} {strength}");
            Console.WriteLine($"{"Matches Played:",-20} {matchesPlayed}");
            Console.WriteLine($"{"Wins:",-20} {wins}");
            Console.WriteLine($"{"Losses:",-20} {losses}");
            Console.WriteLine($"{"Draws:",-20} {draws}");
            Console.WriteLine($"{"Goals Scored:",-20} {goalsScored}");
            Console.WriteLine($"{"Goals Conceded:",-20} {goalsConceded}");
            Console.WriteLine($"{"Points:",-20} {points}");
            Console.WriteLine("================================");
        }
    }
}
