using System;
using System.Collections.Generic;
using System.Text;

namespace Game_Character_System
{
    class Archer : Character
    {
        public Archer(string name, int health, int mana, int level)
            : base(name, health, mana, level) { }

        public override void Attack()
        {
            if (Health == 0)
            {
                Console.WriteLine(Name + " ölüdür");
                return;
            }

            Console.WriteLine(Name + " uzaqdan atdi");
        }
    }
}