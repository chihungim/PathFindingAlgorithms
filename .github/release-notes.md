Pathfinding algorithms visualized with WinForms — rebuilt as an educational tool.

## Download
Pick the exe for your PC and just run it (no .NET install needed):
- **PathFindingAlgorithms-win-x64.exe** — most Windows PCs
- **PathFindingAlgorithms-win-x86.exe** — 32-bit Windows
- **PathFindingAlgorithms-win-arm64.exe** — ARM devices (e.g. Snapdragon laptops)

## What's new
- **Watch the search step by step:** Run (with speed control), Step, Finish.
  Each step is explained in the status bar, and each vertex shows the value the
  algorithm keeps for it (edges from start / distance `d` / `f = g + h`).
- Colours for queued / current / visited vertices and the final path; orange edges show how
  the search reached each vertex.
- Side panel with an explanation of each algorithm, progress and a legend.
- Drag to move vertices, right-drag to connect them.
- Fixes: A* now always finds the shortest path, stale results from a previous run no longer
  leak into the next one, Reset no longer crashes FindPath, and several resource leaks.
- Updated to .NET 10.
