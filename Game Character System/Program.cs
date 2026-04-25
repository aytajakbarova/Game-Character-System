
using Game_Character_System;

class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Warrior adı daxil et: ");
            string wName = Console.ReadLine();

            Console.Write("Mage adı daxil et: ");
            string mName = Console.ReadLine();

            Console.Write("Archer adı daxil et: ");
            string aName = Console.ReadLine();

            Warrior warrior = new Warrior(wName, 100, 20, 1);
            Mage mage = new Mage(mName, 80, 50, 1);
            Archer archer = new Archer(aName, 90, 15, 1);

            Skill fireball = new Fireball();
            Skill heal = new Heal();
            Skill powerStrike = new PowerStrike();

            Console.WriteLine("\n");
            warrior.Attack();
            mage.Attack();
            archer.Attack();

            Console.WriteLine("\n");
            fireball.UseSkill(warrior);
            heal.UseSkill(warrior);
            powerStrike.UseSkill(mage);

            Console.WriteLine("\n");
            warrior.Attack();
            mage.Attack();
            archer.Attack();
        }
    }
