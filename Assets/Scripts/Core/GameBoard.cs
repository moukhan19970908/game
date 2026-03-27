using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using PaoPao.Data;

namespace PaoPao.Core
{
    /// <summary>
    /// Builds and manages the tile grid for the current level.
    /// </summary>
    public class GameBoard : MonoBehaviour
    {
        [Header("References")]
        public GameObject   tilePrefab;
        public Sprite[]     tileIcons;       // Assign in Inspector (forest icons)
        public LineRenderer connectionLine;

        [Header("Layout")]
        public float tileSize   = 1.1f;     // World-space spacing between tiles
        public float tileScale  = 1.0f;

        // ── State ──────────────────────────────────────────────────────────
        public Tile[,] Grid { get; private set; }
        public int Width  { get; private set; }
        public int Height { get; private set; }

        private List<Tile> _allTileObjects = new List<Tile>();

        // ── Events ─────────────────────────────────────────────────────────
        public event System.Action<int> OnMatchMade;   // pair count
        public event System.Action      OnBoardCleared;
        public event System.Action      OnNoMoreMoves;

        // ── Build ──────────────────────────────────────────────────────────
        public void BuildBoard(LevelData data)
        {
            ClearBoard();

            Width  = data.gridWidth;
            Height = data.gridHeight;

            int total = Width * Height;
            if (total % 2 != 0) total--; // ensure even

            int typeCount = Mathf.Min(data.tileTypeCount, tileIcons.Length);

            // Generate tile types: each type appears at least twice (pairs)
            var typeList = GeneratePairedList(total, typeCount);

            // Shuffle
            for (int i = typeList.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (typeList[i], typeList[j]) = (typeList[j], typeList[i]);
            }

            Grid = new Tile[Width, Height];

            Vector3 origin = GetBoardOrigin();

            int idx = 0;
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    Vector3 pos = origin + new Vector3(x * tileSize, y * tileSize, 0f);
                    var go = Instantiate(tilePrefab, pos, Quaternion.identity, transform);
                    go.transform.localScale = Vector3.one * tileScale;

                    var tile = go.GetComponent<Tile>();
                    tile.Init(typeList[idx], x, y, tileIcons[typeList[idx]]);
                    Grid[x, y] = tile;
                    _allTileObjects.Add(tile);
                    idx++;
                }
            }
        }

        private List<int> GeneratePairedList(int total, int typeCount)
        {
            var list = new List<int>();
            int pairs = total / 2;

            // Distribute pairs across types (round-robin so all appear at least twice)
            for (int i = 0; i < pairs; i++)
            {
                list.Add(i % typeCount);
                list.Add(i % typeCount);
            }
            return list;
        }

        private Vector3 GetBoardOrigin()
        {
            // Centre the board on screen
            float totalW = (Width  - 1) * tileSize;
            float totalH = (Height - 1) * tileSize;
            return new Vector3(-totalW / 2f, -totalH / 2f, 0f);
        }

        // ── Match Logic ────────────────────────────────────────────────────
        public void TryMatch(Tile a, Tile b)
        {
            if (a == b) return;
            if (a.TileType != b.TileType) return;

            var path = ConnectionChecker.GetPath(Grid, a.GridX, a.GridY, b.GridX, b.GridY);
            if (path == null)
            {
                // Invalid – shake both
                StartCoroutine(a.ShakeAnim());
                StartCoroutine(b.ShakeAnim());
                return;
            }

            // Draw line then match
            StartCoroutine(ShowConnectionAndMatch(a, b, path));
        }

        private IEnumerator ShowConnectionAndMatch(Tile a, Tile b, List<Vector2Int> path)
        {
            // Draw line
            if (connectionLine != null)
            {
                connectionLine.positionCount = path.Count;
                Vector3 origin = GetBoardOrigin();
                for (int i = 0; i < path.Count; i++)
                {
                    float wx = origin.x + path[i].x * tileSize;
                    float wy = origin.y + path[i].y * tileSize;
                    connectionLine.SetPosition(i, new Vector3(wx, wy, -1f));
                }
                connectionLine.enabled = true;
            }

            yield return new WaitForSeconds(0.25f);

            if (connectionLine != null) connectionLine.enabled = false;

            a.State = TileState.Matched;
            b.State = TileState.Matched;

            // Wait for match anim
            yield return new WaitForSeconds(0.35f);

            OnMatchMade?.Invoke(1);

            // Check win / no-moves
            if (!HasAnyTilesLeft())
            {
                OnBoardCleared?.Invoke();
            }
            else if (!ConnectionChecker.HasAnyMove(Grid))
            {
                OnNoMoreMoves?.Invoke();
            }
        }

        private bool HasAnyTilesLeft()
        {
            foreach (var t in _allTileObjects)
                if (!t.IsEmpty) return true;
            return false;
        }

        // ── Shuffle ────────────────────────────────────────────────────────
        public void ShuffleBoard()
        {
            StartCoroutine(ShuffleCo());
        }

        private IEnumerator ShuffleCo()
        {
            // Collect active tiles
            var active = new List<Tile>();
            for (int x = 0; x < Width; x++)
                for (int y = 0; y < Height; y++)
                    if (!Grid[x, y].IsEmpty)
                        active.Add(Grid[x, y]);

            // Shuffle positions
            var positions = new List<(int, int)>();
            foreach (var t in active) positions.Add((t.GridX, t.GridY));

            for (int i = positions.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (positions[i], positions[j]) = (positions[j], positions[i]);
            }

            // Reassign grid
            Vector3 origin = GetBoardOrigin();
            for (int i = 0; i < active.Count; i++)
            {
                var tile   = active[i];
                var (nx, ny) = positions[i];

                Grid[nx, ny] = tile;
                // Temporarily set coords (Tile doesn't expose setters, re-init)
                tile.Init(tile.TileType, nx, ny, tile.GetComponent<UnityEngine.SpriteRenderer>().sprite);

                Vector3 newPos = origin + new Vector3(nx * tileSize, ny * tileSize, 0f);
                StartCoroutine(tile.MoveTo(newPos));
            }

            yield return new WaitForSeconds(0.4f);
        }

        // ── Hint ───────────────────────────────────────────────────────────
        public void ShowHint()
        {
            int w = Grid.GetLength(0);
            int h = Grid.GetLength(1);
            var active = new List<Tile>();
            for (int x = 0; x < w; x++)
                for (int y = 0; y < h; y++)
                    if (!Grid[x, y].IsEmpty)
                        active.Add(Grid[x, y]);

            for (int i = 0; i < active.Count; i++)
                for (int j = i + 1; j < active.Count; j++)
                {
                    var a = active[i]; var b = active[j];
                    if (a.TileType != b.TileType) continue;
                    if (ConnectionChecker.GetPath(Grid, a.GridX, a.GridY, b.GridX, b.GridY) != null)
                    {
                        a.State = TileState.Hint;
                        b.State = TileState.Hint;
                        StartCoroutine(ResetHint(a, b));
                        return;
                    }
                }
        }

        private IEnumerator ResetHint(Tile a, Tile b)
        {
            yield return new WaitForSeconds(1.5f);
            if (a.State == TileState.Hint) a.State = TileState.Normal;
            if (b.State == TileState.Hint) b.State = TileState.Normal;
        }

        // ── Cleanup ────────────────────────────────────────────────────────
        private void ClearBoard()
        {
            foreach (var t in _allTileObjects)
                if (t != null) Destroy(t.gameObject);
            _allTileObjects.Clear();
            Grid = null;
        }
    }
}
