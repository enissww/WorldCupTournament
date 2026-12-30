using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorldCupTournament
{
    internal class Player
    {
        public string Name;
        public string Position;
        public int Number;

        public int Goals;
        public int Assists;
        public int YellowCards;
        public int RedCards;

        public Player(string Pname, string Ppos, int Pnum)
        {
            Name = Pname;
            Position = Ppos;
            Number = Pnum;

            Goals = 0;
            Assists = 0;
            YellowCards = 0;
            RedCards = 0;
        }

        public void AddGoal()
        {
            Goals++;
        }
        public void AddAssist()
        {
            Assists++;
        }
        public void AddYellowCard()
        {
            YellowCards++;
        }

        public void AddRedCard()
        {
            RedCards++;
        }
    }
}
