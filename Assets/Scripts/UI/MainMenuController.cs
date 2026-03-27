using UnityEngine;
using UnityEngine.UI;
using TMPro;
using PaoPao.Data;

namespace PaoPao.UI
{
    /// <summary>
    /// Main Menu — displays level selection grid with lock/unlock state.
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        [Header("Level Selection")]
        public Transform    levelButtonContainer;
        public GameObject   levelButtonPrefab;
        public Core.GameManager gameManager;

        [Header("Header")]
        public TMP_Text titleText;

        void Start()
        {
            if (titleText) titleText.text = "PaoPao 🌿";
            BuildLevelGrid();
        }

        private void BuildLevelGrid()
        {
            if (gameManager == null) return;

            int unlocked = SaveSystem.GetLevelsUnlocked();

            for (int i = 0; i < gameManager.levels.Length; i++)
            {
                var level = gameManager.levels[i];
                var go    = Instantiate(levelButtonPrefab, levelButtonContainer);

                bool isUnlocked = i < unlocked;

                // Set label
                var label = go.GetComponentInChildren<TMP_Text>();
                if (label) label.text = isUnlocked ? level.levelName : "🔒";

                // Stars
                var stars     = SaveSystem.GetStars(i);
                var starsText = go.transform.Find("StarsText")?.GetComponent<TMP_Text>();
                if (starsText) starsText.text = isUnlocked ? new string('★', stars) + new string('☆', 3 - stars) : "";

                // Lock / Unlock
                var btn = go.GetComponent<Button>();
                if (btn != null)
                {
                    btn.interactable = isUnlocked;
                    if (isUnlocked)
                    {
                        int idx = i; // capture
                        btn.onClick.AddListener(() =>
                        {
                            UnityEngine.SceneManagement.SceneManager.LoadScene("Game");
                            // Start level after scene loads (use a static helper or event)
                            LevelStarter.PendingLevel = idx;
                        });
                    }
                }

                // Dim locked buttons
                var img = go.GetComponent<Image>();
                if (img) img.color = isUnlocked ? Color.white : new Color(0.5f, 0.5f, 0.5f);
            }
        }
    }

    /// <summary>
    /// Static bridge to communicate selected level across scene
    /// </summary>
    public static class LevelStarter
    {
        public static int PendingLevel = 0;
    }
}
