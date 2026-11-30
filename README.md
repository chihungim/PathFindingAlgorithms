# What is this?
Pathfinding algorithms visualized with WinForms.

# How to use?
Download the latest release and run the .exe file (requires the .NET 10 Desktop Runtime),
or build it yourself with `dotnet run` on Windows.

- **Left-click** the canvas to add a vertex.
- **Right-click** a vertex for its menu:
  - `From` → `To`: connect two vertices (edge weight = distance between them in pixels).
  - `start` / `dest`: choose the start (blue) and destination (red) vertex.
  - `Remove`: delete the vertex and its edges.
- Pick an algorithm from the drop-down and press **FindPath**. The path is shown in purple.
- **Load BG** puts an image (e.g. a map) behind the graph; **Reset** clears everything.

# Used Algorithms

### BFS (Breadth-First Search)
Explores the graph level by level from the start vertex using a queue.
It finds the path with the **fewest edges** and ignores edge weights, so on this weighted
graph its path is not necessarily the shortest in distance. O(V + E).

### Dijkstra
Repeatedly takes the unvisited vertex with the smallest known distance from the start
(using a priority queue) and relaxes its edges. With non-negative weights this gives the
path with the **smallest total weight**. O((V + E) log V).

### A*
Dijkstra plus a heuristic: vertices are ordered by `g(n) + h(n)`, where `g` is the distance
travelled so far and `h` is the straight-line distance from `n` to the destination.
Because a straight line is never longer than any real route, `h` never overestimates,
so A* finds the same shortest path as Dijkstra while usually exploring fewer vertices.
