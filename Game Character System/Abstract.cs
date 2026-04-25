using System;
using System.Collections.Generic;
using System.Text;

namespace Game_Character_System
{
    abstract class Skill
    {
        public string SkillName { get; set; }

        public Skill(string skillName)
        {
            SkillName = skillName;
        }

        public abstract void UseSkill(Character target);
    }

    class Fireball : Skill
    {
        public Fireball() : base("Fireball") { }

        public override void UseSkill(Character target)
        {
            target.Health -= 30;
            Console.WriteLine(target.Name + " Fireball zərbəsi aldı: " + target.Health);
        }
    }

    class Heal : Skill
    {
        public Heal() : base("Heal") { }

        public override void UseSkill(Character target)
        {
            target.Health += 25;
            Console.WriteLine(target.Name + " heal aldı: " + target.Health);
        }
    }

    class PowerStrike : Skill
    {
        public PowerStrike() : base("PowerStrike") { }

        public override void UseSkill(Character target)
        {
            target.Health -= 40;
            Console.WriteLine(target.Name + " PowerStrike zərbəsi aldı: " + target.Health);
        }
    }

}
