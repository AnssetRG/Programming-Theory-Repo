using System;
using UnityEngine;

namespace Assets.Scripts.Gameplay
{
    [Serializable]
    public class LevelManager
    {
        [SerializeField] private int currentLevel;
        [SerializeField] private float currentExp;

        // ENCAPSULATION
        public int Level => currentLevel;

        public void GainExperience(float gainedExp)
        {
            currentExp += currentExp;

            if (currentExp > 100.0f)
            {
                currentLevel++;

                currentExp -= 100.0f;
            }
        }
    }
}