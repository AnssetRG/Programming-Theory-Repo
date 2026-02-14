using System;
using System.Collections;
using UnityEngine;

namespace Assets.Scripts.Gameplay
{
    // INHERITANCE
    public abstract class Unit : MonoBehaviour
    {
        [Header("Unit Properties")]
        [SerializeField] protected string UnitName;
        [SerializeField] protected LevelManager levelManager;
        [SerializeField] protected StatManager statManager;

        public void UpdateExperience(float experience)
        {
            levelManager.GainExperience(experience);

            statManager.LevelUp(levelManager.Level);
        }

        protected void UpdateHealth(int modificationHP)
        {
            statManager.UpdateHealth(modificationHP);
        }

        // POLYMORPHISM
        protected virtual int GetBonusStrength() { return 0; }
        protected virtual int GetBonusMagic() { return 0; }
        protected virtual int GetBonusSkill() { return 0; }
        protected virtual int GetBonusDefense() { return 0; }
        protected virtual int GetBonusResilience() { return 0; }

        protected virtual int CalculatePhysicalDefense()
        {
            return statManager.Defense;
        }

        protected virtual int CalculateMagicalDefense()
        {
            return statManager.Resilience;
        }

        // ABSTRACTION
        protected abstract int CalculateAttack();

        protected abstract int CalculateDefense();

        public abstract void DamageCalculation(Strength otherStrenght);

        public abstract void DamageCalculation(Magic otherMagic);
    }

    public class Knight : Unit
    {
        // POLYMORPHISM
        protected override int GetBonusDefense()
        {
            int currentDefense = statManager.Defense;
            int level = levelManager.Level;

            if (level < 5 || currentDefense < 10)
            {
                return 2;
            }

            if (level < 15 || currentDefense < 20)
            {
                return 4;
            }

            if (level < 25 || currentDefense < 40)
            {
                return 8;
            }

            return 0;
        }

        protected override int GetBonusStrength()
        {
            int strength = statManager.Strength;
            int level = levelManager.Level;

            int extraStrength = 0;

            if (level < 5)
            {
                if (strength > 5)
                {
                    extraStrength += 1;
                }
            }

            if (level < 10)
            {
                if (strength > 15)
                {
                    extraStrength += 2;
                }
            }

            if (level < 15)
            {
                if (strength > 25)
                {
                    extraStrength += 2;
                }
            }

            if (level < 20)
            {
                if (strength > 35)
                {
                    extraStrength += 2;
                }
            }

            if (level < 25)
            {
                if (strength > 45)
                {
                    extraStrength += 3;
                }
            }

            return extraStrength;
        }

        protected override int CalculatePhysicalDefense()
        {
            int defense = statManager.Defense + GetBonusDefense();

            return defense;
        }

        public override void DamageCalculation(Strength otherStrenght)
        {
            int magicDamage = otherStrenght.Value;
            int magicResistance = CalculatePhysicalDefense();

            int total_damage = Math.Clamp(magicDamage - magicResistance, 0, 9999999);

            UpdateHealth(total_damage);
        }

        public override void DamageCalculation(Magic otherMagic)
        {
            int magicDamage = otherMagic.Value;
            int magicResistance = CalculateMagicalDefense();

            int total_damage = Math.Clamp(magicDamage - magicResistance, 0, 9999999);

            UpdateHealth(total_damage);
        }

        protected override int CalculateAttack()
        {
            int attack = statManager.Strength + GetBonusStrength();

            return attack;
        }

        protected override int CalculateDefense()
        {
            return CalculatePhysicalDefense();
        }
    }
}