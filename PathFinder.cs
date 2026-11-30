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

    public enum StepKind
    {
        /// <summary>A vertex was added to the queue, or got a better cost while waiting in it.</summary>
        Discover,
        /// <summary>A vertex was taken out of the queue and its edges are being examined.</summary>
        Visit
    }

    /// <summary>One event of a search, replayed by the UI to animate the algorithm.</summary>
    public sealed class Step
    {
        public StepKind Kind { get; }
        public VertexLabel Vertex { get; }
        /// <summary>For <see cref="StepKind.Discover"/>: the vertex the search came from (null for the start).</summary>
        public VertexLabel From { get; }
        /// <summary>Short text drawn next to the vertex, e.g. its current distance.</summary>
        public string Annotation { get; }
        /// <summary>One-sentence explanation of what happened, shown in the status bar.</summary>
        public string Message { get; }

        public Step(StepKind kind, VertexLabel vertex, VertexLabel from, string annotation, string message)
        {
            Kind = kind;
            Vertex = vertex;
            From = from;
            Annotation = annotation;
            Message = message;
        }
    }

    public sealed class SearchResult
    {
        public List<Step> Steps { get; } = new List<Step>();
        /// <summary>Start..end inclusive, or null when end is unreachable.</summary>
        public List<VertexLabel> Path { get; set; }
        public int VisitedCount => Steps.Count(s => s.Kind == StepKind.Visit);

        public int TotalWeight
        {
            get
            {
                if (Path == null) return 0;
                var sum = 0;
                for (var i = 1; i < Path.Count; i++)
                    sum += Path[i - 1].Edges[Path[i]];
                return sum;
            }
        }
    }

    /// <summary>
    /// Path finding algorithms over the vertices of a <see cref="GraphPanel"/>.
    /// Every search records its steps so the UI can replay them one at a time.
    /// </summary>
    public static class PathFinder
    {
        public static SearchResult Find(Algorithms algorithm, GraphPanel graph, VertexLabel start, VertexLabel end)
        {
            // Clear predecessors left over from a previous run; otherwise tracing can follow
            // stale links (wrong path, or an endless loop when they form a cycle).
            foreach (var vertex in graph.Vertices)
                vertex.Predecessor = null;

            var result = new SearchResult();
            switch (algorithm)
            {
                case Algorithms.Bfs: Bfs(result, start, end); break;
                case Algorithms.Dijkstra: Dijkstra(result, graph, start, end); break;
                case Algorithms.AStar: AStar(result, graph, start, end); break;
                default: throw new ArgumentOutOfRangeException(nameof(algorithm));
            }
            return result;
        }

        public static string Name(Algorithms algorithm) => algorithm switch
        {
            Algorithms.Bfs => "BFS (Breadth-First Search)",
            Algorithms.Dijkstra => "Dijkstra",
            Algorithms.AStar => "A* (A-Star)",
            _ => algorithm.ToString()
        };

        public static string Describe(Algorithms algorithm) => algorithm switch
        {
            Algorithms.Bfs =>
                "Explores the graph in rings: first every vertex 1 edge away from the start, " +
                "then 2 edges away, and so on, using a FIFO queue.\n\n" +
                "Finds the path with the FEWEST EDGES. It ignores edge weights, so the path " +
                "may not be the shortest in distance.\n\n" +
                "Number above a vertex: how many edges from the start.",
            Algorithms.Dijkstra =>
                "Always continues from the unvisited vertex closest to the start " +
                "(a priority queue ordered by distance d). Each time it visits a vertex, " +
                "that vertex's distance is final.\n\n" +
                "Finds the path with the SMALLEST TOTAL WEIGHT, but searches in every " +
                "direction equally.\n\n" +
                "d above a vertex: best distance from the start found so far.",
            Algorithms.AStar =>
                "Dijkstra with a sense of direction. The queue is ordered by f = g + h:\n" +
                "  g = distance travelled from the start\n" +
                "  h = straight-line distance to the destination (a guess that never overestimates)\n\n" +
                "Finds the same shortest path as Dijkstra, but heads toward the destination " +
                "so it usually visits fewer vertices.",
            _ => ""
        };

        #region BFS
        private static void Bfs(SearchResult r, VertexLabel start, VertexLabel end)
        {
            var queue = new Queue<VertexLabel>();
            var depth = new Dictionary<VertexLabel, int> { [start] = 0 };
            queue.Enqueue(start);
            r.Steps.Add(new Step(StepKind.Discover, start, null, "0", $"Put start {start.Text} in the queue."));

            while (queue.Count != 0)
            {
                var from = queue.Dequeue();
                if (from == end)
                {
                    r.Steps.Add(new Step(StepKind.Visit, from, null, null,
                        $"Took {from.Text} out of the queue: it's the destination, {depth[from]} edges from the start. Done!"));
                    r.Path = Trace(start, end);
                    return;
                }

                r.Steps.Add(new Step(StepKind.Visit, from, null, null,
                    $"Took {from.Text} out of the queue (first in, first out). Checking its neighbours."));

                foreach (var to in from.Edges.Keys)
                {
                    if (depth.ContainsKey(to)) continue; // already seen
                    depth[to] = depth[from] + 1;
                    to.Predecessor = from;
                    queue.Enqueue(to);
                    r.Steps.Add(new Step(StepKind.Discover, to, from, depth[to].ToString(),
                        $"Found {to.Text} from {from.Text}: {depth[to]} edges from the start. Added to the back of the queue."));
                }
            }
        }
        #endregion

        #region Dijkstra
        private static void Dijkstra(SearchResult r, GraphPanel graph, VertexLabel start, VertexLabel end)
        {
            var dist = graph.Vertices.ToDictionary(v => v, _ => int.MaxValue);
            var done = new HashSet<VertexLabel>();
            var pq = new PriorityQueue<VertexLabel, int>();

            dist[start] = 0;
            pq.Enqueue(start, 0);
            r.Steps.Add(new Step(StepKind.Discover, start, null, "d=0", $"Start {start.Text} has distance d=0."));

            while (pq.TryDequeue(out var from, out var d))
            {
                if (!done.Add(from)) continue; // stale queue entry: a shorter distance was already processed
                if (from == end)
                {
                    r.Steps.Add(new Step(StepKind.Visit, from, null, null,
                        $"Reached destination {from.Text}: shortest distance is {d}. Done!"));
                    r.Path = Trace(start, end);
                    return;
                }

                r.Steps.Add(new Step(StepKind.Visit, from, null, null,
                    $"Visit {from.Text}, the closest unvisited vertex (d={d}). Its distance is now final."));

                foreach (var (to, weight) in from.Edges)
                {
                    if (done.Contains(to)) continue;
                    var next = d + weight;
                    if (next >= dist[to]) continue;
                    var wasKnown = dist[to] != int.MaxValue;
                    dist[to] = next;
                    to.Predecessor = from;
                    pq.Enqueue(to, next);
                    r.Steps.Add(new Step(StepKind.Discover, to, from, $"d={next}", wasKnown
                        ? $"Shorter route to {to.Text} via {from.Text}: {d} + {weight} = {next}. Updated."
                        : $"Found {to.Text} via {from.Text}: d = {d} + {weight} = {next}."));
                }
            }
        }
        #endregion

        #region A*
        // Edge weights are rounded up and the heuristic is rounded down, so the heuristic never
        // overestimates and the path found is as short as Dijkstra's.
        private static void AStar(SearchResult r, GraphPanel graph, VertexLabel start, VertexLabel end)
        {
            int H(VertexLabel n) => (int)Math.Floor(Distance(n.Center, end.Center));

            var gCost = graph.Vertices.ToDictionary(v => v, _ => int.MaxValue);
            var closed = new HashSet<VertexLabel>();
            var open = new PriorityQueue<VertexLabel, int>();

            gCost[start] = 0;
            open.Enqueue(start, H(start));
            r.Steps.Add(new Step(StepKind.Discover, start, null, $"f={H(start)}",
                $"Start {start.Text}: g=0, h={H(start)} (straight line to destination), f=g+h={H(start)}."));

            while (open.TryDequeue(out var current, out var f))
            {
                if (!closed.Add(current)) continue; // stale queue entry
                if (current == end)
                {
                    r.Steps.Add(new Step(StepKind.Visit, current, null, null,
                        $"Reached destination {current.Text}: shortest distance is {gCost[current]}. Done!"));
                    r.Path = Trace(start, end);
                    return;
                }

                r.Steps.Add(new Step(StepKind.Visit, current, null, null,
                    $"Expand {current.Text}, the vertex with the lowest f={f} (g={gCost[current]} + h={H(current)})."));

                foreach (var (neighbor, weight) in current.Edges)
                {
                    if (closed.Contains(neighbor)) continue;
                    var g = gCost[current] + weight;
                    if (g >= gCost[neighbor]) continue;
                    var wasKnown = gCost[neighbor] != int.MaxValue;
                    gCost[neighbor] = g;
                    neighbor.Predecessor = current;
                    var h = H(neighbor);
                    open.Enqueue(neighbor, g + h);
                    r.Steps.Add(new Step(StepKind.Discover, neighbor, current, $"f={g + h}",
                        (wasKnown ? $"Better route to {neighbor.Text} via {current.Text}: " : $"Found {neighbor.Text} via {current.Text}: ") +
                        $"g={g}, h={h}, f={g + h}."));
                }
            }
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
