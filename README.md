# What is this?
Pathfinding algorithms visualized with WinForms.

# How to use?
Download the `.exe` for your PC from the latest release and run it (no .NET install needed),
or build it yourself with `dotnet run` on Windows.

- **Left-click** the canvas to add a vertex. **Drag** a vertex to move it.
- **Right-drag** from one vertex to another to connect them (edge weight = distance in pixels).
- **Right-click** a vertex to set it as the **start** (blue) or **destination** (red), or remove it.
- Pick an algorithm, then:
  - **Run** animates the search (adjust **Speed**), **Step** shows one step at a time,
    **Finish** jumps to the result, **Clear** removes the result.
  - Each step is explained in the status bar, and the value the algorithm keeps for each
    vertex (edges from start / distance `d` / `f = g + h`) is drawn above it.
  - Colours: yellow = in the queue, orange = being visited, grey-blue = visited, purple = final path.
    Orange edges show how the search reached each vertex.
- The panel on the right explains the selected algorithm and shows progress.
- **Load BG** puts an image (e.g. a map) behind the graph; **Reset all** clears everything.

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
