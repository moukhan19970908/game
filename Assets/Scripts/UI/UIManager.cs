using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

namespace PaoPao.UI
{
    /// <summary>
    /// Manages all in-game UI: HUD, win/lose screens, pause menu.
    /// Uses TextMeshPro for crisp mobile text.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        // ── HUD ────────────────────────────────────────────────────────────
        [Header("HUD")]
        public TMP_Text  scoreText;
        public Slider    timerSlider;
        public TMP_Text  timerText;
        public TMP_Text  shuffleMessage;

        // ── Screens ────────────────────────────────────────────────────────
        [Header("Win Screen")]
        public GameObject winScreen;
        public TMP_Text   winScoreText;
        public Image[]    starImages;         // 3 star images
        public Sprite     starFilledSprite;
        public Sprite     starEmptySprite;
        public Button     nextLevelButton;
        public Button     winRetryButton;
        public Button     winMenuButton;

        [Header("Lose Screen")]
        public GameObject loseScreen;
        public TMP_Text   loseScoreText;
        public Button     loseRetryButton;
        public Button     loseMenuButton;

        [Header("Pause Menu")]
        public GameObject pauseMenu;
        public Button     resumeButton;
        public Button     pauseRetryButton;
        public Button     pauseMenuButton;

        [Header("HUD Buttons")]
        public Button pauseButton;
        public Button hintButton;
        public Button shuffleButton;

        [Header("All Levels Complete Screen")]
        public GameObject allLevelsScreen;

        // ── Unity ──────────────────────────────────────────────────────────
        void Start()
        {
            winScreen?.SetActive(false);
            loseScreen?.SetActive(false);
            pauseMenu?.SetActive(false);
            allLevelsScreen?.SetActive(false);
            if (shuffleMessage) shuffleMessage.gameObject.SetActive(false);

            // Wire buttons
            nextLevelButton?.onClick.AddListener(() => Core.GameManager.Instance.NextLevel());
            winRetryButton?.onClick.AddListener(() => Core.GameManager.Instance.RestartLevel());
            winMenuButton?.onClick.AddListener(() => Core.GameManager.Instance.GoToMainMenu());

            loseRetryButton?.onClick.AddListener(() => Core.GameManager.Instance.RestartLevel());
            loseMenuButton?.onClick.AddListener(() => Core.GameManager.Instance.GoToMainMenu());

            resumeButton?.onClick.AddListener(() => Core.GameManager.Instance.ResumeGame());
            pauseRetryButton?.onClick.AddListener(() => Core.GameManager.Instance.RestartLevel());
            pauseMenuButton?.onClick.AddListener(() => Core.GameManager.Instance.GoToMainMenu());

            pauseButton?.onClick.AddListener(() => Core.GameManager.Instance.PauseGame());
            hintButton?.onClick.AddListener(() => Core.GameManager.Instance.UseHint());
            shuffleButton?.onClick.AddListener(() => Core.GameManager.Instance.UseShuffle());
        }

        // ── HUD Updates ────────────────────────────────────────────────────
        public void UpdateScore(int score)
        {
            if (scoreText) scoreText.text = score.ToString("N0");
        }

        public void UpdateTimer(float remaining, float total)
        {
            if (timerSlider) timerSlider.value = remaining / total;
            if (timerText)   timerText.text = Mathf.CeilToInt(remaining).ToString();

            // Flash red when low
            if (timerText)
                timerText.color = remaining < 10f
                    ? Color.Lerp(Color.red, Color.white, Mathf.PingPong(Time.time * 4f, 1f))
                    : Color.white;
        }

        public void ShowShuffleMessage()
        {
            if (shuffleMessage == null) return;
            StopAllCoroutines();
            StartCoroutine(FlashMessage(shuffleMessage, "Перемешивание!"));
        }

        private IEnumerator FlashMessage(TMP_Text label, string msg)
        {
            label.text = msg;
            label.gameObject.SetActive(true);
            yield return new WaitForSeconds(1.5f);
            label.gameObject.SetActive(false);
        }

        // ── Win / Lose ─────────────────────────────────────────────────────
        public void ShowWinScreen(int score, int stars)
        {
            winScreen?.SetActive(true);
            if (winScoreText) winScoreText.text = $"Счёт: {score:N0}";

            for (int i = 0; i < starImages.Length; i++)
                if (starImages[i])
                    starImages[i].sprite = i < stars ? starFilledSprite : starEmptySprite;

            StartCoroutine(AnimateStars(stars));
        }

        private IEnumerator AnimateStars(int stars)
        {
            for (int i = 0; i < stars && i < starImages.Length; i++)
            {
                yield return new WaitForSeconds(0.3f);
                if (starImages[i])
                    StartCoroutine(PopScale(starImages[i].transform));
            }
        }

        private IEnumerator PopScale(Transform t)
        {
            Vector3 orig = t.localScale;
            float   dur  = 0.3f;
            float   tt   = 0f;
            while (tt < 1f)
            {
                tt += Time.deltaTime / dur;
                float s = 1f + 0.4f * Mathf.Sin(tt * Mathf.PI);
                t.localScale = orig * s;
                yield return null;
            }
            t.localScale = orig;
        }

        public void ShowLoseScreen(int score)
        {
            loseScreen?.SetActive(true);
            if (loseScoreText) loseScoreText.text = $"Счёт: {score:N0}";
        }

        // ── Pause ──────────────────────────────────────────────────────────
        public void ShowPauseMenu() => pauseMenu?.SetActive(true);
        public void HidePauseMenu() => pauseMenu?.SetActive(false);

        // ── All Levels Done ────────────────────────────────────────────────
        public void ShowAllLevelsComplete() => allLevelsScreen?.SetActive(true);
    }
}
