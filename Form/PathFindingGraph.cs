using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using PathFindingAlgorithms.CustomControls;

namespace PathFindingAlgorithms.Form
{
    public partial class PathFindingGraph : System.Windows.Forms.Form
    {
        private const string HelpText =
            "Left-click: add vertex  ·  Drag: move vertex  ·  Right-drag between vertices: connect  ·  Right-click a vertex: start / destination / remove";

        // Search being replayed. _stepIndex == Steps.Count means "next tick shows the result";
        // anything above that means the replay has finished.
        private SearchResult _result;
        private int _stepIndex;

        public PathFindingGraph()
        {
            InitializeComponent();
            BuildLegend();
            ctrlLogic.SelectedIndex = 0; // also fills in the description
            UpdateTimerInterval();
            statusLabel.Text = HelpText;
            UpdateButtons();
        }

        private Algorithms SelectedAlgorithm => (Algorithms)ctrlLogic.SelectedIndex;
        private bool Running => animationTimer.Enabled;
        private bool Finished => _result != null && _stepIndex > _result.Steps.Count;

        #region Search replay
        private void ctrlRun_Click(object sender, EventArgs e)
        {
            if (Running)
            {
                Pause();
                return;
            }

            if (!EnsureSearch()) return;
            animationTimer.Start();
            graphPanel1.Locked = true;
            UpdateButtons();
        }

        private void ctrlStep_Click(object sender, EventArgs e)
        {
            if (Running) Pause();
            if (!EnsureSearch()) return;
            Advance();
        }

        private void ctrlFinish_Click(object sender, EventArgs e)
        {
            if (!EnsureSearch()) return;
            while (!Finished) Advance();
        }

        private void ctrlClearResult_Click(object sender, EventArgs e) => ResetSearch(HelpText);

        private void animationTimer_Tick(object sender, EventArgs e) => Advance();

        /// <summary>Makes sure there is an unfinished search to replay, starting a new one if needed.</summary>
        private bool EnsureSearch()
        {
            if (_result != null && !Finished) return true;

            var start = graphPanel1.VertexControlMenu.Start;
            var end = graphPanel1.VertexControlMenu.End;
            if (start == null || end == null)
            {
                statusLabel.Text = "Right-click a vertex to set a start and a destination first.";
                MessageBox.Show(this, "Right-click a vertex to set a start and a destination first.", Text);
                return false;
            }

            graphPanel1.ClearResult();
            _result = PathFinder.Find(SelectedAlgorithm, graphPanel1, start, end);
            _stepIndex = 0;
            return true;
        }

        /// <summary>Shows the next step, or the final result after the last step.</summary>
        private void Advance()
        {
            if (_result == null || Finished) return;

            if (_stepIndex < _result.Steps.Count)
            {
                var step = _result.Steps[_stepIndex++];
                graphPanel1.ApplyStep(step);
                statusLabel.Text = $"Step {_stepIndex}: {step.Message}";
            }
            else
            {
                _stepIndex++;
                if (_result.Path != null)
                {
                    graphPanel1.ShowPath(_result.Path);
                    statusLabel.Text =
                        $"Path found: {_result.Path.Count - 1} edges, total weight {_result.TotalWeight}, " +
                        $"after visiting {_result.VisitedCount} vertices.";
                }
                else
                {
                    statusLabel.Text = $"No path: the destination can't be reached from the start (visited {_result.VisitedCount} vertices).";
                }
                Pause();
            }

            UpdateProgress();
            UpdateButtons();
        }

        private void Pause()
        {
            animationTimer.Stop();
            graphPanel1.Locked = false;
            UpdateButtons();
        }

        /// <summary>Stops any replay and removes its colours from the graph.</summary>
        private void ResetSearch(string status)
        {
            animationTimer.Stop();
            graphPanel1.Locked = false;
            _result = null;
            _stepIndex = 0;
            graphPanel1.ClearResult();
            statusLabel.Text = status;
            UpdateProgress();
            UpdateButtons();
        }

