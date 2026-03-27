using UnityEngine;
using System.Collections.Generic;

namespace PaoPao.Core
{
    /// <summary>
    /// Connection validation using BFS with at most 2 direction changes.
    /// Based on the classic Mahjong Connect / Shisen-Sho rule set.
    /// </summary>
    public static class ConnectionChecker
    {
        private struct Node
        {
            public int X, Y;
            public int DirX, DirY;   // current direction of travel (-1/0/1)
            public int Turns;        // number of direction changes so far
            public List<Vector2Int> Path;

            public Node(int x, int y, int dx, int dy, int turns, List<Vector2Int> path)
            {
                X = x; Y = y; DirX = dx; DirY = dy; Turns = turns;
                Path = new List<Vector2Int>(path) { new Vector2Int(x, y) };
            }
        }

        private static readonly int[] DX = { 1, -1, 0,  0 };
        private static readonly int[] DY = { 0,  0, 1, -1 };

        /// <summary>
        /// Returns the connection path (inclusive of start and end) if valid, or null.
        /// </summary>
        public static List<Vector2Int> GetPath(Tile[,] grid, int x1, int y1, int x2, int y2)
        {
            if (grid[x1, y1].TileType != grid[x2, y2].TileType) return null;

            int w = grid.GetLength(0);
            int h = grid.GetLength(1);

            // BFS state: (x, y, dirX, dirY, turns)
            var visited = new Dictionary<(int, int, int, int, int), bool>();
            var queue   = new Queue<Node>();

            // Start with all 4 directions from the first tile
            for (int d = 0; d < 4; d++)
            {
                var start = new Node(x1, y1, DX[d], DY[d], 0, new List<Vector2Int>());
                queue.Enqueue(start);
            }

            while (queue.Count > 0)
            {
                var cur = queue.Dequeue();

                int nx = cur.X + cur.DirX;
                int ny = cur.Y + cur.DirY;

                // Out of bounds
                if (nx < 0 || nx >= w || ny < 0 || ny >= h) continue;

                var key = (nx, ny, cur.DirX, cur.DirY, cur.Turns);
                if (visited.ContainsKey(key)) continue;
                visited[key] = true;

                var next = new Node(nx, ny, cur.DirX, cur.DirY, cur.Turns, cur.Path);

                // Reached destination?
                if (nx == x2 && ny == y2)
                {
                    next.Path.Add(new Vector2Int(nx, ny));
                    return next.Path;
                }

                // Must be empty to pass through (but destination is occupied, handled above)
                if (!grid[nx, ny].IsEmpty) continue;

                // Continue in same direction
                queue.Enqueue(next);

                // Try turning (costs 1 turn, max 2)
                if (cur.Turns < 2)
                {
                    for (int d = 0; d < 4; d++)
                    {
                        if (DX[d] == cur.DirX && DY[d] == cur.DirY) continue; // same
                        if (DX[d] == -cur.DirX && DY[d] == -cur.DirY) continue; // reverse

                        var turned = new Node(nx, ny, DX[d], DY[d], cur.Turns + 1, next.Path);
                        var tKey   = (nx, ny, DX[d], DY[d], cur.Turns + 1);
                        if (!visited.ContainsKey(tKey))
                            queue.Enqueue(turned);
                    }
                }
            }

            return null; // no valid path found
        }

        /// <summary>
        /// Checks if the board has at least one valid pair that can be connected.
        /// </summary>
        public static bool HasAnyMove(Tile[,] grid)
        {
            int w = grid.GetLength(0);
            int h = grid.GetLength(1);

            var activeTiles = new List<Tile>();
            for (int x = 0; x < w; x++)
                for (int y = 0; y < h; y++)
                    if (!grid[x, y].IsEmpty)
                        activeTiles.Add(grid[x, y]);

            for (int i = 0; i < activeTiles.Count; i++)
            {
                for (int j = i + 1; j < activeTiles.Count; j++)
                {
                    var a = activeTiles[i];
                    var b = activeTiles[j];
                    if (a.TileType != b.TileType) continue;
                    if (GetPath(grid, a.GridX, a.GridY, b.GridX, b.GridY) != null)
                        return true;
                }
            }
            return false;
        }
    }
}
