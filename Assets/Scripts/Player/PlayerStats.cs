using System;
using InfiniteDominion.Core;

namespace InfiniteDominion.Player
{
    /// <summary>
    /// Serializable player progression data; intentionally independent of MonoBehaviour.
    /// </summary>
    [Serializable]
    public class PlayerStats
    {
        public int level = GameConfig.InitialPlayerLevel;
        public int experience;
        public float health = 100f;
        public float maxHealth = 100f;
        public float energy = 100f;
        public float maxEnergy = 100f;

        public void AddExperience(int amount)
        {
            if (amount <= 0)
                return;

            experience += amount;

            while (experience >= ExperienceRequiredForNextLevel())
            {
                experience -= ExperienceRequiredForNextLevel();
                level++;
            }
        }

        public int ExperienceRequiredForNextLevel()
        {
            int safeLevel = Math.Max(1, level);
            return safeLevel * GameConfig.ExperiencePerLevelBase;
        }

        public void ClampValues()
        {
            level = Math.Max(1, level);
            experience = Math.Max(0, experience);
            maxHealth = Math.Max(1f, maxHealth);
            maxEnergy = Math.Max(0f, maxEnergy);
            health = Math.Max(0f, Math.Min(health, maxHealth));
            energy = Math.Max(0f, Math.Min(energy, maxEnergy));
        }
    }
}
