using UnityEngine;

namespace PaoPao.Data
{
    [CreateAssetMenu(fileName = "LevelData", menuName = "PaoPao/Level Data")]
    public class LevelData : ScriptableObject
    {
        [Header("Grid Settings")]
        public int gridWidth = 8;
        public int gridHeight = 8;

        [Header("Game Settings")]
        public int tileTypeCount = 8;    // Number of unique tile icon types
        public float timeLimit = 120f;   // Seconds

        [Header("Info")]
        public string levelName = "Level 1";
        public int levelIndex = 0;

        /// <summary>
        /// Total tiles must be even for pairing.
        /// </summary>
        public int TotalTiles => gridWidth * gridHeight;
    }
}
