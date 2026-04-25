using System;
using System.Collections.Generic;
using System.Text;

namespace Game_Character_System
{
    class Mage : Character
    {
        public Mage(string name, int health, int mana, int level)
            : base(name, health, mana, level) { }

        public override void Attack()
        {
            if (Health == 0)
            {
                Console.WriteLine(Name + " ölüdür");
                return;
            }

            if (Mana >= 10)
            {
                Mana -= 10;
                Console.WriteLine(Name + "  Mana qaldı: " + Mana);
            }
            else
            {
                Console.WriteLine(Name + " kifayət qədər mana yoxdur");
            }
        }
    }
}
