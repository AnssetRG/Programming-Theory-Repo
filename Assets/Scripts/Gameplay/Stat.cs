using System;
using UnityEngine;

namespace Assets.Scripts.Gameplay
{
    // INHERITANCE
    [Serializable]
    public abstract class Stat
    {
        public string Name; 
        public float current;
        public float growth;

        public bool isFavored;
        public float multiplier;

        // ENCAPSULATION
        public int Value
        {
            get
            {
                if (isFavored)
                {
                    return (int)MathF.Round(current * multiplier, MidpointRounding.AwayFromZero);
                }
                else
                {
                    return (int)MathF.Round(current, MidpointRounding.ToEven);
                }
            }

            set { }
        }


        public virtual void UpdateStat(int level)
        {
            current = growth * level;
        }
    }

    [Serializable]
    public class Health : Stat
    {
        public float currentHealth;
        public Health()
        {
            Name = "Health";
        }

        public int HP => (int)MathF.Round(currentHealth, MidpointRounding.ToEven);
        public int MaxHP => (int)MathF.Round(current, MidpointRounding.ToEven);

        public override void UpdateStat(int level)
        {
            current = growth * level;
            currentHealth += growth;
        }

        public void UpdateHealth(int mod)
        {
            currentHealth = Mathf.Clamp(currentHealth + mod, 0, MaxHP);
        }
    }

    [Serializable]
    public class Strength : Stat
    {
        public Strength()
        {
            Name = "Strength";
        }
    }

    [Serializable]
    public class Magic : Stat
    {
        public Magic()
        {
            Name = "Magic";
        }
    }

    [Serializable]
    public class Speed : Stat
    {
        public Speed()
        {
            Name = "Speed";
        }
    }

    [Serializable]
    public class Skill : Stat
    {
        public Skill()
        {
            Name = "Skill";
        }
    }

    [Serializable]
    public class Defense : Stat
    {
        public Defense()
        {
            Name = "Defense";
        }
    }

    [Serializable]
    public class Resilience : Stat
    {
        public Resilience()
        {
            Name = "Resilience";
        }
    }
}