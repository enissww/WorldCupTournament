using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorldCupTournament
{
    internal class GroupManager
    {
        private Team[] Teams;
        private Match[] matches;
        private Team[,] group;

        private int matchCount = 0;
        private bool matchesGenerated = false;

        private Random random = new Random();

        public GroupManager(Team[] teams, Match[] matches)
        {
            Teams = teams;
            this.matches = matches;
            group = new Team[8, 4];
        }

        public int MatchCount
        {
            get { return matchCount; }
        }

        public bool MatchesGenerated
        {
            get { return matchesGenerated; }
        }

        public void GenerateMatches(int teamCount)
        {
            if (matchesGenerated)
            {
                Console.WriteLine("The matches are generated already!");
                return;
            }

            if (teamCount != 32)
            {
                Console.WriteLine("Not enough teams!");
                return;
            }

            int[] shuffled = new int[32];

            for (int i = 0; i < 32; i++)
            {
                shuffled[i] = i;
            }

            for (int i = shuffled.Length - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);

                int temp = shuffled[i];
                shuffled[i] = shuffled[j];
                shuffled[j] = temp;
            }

            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    group[i, j] = Teams[shuffled[i * 4 + j]];
                }
            }

            for (int g = 0; g < 8; g++)
            {
                for (int i = 0; i < 4; i++)
                {
                    for (int j = i + 1; j < 4; j++)
                    {
                        matches[matchCount] =
                            new Match(group[g, i], group[g, j]);

                        matchCount++;
                    }
                }
            }

            matchesGenerated = true;
        }

        public void ShowGroups()
        {
            for (int i = 0; i < 8; i++)
            {
                Console.WriteLine($"Group {(char)('A' + i)}:");

                for (int j = 0; j < 4; j++)
                {
                    Console.WriteLine(group[i, j].Name);
                }

                Console.WriteLine();
            }
        }

        public void ShowGroupStandings()
        {
            for (int i = 0; i < 8; i++)
            {
                Console.WriteLine($"Group {(char)('A' + i)}:");

                Team[] groupTeams = new Team[4];

                for (int j = 0; j < 4; j++)
                {
                    groupTeams[j] = group[i, j];
                }

                for (int j = 0; j < 4; j++)
                {
                    for (int k = j + 1; k < 4; k++)
                    {
                        int goalDifference1 =
                            groupTeams[j].goalsScored -
                            groupTeams[j].goalsConceded;

                        int goalDifference2 =
                            groupTeams[k].goalsScored -
                            groupTeams[k].goalsConceded;

                        if (groupTeams[k].points > groupTeams[j].points ||
                            (groupTeams[k].points == groupTeams[j].points &&
                            goalDifference2 > goalDifference1))
                        {
                            Team temp = groupTeams[j];
                            groupTeams[j] = groupTeams[k];
                            groupTeams[k] = temp;
                        }
                    }
                }

                for (int j = 0; j < 4; j++)
                {
                    Console.WriteLine(
                        $"{j + 1}. {groupTeams[j].Name} | " +
                        $"Points: {groupTeams[j].points} | " +
                        $"GD: {groupTeams[j].goalsScored - groupTeams[j].goalsConceded} | " +
                        $"W: {groupTeams[j].wins} | " +
                        $"D: {groupTeams[j].draws} | " +
                        $"L: {groupTeams[j].losses}");
                }

                Console.WriteLine();
            }
        }
        public Team[] SortGroup(int groupIndex)
        {
            Team[] groupTeams = new Team[4];

            for (int j = 0; j < 4; j++)
            {
                groupTeams[j] = group[groupIndex, j];
            }

            for (int j = 0; j < 4; j++)
            {
                for (int k = j + 1; k < 4; k++)
                {
                    int gd1 = groupTeams[j].goalsScored - groupTeams[j].goalsConceded;
                    int gd2 = groupTeams[k].goalsScored - groupTeams[k].goalsConceded;

                    if (groupTeams[k].points > groupTeams[j].points ||
                        (groupTeams[k].points == groupTeams[j].points && gd2 > gd1))
                    {
                        Team temp = groupTeams[j];
                        groupTeams[j] = groupTeams[k];
                        groupTeams[k] = temp;
                    }
                }
            }

            return groupTeams;
        }
    }
}
