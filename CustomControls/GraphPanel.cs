using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace PathFindingAlgorithms.CustomControls
{
    /// <summary>
    /// Canvas that holds the vertices and draws the edges.
    /// Left-click: add vertex. Left-drag a vertex: move it. Right-drag from a vertex to another: connect.
    /// Right-click a vertex: menu (start / destination / connect / remove).
    /// </summary>
    public class GraphPanel : Panel
    {
        private const int MaxVertices = 255;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public VertexControlMenu VertexControlMenu { get; }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IEnumerable<VertexLabel> Vertices => Controls.OfType<VertexLabel>();

        /// <summary>When true (e.g. during an animation) the graph can't be edited.</summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Locked { get; set; }

        /// <summary>Raised whenever vertices, edges, start or destination change.</summary>
        public event EventHandler GraphChanged;

        private int _nextVertexId;

        // Search visualisation state
        private readonly Dictionary<VertexLabel, string> _annotations = new Dictionary<VertexLabel, string>();
        private readonly Dictionary<VertexLabel, VertexLabel> _treeParent = new Dictionary<VertexLabel, VertexLabel>();
        private readonly HashSet<(VertexLabel, VertexLabel)> _pathEdges = new HashSet<(VertexLabel, VertexLabel)>();
        private readonly HashSet<VertexLabel> _visited = new HashSet<VertexLabel>();
        private VertexLabel _current;

        // Mouse drag state
        private VertexLabel _pressed;
        private MouseButtons _pressedButton;
        private Point _pressPoint;      // in the pressed vertex's coordinates
        private bool _dragging;
        private Point _connectPoint;    // rubber-band end point while right-dragging, panel coordinates

        public GraphPanel()
        {
            DoubleBuffered = true;
            BackgroundImageLayout = ImageLayout.Stretch;
            BorderStyle = BorderStyle.FixedSingle;
            VertexControlMenu = new VertexControlMenu(this);

            Paint += Graph_Paint;
            MouseClick += (sender, args) =>
            {
                if (args.Button == MouseButtons.Left && !Locked) AddVertexLabel(args.Location);
            };
        }

        #region Drawing
        private void Graph_Paint(object sender, PaintEventArgs e)
        {
            // e.Graphics belongs to the paint event; don't dispose it.
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var edgePen = new Pen(Color.ForestGreen, 1.5f);
            using var treePen = new Pen(VertexLabel.CurrentVertexColor, 3f);
            using var pathPen = new Pen(VertexLabel.PathVertexColor, 5f);
            using var labelBack = new SolidBrush(Color.FromArgb(200, Color.White));

            var drawn = new HashSet<(VertexLabel, VertexLabel)>();
            foreach (var from in Vertices)
            {
                foreach (var (to, weight) in from.Edges)
                {
                    // Undirected: each edge is stored on both ends, draw it once.
                    if (drawn.Contains((to, from))) continue;
                    drawn.Add((from, to));

                    PointF p1 = from.Center, p2 = to.Center;
                    var pen = _pathEdges.Contains((from, to)) ? pathPen
                        : IsTreeEdge(from, to) ? treePen
                        : edgePen;
                    g.DrawLine(pen, p1, p2);

                    var text = weight.ToString();
                    var s = g.MeasureString(text, Font);
                    var pos = new PointF((p1.X + p2.X) / 2 - s.Width / 2, (p1.Y + p2.Y) / 2 - s.Height / 2);
                    g.FillRectangle(labelBack, pos.X, pos.Y, s.Width, s.Height);
                    g.DrawString(text, Font, Brushes.DeepPink, pos);
                }
            }

            // Values the algorithm assigned to each vertex (depth, distance or f-cost), drawn above it.
            using var boldFont = new Font(Font, FontStyle.Bold);
            foreach (var (v, text) in _annotations)
            {
                var s = g.MeasureString(text, boldFont);
                var pos = new PointF(v.Center.X - s.Width / 2, v.Top - s.Height - 1);
                g.FillRectangle(labelBack, pos.X, pos.Y, s.Width, s.Height);
                g.DrawString(text, boldFont, Brushes.Black, pos);
            }

            // Rubber band while connecting.
            if (_dragging && _pressedButton == MouseButtons.Right && _pressed != null)
            {
                using var dashPen = new Pen(Color.Gray, 2f) { DashStyle = DashStyle.Dash };
                g.DrawLine(dashPen, _pressed.Center, _connectPoint);
            }
        }

        private bool IsTreeEdge(VertexLabel a, VertexLabel b) =>
            (_treeParent.TryGetValue(a, out var pa) && pa == b) ||
            (_treeParent.TryGetValue(b, out var pb) && pb == a);
        #endregion

        #region Search visualisation
        /// <summary>Removes everything a search painted and restores the default colours.</summary>
        public void ClearResult()
        {
            _annotations.Clear();
            _treeParent.Clear();
            _pathEdges.Clear();
            _visited.Clear();
            _current = null;
            ResetVertexColors();
            Invalidate();
        }

        public void ApplyStep(Step step)
        {
            var v = step.Vertex;
            if (step.Annotation != null) _annotations[v] = step.Annotation;

            if (step.Kind == StepKind.Discover)
            {
                if (step.From != null) _treeParent[v] = step.From;
                if (!_visited.Contains(v)) SetColor(v, VertexLabel.FrontierVertexColor);
            }
            else
            {
                if (_current != null) SetColor(_current, VertexLabel.VisitedVertexColor);
                _current = v;
                _visited.Add(v);
                SetColor(v, VertexLabel.CurrentVertexColor);
            }
            Invalidate();
        }

        public void ShowPath(IList<VertexLabel> path)
        {
            if (_current != null) SetColor(_current, VertexLabel.VisitedVertexColor);
            _current = null;

            for (var i = 0; i < path.Count; i++)
            {
                SetColor(path[i], VertexLabel.PathVertexColor);
                if (i > 0)
                {
                    _pathEdges.Add((path[i - 1], path[i]));
                    _pathEdges.Add((path[i], path[i - 1]));
                }
            }
            Invalidate();
        }

        /// <summary>Paints every vertex in its default / start / destination colour.</summary>
        public void ResetVertexColors()
        {
            foreach (var v in Vertices)
            {
                var isEndpoint = v == VertexControlMenu.Start || v == VertexControlMenu.End;
                v.BackColor = v == VertexControlMenu.Start ? VertexLabel.StartVertexColor
                    : v == VertexControlMenu.End ? VertexLabel.EndVertexColor
                    : VertexLabel.DefaultVertexColor;
                v.ForeColor = isEndpoint ? Color.White : Color.Black;
            }
        }

        // Start and destination keep their own colours so they stay recognisable during a search.
        private void SetColor(VertexLabel v, Color color)
        {
            if (v == VertexControlMenu.Start || v == VertexControlMenu.End) return;
            v.BackColor = color;
            v.ForeColor = color == VertexLabel.PathVertexColor ? Color.White : Color.Black;
        }
        #endregion

        #region Editing
        /// <summary>Clears any search result and tells listeners the graph changed.</summary>
        internal void OnGraphEdited()
        {
            ClearResult();
            GraphChanged?.Invoke(this, EventArgs.Empty);
        }

        public void RemoveAllVertex()
        {
            var vertices = Vertices.ToList();
            Controls.Clear();
            foreach (var v in vertices) v.Dispose();
            _nextVertexId = 0;
            VertexControlMenu.ResetSelection();
            OnGraphEdited();
        }

        public VertexLabel AddVertexLabel(Point position)
        {
            if (Controls.Count >= MaxVertices)
            {
                Debug.Print($"Cannot add more than {MaxVertices} nodes");
                return null;
            }

            var vertex = new VertexLabel(position, (_nextVertexId++).ToString());
            vertex.MouseDown += Vertex_MouseDown;
            vertex.MouseMove += Vertex_MouseMove;
            vertex.MouseUp += Vertex_MouseUp;
            Controls.Add(vertex);
            OnGraphEdited();
            return vertex;
        }

        public void Connect(VertexLabel a, VertexLabel b)
        {
            if (a == null || b == null || a == b) return;
            a.CreateEdge(b);
            b.CreateEdge(a);
            OnGraphEdited();
        }

        public void RemoveVertexLabel(VertexLabel vertexLabel)
        {
            foreach (var from in Vertices)
                from.Edges.Remove(vertexLabel);

            Controls.Remove(vertexLabel);
            // Usually called from the vertex's own context menu; dispose after the menu has finished closing.
            BeginInvoke(new Action(vertexLabel.Dispose));
            OnGraphEdited();
        }
        #endregion

        #region Mouse
        private void Vertex_MouseDown(object sender, MouseEventArgs e)
        {
            if (Locked) return;
            _pressed = (VertexLabel)sender;
            _pressedButton = e.Button;
            _pressPoint = e.Location;
            _dragging = false;
            _pressed.Capture = true; // keep receiving MouseMove/MouseUp after leaving the vertex
        }

        private void Vertex_MouseMove(object sender, MouseEventArgs e)
        {
            if (_pressed == null || sender != _pressed) return;

            var panelPoint = PointToClient(_pressed.PointToScreen(e.Location));
            if (!_dragging)
            {
                var drag = SystemInformation.DragSize;
                if (Math.Abs(e.X - _pressPoint.X) < drag.Width && Math.Abs(e.Y - _pressPoint.Y) < drag.Height)
                    return;
                _dragging = true;
            }

            if (_pressedButton == MouseButtons.Left)
            {
                // Move the vertex, keeping it inside the canvas.
                var x = Math.Clamp(panelPoint.X - _pressPoint.X, 0, Math.Max(0, ClientSize.Width - _pressed.Width));
                var y = Math.Clamp(panelPoint.Y - _pressPoint.Y, 0, Math.Max(0, ClientSize.Height - _pressed.Height));
                _pressed.Location = new Point(x, y);
                _pressed.UpdateEdgeWeights();
                Invalidate();
            }
            else if (_pressedButton == MouseButtons.Right)
            {
                _connectPoint = panelPoint;
                Invalidate();
            }
        }

        private void Vertex_MouseUp(object sender, MouseEventArgs e)
        {
            var pressed = _pressed;
            var wasDragging = _dragging;
            _pressed = null;
            _dragging = false;
            if (pressed == null || sender != pressed) return;

            if (e.Button == MouseButtons.Right && !wasDragging)
            {
                VertexControlMenu.Show(pressed, e.Location);
            }
            else if (e.Button == MouseButtons.Right)
            {
                var target = GetChildAtPoint(PointToClient(pressed.PointToScreen(e.Location))) as VertexLabel;
                if (target != null && target != pressed) Connect(pressed, target);
                Invalidate(); // remove the rubber band
            }
            else if (e.Button == MouseButtons.Left && wasDragging)
            {
                OnGraphEdited(); // weights changed
            }
        }
        #endregion
    }

    public class VertexControlMenu : ContextMenuStrip
    {
        private const string ConnectFromText = "Connect from here";
        private const string ConnectToText = "Connect to here";

        private readonly ToolStripMenuItem _ctrlConnect;
        private readonly GraphPanel _graphPanel;
        private VertexLabel _connectFrom;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public VertexLabel Start { get; private set; }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public VertexLabel End { get; private set; }

        public VertexControlMenu(GraphPanel graphPanel)
        {
            _graphPanel = graphPanel;

            Items.Add(new ToolStripMenuItem("Set as start", null, (sender, args) =>
            {
                var v = SourceControl as VertexLabel;
                if (v == End) End = null;
                Start = v;
                _graphPanel.OnGraphEdited();
            }));
            Items.Add(new ToolStripMenuItem("Set as destination", null, (sender, args) =>
            {
                var v = SourceControl as VertexLabel;
                if (v == Start) Start = null;
                End = v;
                _graphPanel.OnGraphEdited();
            }));
            Items.Add(new ToolStripSeparator());
            Items.Add(_ctrlConnect = new ToolStripMenuItem(ConnectFromText, null, (sender, args) => Connect(SourceControl as VertexLabel)));
            Items.Add(new ToolStripMenuItem("Remove", null, (sender, args) => Remove(SourceControl as VertexLabel)));
        }

        private void Connect(VertexLabel vertex)
        {
            if (vertex == null) return;

            if (_connectFrom == null)
            {
                _connectFrom = vertex;
                _ctrlConnect.Text = ConnectToText;
                return;
            }

            if (_connectFrom == vertex) return; // no self loops; keep waiting for the second vertex

            _graphPanel.Connect(_connectFrom, vertex);
            _connectFrom = null;
            _ctrlConnect.Text = ConnectFromText;
        }

        private void Remove(VertexLabel vertex)
        {
            if (vertex == null) return;

            if (vertex == _connectFrom)
            {
                _connectFrom = null;
                _ctrlConnect.Text = ConnectFromText;
            }
            if (vertex == Start) Start = null;
            if (vertex == End) End = null;

            _graphPanel.RemoveVertexLabel(vertex);
        }

        /// <summary>Forget start / destination / pending connection (used when the graph is cleared).</summary>
        public void ResetSelection()
        {
            Start = null;
            End = null;
            _connectFrom = null;
            _ctrlConnect.Text = ConnectFromText;
        }
    }
}
