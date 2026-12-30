using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;

namespace WorldCupTournament
{
    internal class MatchManager
    {
        private Random random = new Random();

        public void SimulateMatch(Match match)
        {
            int homeGoals = 0;
            int awayGoals = 0;

            // Strength difference
            int difference = match.homeTeam.strength - match.awayTeam.strength;

            // Calculate scoring chances
            double homeChance = 0.20 + (difference * 0.008) + 0.02;
            double awayChance = 0.20 - (difference * 0.008);

            // Keep chances within reasonable limits
            homeChance = Math.Max(0.05, Math.Min(0.42, homeChance));
            awayChance = Math.Max(0.05, Math.Min(0.40, awayChance));

            // Simulate 6 scoring opportunities
            for (int i = 0; i < 6; i++)
            {
                if (random.NextDouble() < homeChance)
                    homeGoals++;

                if (random.NextDouble() < awayChance)
                    awayGoals++;
            }

            // Save match result
            match.Result(homeGoals, awayGoals);
            Console.WriteLine();
            match.ShowResult();
            Console.WriteLine();
            // Simulate player statistics
            List<GoalEvent> allGoals = new List<GoalEvent>();

            allGoals.AddRange(SimulatePlayerGoals(match.homeTeam, homeGoals));
            allGoals.AddRange(SimulatePlayerGoals(match.awayTeam, awayGoals));

            allGoals = allGoals.OrderBy(g => g.Minute).ToList();
            foreach (GoalEvent goal in allGoals)
            {
                Console.WriteLine($"{goal.Minute}' GOAL! {goal.PlayerName} ({goal.TeamName})");
            }

            SimulatePlayerCards(match.homeTeam);
            SimulatePlayerCards(match.awayTeam);

            // Show match result

        }
        public List<GoalEvent> SimulatePlayerGoals(Team team, int goals)
        {
            List<GoalEvent> goalEvents = new List<GoalEvent>();
            if (team.playerCount == 0)
            {
                return new List<GoalEvent>();
            }

            for (int i = 0; i < goals; i++)
            {
                bool goalAssigned = false;
                Player scorer = null;
                int goalMinute = random.Next(1, 91);

                while (!goalAssigned)
                {
                    int randomPlayer = random.Next(0, team.playerCount);
                    Player player = team.players[randomPlayer];

                    int chance = 0;

                    switch (player.Position)
                    {
                        case "ATT":
                            chance = 60;
                            break;

                        case "MID":
                            chance = 40;
                            break;

                        case "DEF":
                            chance = 10;
                            break;

                        case "GK":
                            chance = 1;
                            break;
                    }

                    if (random.Next(100) < chance)
                    {
                        player.AddGoal();
                        goalAssigned = true;
                        scorer = player;
                    }
                }

                if (team.playerCount > 1)
                {
                    int assistPlayer;

                    do
                    {
                        assistPlayer = random.Next(0, team.playerCount);
                    } while (team.players[assistPlayer] == scorer);

                    team.players[assistPlayer].AddAssist();
                }
                goalEvents.Add(new GoalEvent
                {
                    Minute = goalMinute,
                    PlayerName = scorer.Name,
                    TeamName = team.Name
                });
            }
            return goalEvents;
        }
        public void SimulatePlayerCards(Team team)
        {
            if (team.playerCount == 0)
                return;

            // Yellow cards
            int yellowCards = random.Next(0, 3);

            for (int i = 0; i < yellowCards; i++)
            {
                int randomPlayer = random.Next(0, team.playerCount);
                Player player = team.players[randomPlayer];

                player.AddYellowCard();
            }

            // Red card - 10% chance
            if (random.Next(100) < 10)
            {
                int randomPlayer = random.Next(0, team.playerCount);
                Player player = team.players[randomPlayer];

                player.AddRedCard();
            }
        }
    }
}
