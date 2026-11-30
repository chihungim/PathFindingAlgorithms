using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using PathFindingAlgorithms.CustomControls;

namespace PathFindingAlgorithms
{
    public enum Algorithms
    {
        Bfs = 0,
        Dijkstra = 1,
        AStar = 2
    }

    /// <summary>
    /// Path finding algorithms over the vertices of a <see cref="GraphPanel"/>.
    /// Each method returns the path from start to end (inclusive), or null when end is unreachable.
    /// </summary>
    public static class PathFinder
    {
        public static List<VertexLabel> Find(Algorithms algorithm, GraphPanel graph, VertexLabel start, VertexLabel end)
        {
            // Clear predecessors left over from a previous run; otherwise tracing can follow
            // stale links (wrong path, or an endless loop when they form a cycle).
            foreach (var vertex in graph.Vertices)
                vertex.Predecessor = null;

            return algorithm switch
            {
                Algorithms.Bfs => Bfs(start, end),
                Algorithms.Dijkstra => Dijkstra(graph, start, end),
                Algorithms.AStar => AStar(graph, start, end),
                _ => throw new ArgumentOutOfRangeException(nameof(algorithm))
            };
        }

        #region BFS
        // Fewest edges; ignores weights.
        private static List<VertexLabel> Bfs(VertexLabel start, VertexLabel end)
        {
            var queue = new Queue<VertexLabel>();
            var visited = new HashSet<VertexLabel> { start };
            queue.Enqueue(start);

            while (queue.Count != 0)
            {
                var from = queue.Dequeue();
                if (from == end)
                    return Trace(start, end);

                foreach (var to in from.Edges.Keys)
                {
                    if (!visited.Add(to)) continue;
                    to.Predecessor = from;
                    queue.Enqueue(to);
                }
            }

            return null;
        }
        #endregion

        #region Dijkstra
        // Shortest total weight.
        private static List<VertexLabel> Dijkstra(GraphPanel graph, VertexLabel start, VertexLabel end)
        {
            var dist = graph.Vertices.ToDictionary(v => v, _ => int.MaxValue);
            var done = new HashSet<VertexLabel>();
            var pq = new PriorityQueue<VertexLabel, int>();

            dist[start] = 0;
            pq.Enqueue(start, 0);

            while (pq.TryDequeue(out var from, out var d))
            {
                if (!done.Add(from)) continue; // stale queue entry
                if (from == end)
                    return Trace(start, end);

                foreach (var (to, weight) in from.Edges)
                {
                    if (done.Contains(to)) continue;
                    var next = d + weight;
                    if (next >= dist[to]) continue;
                    dist[to] = next;
                    to.Predecessor = from;
                    pq.Enqueue(to, next);
                }
            }

            return null;
        }
        #endregion

        #region A*
        // Dijkstra guided by the straight-line distance to the destination.
        // Edge weights are rounded up and the heuristic is rounded down, so the heuristic never
        // overestimates and the path found is as short as Dijkstra's.
        private static List<VertexLabel> AStar(GraphPanel graph, VertexLabel start, VertexLabel end)
        {
            int H(VertexLabel n) => (int)Math.Floor(Distance(n.Center, end.Center));

            var gCost = graph.Vertices.ToDictionary(v => v, _ => int.MaxValue);
            var closed = new HashSet<VertexLabel>();
            var open = new PriorityQueue<VertexLabel, int>();

            gCost[start] = 0;
            open.Enqueue(start, H(start));

            while (open.TryDequeue(out var current, out _))
            {
                if (!closed.Add(current)) continue; // stale queue entry
                if (current == end)
                    return Trace(start, end);

                foreach (var (neighbor, weight) in current.Edges)
                {
                    if (closed.Contains(neighbor)) continue;
                    var next = gCost[current] + weight;
                    if (next >= gCost[neighbor]) continue;
                    gCost[neighbor] = next;
                    neighbor.Predecessor = current;
                    open.Enqueue(neighbor, next + H(neighbor));
                }
            }

            return null;
        }
        #endregion

        public static double Distance(PointF a, PointF b)
        {
            var dx = a.X - b.X;
            var dy = a.Y - b.Y;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        private static List<VertexLabel> Trace(VertexLabel start, VertexLabel end)
        {
            var path = new List<VertexLabel>();
            for (var v = end; v != null; v = v.Predecessor)
            {
                path.Add(v);
                if (v == start) break;
            }

            path.Reverse();
            return path;
        }
    }
}
