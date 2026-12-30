using System;

namespace WorldCupTournament
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Tournament tournament = new Tournament();

            tournament.LoadTeams();
            tournament.LoadPlayers();

            int choice = -1;

            while (choice != 0)
            {
                Console.WriteLine("\n===== WORLD CUP TOURNAMENT =====");
                Console.WriteLine("1. Show all teams");
                Console.WriteLine("2. Generate groups and matches");
                Console.WriteLine("3. Play group stage");
                Console.WriteLine("4. Show group standings");
                Console.WriteLine("5. Show qualified teams");
                Console.WriteLine("6. Play Round of 16");
                Console.WriteLine("7. Play Quarter-finals");
                Console.WriteLine("8. Play Semi-finals");
                Console.WriteLine("9. Play Final");
                Console.WriteLine("10. Show Champion");
                Console.WriteLine("11. Show players of a team");
                Console.WriteLine("12. Show player statistics");
                Console.WriteLine("13. Show Top Scorers");
                Console.WriteLine("0. Exit");

                Console.Write("\nChoose option: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input!");
                    return;
                }

                switch (choice)
                {
                    case 1:
                        tournament.ShowTeams();
                        break;

                    case 2:
                        tournament.GenerateMatches();
                        tournament.ShowGroups();
                        break;

                    case 3:
                        tournament.PlayAllMatches();
                        tournament.ShowMatches();
                        break;

                    case 4:
                        tournament.ShowGroupStandings();
                        break;

                    case 5:
                        tournament.QualifiedTeams();
                        tournament.ShowQualifiedTeams();
                        break;

                    case 6:
                        tournament.PlayRoundOf16();
                        tournament.ShowRoundOf16Winners();
                        break;

                    case 7:
                        tournament.PlayQuarterFinals();
                        tournament.ShowQuarterFinalsWinners();
                        break;

                    case 8:
                        tournament.PlaySemiFinals();
                        tournament.ShowSemiFinalsWinners();
                        break;

                    case 9:
                        tournament.PlayFinal();
                        break;

                    case 10:
                        if (tournament.FinalsWinner[0] != null)
                            Console.WriteLine($"WORLD CUP CHAMPION: {tournament.FinalsWinner[0].Name}");
                        else
                            Console.WriteLine("The tournament has not finished yet!");
                        break;

                    case 11:
                        Console.Write("Enter team name: ");
                        string teamName = Console.ReadLine();

                        Team team = tournament.FindTeam(teamName);

                        if (team != null)
                        {
                            team.ShowPlayers();
                        }
                        else
                        {
                            Console.WriteLine("Team not found!");
                        }
                        break;
                    case 12:
                        Console.Write("Enter team name: ");
                        string statsTeamName = Console.ReadLine();
                        Team statsTeam = tournament.FindTeam(statsTeamName);

                        if (statsTeam != null)
                        {
                            statsTeam.ShowPlayerStats();
                        }
                        else
                        {
                            Console.WriteLine("Team not found!");
                        }
                        break;
                    case 13:
                        tournament.ShowTopScorers();
                        break;

                    case 0:
                          Console.WriteLine("Goodbye!");
                          break;

                    default:
                         Console.WriteLine("Invalid option!");
                        break;
                    }
            }
        }
    }
}