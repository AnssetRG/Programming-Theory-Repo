using System;
using UnityEngine;

namespace Assets.Scripts.Gameplay
{
    [Serializable]
    public class StatManager
    {
        [SerializeField] protected Health health = new Health();
        [SerializeField] protected Strength strength = new Strength();
        [SerializeField] protected Magic magic = new Magic();
        [SerializeField] protected Speed speed = new Speed();
        [SerializeField] protected Skill skill = new Skill();
        [SerializeField] protected Defense defense = new Defense();
        [SerializeField] protected Resilience resilience = new Resilience();

        // ENCAPSULATION
        public int Health => health.Value;
        public int Strength => strength.Value;
        public int Magic => magic.Value;
        public int Speed => speed.Value;
        public int Skill => skill.Value;
        public int Defense => defense.Value;
        public int Resilience => resilience.Value;

        public void LevelUp(int newLevel)
        {
            health.UpdateStat(newLevel);
            strength.UpdateStat(newLevel);
            magic.UpdateStat(newLevel);
            skill.UpdateStat(newLevel);
            defense.UpdateStat(newLevel);
            resilience.UpdateStat(newLevel);
        }

        public void UpdateHealth(int healthModification)
        {
            health.UpdateHealth(healthModification);
        }
    }
}