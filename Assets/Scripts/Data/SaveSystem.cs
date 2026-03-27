using UnityEngine;

namespace PaoPao.Data
{
    /// <summary>
    /// Handles persistent save data using PlayerPrefs.
    /// </summary>
    public static class SaveSystem
    {
        private const string KEY_LEVELS_UNLOCKED = "LevelsUnlocked";
        private const string KEY_SCORE_PREFIX     = "HighScore_Level_";
        private const string KEY_STARS_PREFIX     = "Stars_Level_";

        public static int GetLevelsUnlocked()
        {
            return PlayerPrefs.GetInt(KEY_LEVELS_UNLOCKED, 1);
        }

        public static void UnlockNextLevel(int currentLevelIndex)
        {
            int unlocked = GetLevelsUnlocked();
            if (currentLevelIndex + 1 >= unlocked)
            {
                PlayerPrefs.SetInt(KEY_LEVELS_UNLOCKED, currentLevelIndex + 2);
                PlayerPrefs.Save();
            }
        }

        public static int GetHighScore(int levelIndex)
        {
            return PlayerPrefs.GetInt(KEY_SCORE_PREFIX + levelIndex, 0);
        }

        public static void SaveHighScore(int levelIndex, int score)
        {
            if (score > GetHighScore(levelIndex))
            {
                PlayerPrefs.SetInt(KEY_SCORE_PREFIX + levelIndex, score);
                PlayerPrefs.Save();
            }
        }

        public static int GetStars(int levelIndex)
        {
            return PlayerPrefs.GetInt(KEY_STARS_PREFIX + levelIndex, 0);
        }

        public static void SaveStars(int levelIndex, int stars)
        {
            if (stars > GetStars(levelIndex))
            {
                PlayerPrefs.SetInt(KEY_STARS_PREFIX + levelIndex, stars);
                PlayerPrefs.Save();
            }
        }

        public static void ResetAll()
        {
            PlayerPrefs.DeleteAll();
        }
    }
}
