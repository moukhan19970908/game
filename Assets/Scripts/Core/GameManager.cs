using UnityEngine;
using System.Collections;
using PaoPao.Core;
using PaoPao.Data;
using PaoPao.UI;
using PaoPao.Audio;

namespace PaoPao.Core
{
    public enum GameState { MainMenu, Playing, Paused, Win, Lose }

    /// <summary>
    /// Central game controller. Manages state, timer, score, and level flow.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("References")]
        public GameBoard  board;
        public UIManager  ui;
        public AudioManager audio;

        [Header("Levels")]
        public LevelData[] levels;  // Assign ScriptableObjects in Inspector

        // ── State ──────────────────────────────────────────────────────────
        public GameState State { get; private set; } = GameState.MainMenu;

        private int   _currentLevelIndex = 0;
        private float _timeRemaining;
        private int   _score;
        private int   _matchCount;
        private bool  _timerRunning;

        private Tile _selectedTile;

        // ── Scoring ────────────────────────────────────────────────────────
        private const int BASE_MATCH_SCORE = 100;
        private const int TIME_BONUS_MULT  = 5;

        // ── Unity ──────────────────────────────────────────────────────────
        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        void Update()
        {
            if (State != GameState.Playing || !_timerRunning) return;

            _timeRemaining -= Time.deltaTime;
            ui?.UpdateTimer(_timeRemaining, levels[_currentLevelIndex].timeLimit);

            if (_timeRemaining <= 0f)
            {
                _timeRemaining = 0f;
                EndGame(false);
            }
        }

        // ── Level Flow ─────────────────────────────────────────────────────
        public void StartLevel(int levelIndex)
        {
            _currentLevelIndex = Mathf.Clamp(levelIndex, 0, levels.Length - 1);
            var data = levels[_currentLevelIndex];

            _score        = 0;
            _matchCount   = 0;
            _timeRemaining = data.timeLimit;
            _selectedTile  = null;

            board.OnMatchMade    -= OnMatchMade;
            board.OnBoardCleared -= OnBoardCleared;
            board.OnNoMoreMoves  -= OnNoMoreMoves;

            board.OnMatchMade    += OnMatchMade;
            board.OnBoardCleared += OnBoardCleared;
            board.OnNoMoreMoves  += OnNoMoreMoves;

            board.BuildBoard(data);
            SetState(GameState.Playing);
            _timerRunning = true;

            ui?.UpdateScore(_score);
            ui?.UpdateTimer(_timeRemaining, data.timeLimit);
            audio?.PlayMusic();
        }

        // ── Input from InputHandler ────────────────────────────────────────
        public void OnTileClicked(Tile tile)
        {
            if (State != GameState.Playing) return;

            if (_selectedTile == null)
            {
                // First selection
                _selectedTile = tile;
                tile.State = TileState.Selected;
                audio?.PlaySFX(AudioManager.SFX.Select);
            }
            else if (_selectedTile == tile)
            {
                // Deselect
                _selectedTile.State = TileState.Normal;
                _selectedTile = null;
            }
            else
            {
                // Attempt match
                var prev = _selectedTile;
                _selectedTile = null;
                prev.State = TileState.Normal;
                board.TryMatch(prev, tile);
            }
        }

        // ── Board Events ───────────────────────────────────────────────────
        private void OnMatchMade(int count)
        {
            _matchCount += count;
            int bonus = Mathf.RoundToInt(_timeRemaining * TIME_BONUS_MULT / 10f);
            _score += BASE_MATCH_SCORE + bonus;
            ui?.UpdateScore(_score);
            audio?.PlaySFX(AudioManager.SFX.Match);
        }

        private void OnBoardCleared() => EndGame(true);

        private void OnNoMoreMoves()
        {
            audio?.PlaySFX(AudioManager.SFX.Shuffle);
            board.ShuffleBoard();
            ui?.ShowShuffleMessage();
        }

        // ── Game End ───────────────────────────────────────────────────────
        private void EndGame(bool won)
        {
            _timerRunning = false;
            SetState(won ? GameState.Win : GameState.Lose);

            if (won)
            {
                int stars = CalculateStars(_timeRemaining, levels[_currentLevelIndex].timeLimit);
                SaveSystem.SaveHighScore(_currentLevelIndex, _score);
                SaveSystem.SaveStars(_currentLevelIndex, stars);
                SaveSystem.UnlockNextLevel(_currentLevelIndex);
                audio?.PlaySFX(AudioManager.SFX.Win);
                ui?.ShowWinScreen(_score, stars);
            }
            else
            {
                audio?.PlaySFX(AudioManager.SFX.Lose);
                ui?.ShowLoseScreen(_score);
            }
        }

        private int CalculateStars(float timeLeft, float totalTime)
        {
            float ratio = timeLeft / totalTime;
            if (ratio > 0.6f) return 3;
            if (ratio > 0.25f) return 2;
            return 1;
        }

        // ── Public Controls ────────────────────────────────────────────────
        public void PauseGame()
        {
            if (State != GameState.Playing) return;
            _timerRunning = false;
            SetState(GameState.Paused);
            ui?.ShowPauseMenu();
        }

        public void ResumeGame()
        {
            if (State != GameState.Paused) return;
            _timerRunning = true;
            SetState(GameState.Playing);
            ui?.HidePauseMenu();
        }

        public void RestartLevel() => StartLevel(_currentLevelIndex);

        public void NextLevel()
        {
            int next = _currentLevelIndex + 1;
            if (next < levels.Length) StartLevel(next);
            else ui?.ShowAllLevelsComplete();
        }

        public void GoToMainMenu()
        {
            _timerRunning = false;
            SetState(GameState.MainMenu);
            UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
        }

        public void UseHint()
        {
            if (State != GameState.Playing) return;
            // Deduct time as cost
            _timeRemaining -= 10f;
            board.ShowHint();
            audio?.PlaySFX(AudioManager.SFX.Hint);
        }

        public void UseShuffle()
        {
            if (State != GameState.Playing) return;
            _timeRemaining -= 15f;
            board.ShuffleBoard();
            audio?.PlaySFX(AudioManager.SFX.Shuffle);
        }

        // ── Helpers ────────────────────────────────────────────────────────
        private void SetState(GameState s) => State = s;
    }
}
