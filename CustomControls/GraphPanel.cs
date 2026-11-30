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
    public class GraphPanel : Panel
    {
        private const int MaxVertices = 255;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public VertexControlMenu VertexControlMenu { get; }
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IEnumerable<VertexLabel> Vertices => Controls.OfType<VertexLabel>();

        private int _nextVertexId;

        public GraphPanel()
        {
            DoubleBuffered = true;
            BackgroundImageLayout = ImageLayout.Stretch;
            BorderStyle = BorderStyle.FixedSingle;
            VertexControlMenu = new VertexControlMenu(this);

            Paint += Graph_Paint;
            MouseClick += (sender, args) =>
            {
                if (args.Button == MouseButtons.Left) AddVertexLabel(args.Location);
            };
        }

        #region Draw Edge
        private void Graph_Paint(object sender, PaintEventArgs e)
        {
            // e.Graphics belongs to the paint event; don't dispose it.
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var greenPen = new Pen(Color.ForestGreen);

            var drawn = new HashSet<(VertexLabel, VertexLabel)>();
            foreach (var from in Vertices)
            {
                foreach (var (to, weight) in from.Edges)
                {
                    // Undirected: each edge is stored on both ends, draw it once.
                    if (drawn.Contains((to, from))) continue;
                    drawn.Add((from, to));

                    PointF p1 = from.Center, p2 = to.Center;
                    g.DrawLine(greenPen, p1, p2);
                    var text = weight.ToString();
                    var s = g.MeasureString(text, Font);
                    g.DrawString(text, Font, Brushes.DeepPink,
                        (p1.X + p2.X) / 2 - s.Width / 2, (p1.Y + p2.Y) / 2 - s.Height / 2);
                }
            }
        }
        #endregion

        #region VertexControl
        public void RemoveAllVertex()
        {
            var vertices = Vertices.ToList();
            Controls.Clear();
            foreach (var v in vertices) v.Dispose();
            _nextVertexId = 0;
            VertexControlMenu.ResetSelection();
            Invalidate();
        }

        public VertexLabel AddVertexLabel(Point position)
        {
            if (Controls.Count >= MaxVertices)
            {
                Debug.Print($"Cannot add more than {MaxVertices} nodes");
                return null;
            }

            var vertex = new VertexLabel(position, (_nextVertexId++).ToString())
            {
                ContextMenuStrip = VertexControlMenu
            };
            Controls.Add(vertex);
            return vertex;
        }

        public void RemoveVertexLabel(VertexLabel vertexLabel)
        {
            foreach (var from in Vertices)
                from.Edges.Remove(vertexLabel);

            Controls.Remove(vertexLabel);
            // Called from the vertex's own context menu; dispose after the menu has finished closing.
            BeginInvoke(new Action(vertexLabel.Dispose));
            Invalidate();
        }

        /// <summary>Paints every vertex in its default / start / end colour.</summary>
        public void ResetVertexColors()
        {
            foreach (var v in Vertices)
            {
                v.BackColor = v == VertexControlMenu.Start ? VertexLabel.StartVertexColor
                    : v == VertexControlMenu.End ? VertexLabel.EndVertexColor
                    : VertexLabel.DefaultVertexColor;
            }
        }
        #endregion
    }

    public class VertexControlMenu : ContextMenuStrip
    {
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

            Items.Add(_ctrlConnect = new ToolStripMenuItem("From", null, (sender, args) => Connect(SourceControl as VertexLabel)));
            Items.Add(new ToolStripMenuItem("start", null, (sender, args) =>
            {
                Start = SourceControl as VertexLabel;
                _graphPanel.ResetVertexColors();
            }));
            Items.Add(new ToolStripMenuItem("dest", null, (sender, args) =>
            {
                End = SourceControl as VertexLabel;
                _graphPanel.ResetVertexColors();
            }));
            Items.Add(new ToolStripMenuItem("Remove", null, (sender, args) => Remove(SourceControl as VertexLabel)));
        }

        private void Connect(VertexLabel vertex)
        {
            if (vertex == null) return;

            if (_connectFrom == null)
            {
                _connectFrom = vertex;
                _ctrlConnect.Text = @"To";
                return;
            }

            if (_connectFrom == vertex) return; // no self loops; keep waiting for "To"

            _connectFrom.CreateEdge(vertex);
            vertex.CreateEdge(_connectFrom);
            _connectFrom = null;
            _ctrlConnect.Text = @"From";
            _graphPanel.Invalidate();
        }

        private void Remove(VertexLabel vertex)
        {
            if (vertex == null) return;

            if (vertex == _connectFrom)
            {
                _connectFrom = null;
                _ctrlConnect.Text = @"From";
            }
            if (vertex == Start) Start = null;
            if (vertex == End) End = null;

            _graphPanel.RemoveVertexLabel(vertex);
        }

        /// <summary>Forget start / dest / pending connection (used when the graph is cleared).</summary>
        public void ResetSelection()
        {
            Start = null;
            End = null;
            _connectFrom = null;
            _ctrlConnect.Text = @"From";
        }
    }
}
