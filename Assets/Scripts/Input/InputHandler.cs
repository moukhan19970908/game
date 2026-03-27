using UnityEngine;
using PaoPao.Core;

namespace PaoPao.Input
{
    /// <summary>
    /// Handles touch and mouse input, raycasting to tiles.
    /// Works in both Editor (mouse) and on device (touch).
    /// </summary>
    public class InputHandler : MonoBehaviour
    {
        [Header("Settings")]
        public Camera gameCamera;
        public LayerMask tileLayer;

        private void Update()
        {
            if (GameManager.Instance == null) return;
            if (GameManager.Instance.State != GameState.Playing) return;

#if UNITY_EDITOR || UNITY_STANDALONE
            HandleMouseInput();
#else
            HandleTouchInput();
#endif
        }

        private void HandleMouseInput()
        {
            if (!UnityEngine.Input.GetMouseButtonDown(0)) return;
            TrySelectAtScreenPoint(UnityEngine.Input.mousePosition);
        }

        private void HandleTouchInput()
        {
            if (UnityEngine.Input.touchCount == 0) return;
            var touch = UnityEngine.Input.GetTouch(0);
            if (touch.phase != TouchPhase.Began) return;
            TrySelectAtScreenPoint(touch.position);
        }

        private void TrySelectAtScreenPoint(Vector2 screenPos)
        {
            if (gameCamera == null) gameCamera = Camera.main;

            var ray = gameCamera.ScreenPointToRay(screenPos);
            var hit = Physics2D.GetRayIntersection(ray, Mathf.Infinity, tileLayer);

            if (hit.collider == null) return;
            var tile = hit.collider.GetComponent<Tile>();
            if (tile == null || tile.IsEmpty) return;

            GameManager.Instance.OnTileClicked(tile);
        }
    }
}