        private void UpdateProgress()
        {
            if (_result == null)
            {
                lblProgress.Text = "Not started";
                return;
            }

            var shown = Math.Min(_stepIndex, _result.Steps.Count);
            var visited = 0;
            for (var i = 0; i < shown; i++)
                if (_result.Steps[i].Kind == StepKind.Visit) visited++;

            lblProgress.Text = $"Step {shown} / {_result.Steps.Count}\nVisited vertices: {visited}";
            if (Finished)
                lblProgress.Text += _result.Path != null
                    ? $"\nPath: {_result.Path.Count - 1} edges, weight {_result.TotalWeight}"
                    : "\nNo path";
        }

        private void UpdateButtons()
        {
            // Run / Step / Finish after a finished replay simply start a new one.
            ctrlRun.Text = Running ? "❚❚ Pause" : "▶ Run";
            ctrlLogic.Enabled = !Running;
            ctrlClear.Enabled = !Running;
            LoadBG.Enabled = !Running;
        }

        private void ctrlSpeed_ValueChanged(object sender, EventArgs e) => UpdateTimerInterval();

        // Speed 1 = one step every 1.5 s, speed 10 = about 20 steps per second.
        private void UpdateTimerInterval() =>
            animationTimer.Interval = (int)(1500 * Math.Pow(50 / 1500.0, (ctrlSpeed.Value - 1) / 9.0));
        #endregion

        #region Graph / algorithm changes
        private void ctrlLogic_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblAlgorithm.Text = PathFinder.Name(SelectedAlgorithm);
            lblDescription.Text = PathFinder.Describe(SelectedAlgorithm);
            if (_result != null) ResetSearch(HelpText);
        }

        private void graphPanel1_GraphChanged(object sender, EventArgs e)
        {
            if (_result != null) ResetSearch(HelpText);
        }

        private void ctrlReset_Click(object sender, EventArgs e)
        {
            SetBackground(null);
            graphPanel1.RemoveAllVertex();
            ResetSearch(HelpText);
        }

        private void ctrlLoadBg_Click(object sender, EventArgs e)
        {
            using var fd = new OpenFileDialog { Filter = "ImageFiles|*.png;*.jpeg;*.jpg;*.gif" };
            if (fd.ShowDialog() != DialogResult.OK) return;

            try
            {
                SetBackground(Image.FromFile(fd.FileName));
            }
            catch (Exception ex) when (ex is OutOfMemoryException or System.IO.IOException)
            {
                // Image.FromFile throws OutOfMemoryException for files that aren't valid images.
                MessageBox.Show(this, "Couldn't load that image.", Text);
            }
        }

        private void SetBackground(Image image)
        {
            var old = graphPanel1.BackgroundImage;
            graphPanel1.BackgroundImage = image;
            old?.Dispose();
        }
        #endregion

        #region Legend
        private void BuildLegend()
        {
            AddLegendItem(VertexLabel.StartVertexColor, "Start");
            AddLegendItem(VertexLabel.EndVertexColor, "Destination");
            AddLegendItem(VertexLabel.DefaultVertexColor, "Not reached yet");
            AddLegendItem(VertexLabel.FrontierVertexColor, "In the queue (found, not visited)");
            AddLegendItem(VertexLabel.CurrentVertexColor, "Being visited now");
            AddLegendItem(VertexLabel.VisitedVertexColor, "Visited");
            AddLegendItem(VertexLabel.PathVertexColor, "Final path");
            AddLegendItem(VertexLabel.CurrentVertexColor, "Orange edge: how the search reached a vertex", 4);
        }

        private void AddLegendItem(Color color, string text, int swatchHeight = 16)
        {
            var row = new FlowLayoutPanel
            {
                AutoSize = true,
                WrapContents = false,
                Margin = new Padding(0, 2, 0, 2)
            };
            row.Controls.Add(new Label
            {
                BackColor = color,
                Size = new Size(16, swatchHeight),
                BorderStyle = swatchHeight == 16 ? BorderStyle.FixedSingle : BorderStyle.None,
                Margin = new Padding(3, 1 + (16 - swatchHeight) / 2, 3, 0)
            });
            row.Controls.Add(new Label { Text = text, AutoSize = true, MaximumSize = new Size(195, 0) });
            legend.Controls.Add(row);
        }
        #endregion

        private void ToMyGithub_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "https://github.com/chihungim",
                    UseShellExecute = true
                });
            }
            catch (Exception exception)
            {
                Debug.Print(exception.ToString());
            }
        }
    }
}
