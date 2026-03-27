using UnityEngine;
using System.Collections;

namespace PaoPao.Core
{
    public enum TileState
    {
        Normal,
        Selected,
        Matched,
        Hint
    }

    /// <summary>
    /// Represents a single tile on the PaoPao game board.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class Tile : MonoBehaviour
    {
        // ── Data ───────────────────────────────────────────────────────────
        public int TileType  { get; private set; }
        public int GridX     { get; private set; }
        public int GridY     { get; private set; }
        public bool IsEmpty  { get; private set; }

        private TileState _state = TileState.Normal;
        public TileState State
        {
            get => _state;
            set
            {
                _state = value;
                RefreshVisual();
            }
        }

        // ── Visual ─────────────────────────────────────────────────────────
        private SpriteRenderer _sr;
        private Vector3 _defaultScale;

        // Colors
        private static readonly Color ColorNormal   = Color.white;
        private static readonly Color ColorSelected = new Color(1f, 0.9f, 0.3f);   // warm yellow
        private static readonly Color ColorMatched  = new Color(0.6f, 1f, 0.6f);   // soft green
        private static readonly Color ColorHint     = new Color(0.5f, 0.9f, 1f);   // sky blue

        // ── Init ───────────────────────────────────────────────────────────
        void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
            _defaultScale = transform.localScale;
        }

        public void Init(int type, int x, int y, Sprite icon)
        {
            TileType = type;
            GridX    = x;
            GridY    = y;
            IsEmpty  = false;
            _state   = TileState.Normal;

            if (_sr == null) _sr = GetComponent<SpriteRenderer>();
            _sr.sprite = icon;
            _sr.color  = ColorNormal;
            transform.localScale = _defaultScale;
            gameObject.SetActive(true);
        }

        // ── Visual Refresh ─────────────────────────────────────────────────
        private void RefreshVisual()
        {
            switch (_state)
            {
                case TileState.Normal:
                    _sr.color = ColorNormal;
                    StopAllCoroutines();
                    transform.localScale = _defaultScale;
                    break;
                case TileState.Selected:
                    _sr.color = ColorSelected;
                    StopAllCoroutines();
                    StartCoroutine(BounceAnim(1.15f));
                    break;
                case TileState.Matched:
                    _sr.color = ColorMatched;
                    StopAllCoroutines();
                    StartCoroutine(MatchAnim());
                    break;
                case TileState.Hint:
                    _sr.color = ColorHint;
                    StopAllCoroutines();
                    StartCoroutine(PulseAnim());
                    break;
            }
        }

        // ── Animations (no DOTween) ────────────────────────────────────────
        private IEnumerator BounceAnim(float targetScale)
        {
            float t = 0f;
            Vector3 from = _defaultScale;
            Vector3 to   = _defaultScale * targetScale;

            while (t < 1f)
            {
                t += Time.deltaTime * 8f;
                transform.localScale = Vector3.Lerp(from, to, Mathf.SmoothStep(0, 1, t));
                yield return null;
            }
            // Bounce back slightly
            t = 0f;
            Vector3 mid = _defaultScale * (targetScale * 0.95f);
            while (t < 1f)
            {
                t += Time.deltaTime * 12f;
                transform.localScale = Vector3.Lerp(to, mid, Mathf.SmoothStep(0, 1, t));
                yield return null;
            }
        }

        private IEnumerator MatchAnim()
        {
            float t = 0f;
            Vector3 from = _defaultScale;
            Vector3 to   = Vector3.zero;

            while (t < 1f)
            {
                t += Time.deltaTime * 6f;
                transform.localScale = Vector3.Lerp(from, to, Mathf.SmoothStep(0, 1, t));
                _sr.color = Color.Lerp(ColorMatched, new Color(1, 1, 1, 0), t);
                yield return null;
            }

            IsEmpty = true;
            gameObject.SetActive(false);
        }

        private IEnumerator PulseAnim()
        {
            while (true)
            {
                float t = 0f;
                while (t < 1f)
                {
                    t += Time.deltaTime * 4f;
                    float s = 1f + 0.08f * Mathf.Sin(t * Mathf.PI);
                    transform.localScale = _defaultScale * s;
                    yield return null;
                }
            }
        }

        /// <summary>
        /// Shake animation for invalid connection attempt.
        /// </summary>
        public IEnumerator ShakeAnim()
        {
            Vector3 origin = transform.localPosition;
            float   dur    = 0.35f;
            float   mag    = 0.08f;
            float   elapsed = 0f;

            while (elapsed < dur)
            {
                float x = origin.x + Random.Range(-mag, mag);
                transform.localPosition = new Vector3(x, origin.y, origin.z);
                elapsed += Time.deltaTime;
                yield return null;
            }
            transform.localPosition = origin;
        }

        // ── Shuffle visual ─────────────────────────────────────────────────
        public IEnumerator MoveTo(Vector3 target, float duration = 0.3f)
        {
            Vector3 from = transform.localPosition;
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime / duration;
                transform.localPosition = Vector3.Lerp(from, target, Mathf.SmoothStep(0, 1, t));
                yield return null;
            }
            transform.localPosition = target;
        }
    }
}
