using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_4
{
    internal class Player
    {
        //creating the instance fields 
        public string playerName;
        public int level;
        public int health;

        public Player()
        {
            Console.WriteLine("Default Constructor has been called");
        }

        public Player(string playerName, int level, int health)
        {
            this.playerName = playerName;
            this.level = level;
            this.health = health;
        }

    }
}
