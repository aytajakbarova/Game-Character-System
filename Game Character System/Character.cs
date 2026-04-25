
using System;
using System.Collections.Generic;
using System.Text;

namespace Game_Character_System
{
    class Character
    {
        private string name;
        private int health;
        private int mana;
        private int level;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public int Health
        {
            get { return health; }
            set
            {
                if (value < 0)
                    health = 0;
                else
                    health = value;
            }
        }

        public int Mana
        {
            get { return mana; }
            set
            {
                if (value < 0)
                    mana = 0;
                else
                    mana = value;
            }
        }

        public int Level
        {
            get { return level; }
            set { level = value; }
        }

        public Character(string name, int health, int mana, int level)
        {
            Name = name;
            Health = health;
            Mana = mana;
            Level = level;
        }

        public virtual void Attack()
        {
            if (Health == 0)
            {
                Console.WriteLine(Name + "  attack edə bilməz");
                return;
            }

            Console.WriteLine(Name + " hücum edir");
        }
    }
}

      
