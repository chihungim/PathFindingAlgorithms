using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace PathFindingAlgorithms.CustomControls
{
    public class VertexLabel : Label
    {
        public static readonly Size DefaultVertexSize = new Size(30, 30);
        public static readonly Color DefaultVertexColor = Color.Chartreuse;
        public static readonly Color StartVertexColor = Color.DodgerBlue;
        public static readonly Color EndVertexColor = Color.OrangeRed;
        public static readonly Color PathVertexColor = Color.DarkMagenta;
        public static readonly Color FrontierVertexColor = Color.Gold;
        public static readonly Color CurrentVertexColor = Color.DarkOrange;
        public static readonly Color VisitedVertexColor = Color.LightSteelBlue;
        public int Radius = 30;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public VertexLabel Predecessor { get; set; }

        /// <summary>Adjacent vertices and the edge weight to each (undirected graph: stored on both ends).</summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Dictionary<VertexLabel, int> Edges { get; } = new Dictionary<VertexLabel, int>();

        [Browsable(false)]
        public PointF Center => new PointF(Location.X + Width / 2f, Location.Y + Height / 2f);

        public VertexLabel(Point point, string name)
        {
            DoubleBuffered = true;
            Name = name;
            Text = name;
            TextAlign = ContentAlignment.MiddleCenter;
            Size = DefaultVertexSize;
            Location = new Point(point.X - DefaultVertexSize.Width / 2, point.Y - DefaultVertexSize.Height / 2);
            BackColor = DefaultVertexColor;
        }

        #region RoundLabel

        [DllImport("gdi32.dll")]
        private static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect,
            int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);

        [DllImport("gdi32.dll")]
        private static extern bool DeleteObject(IntPtr hObject);

        private void RecreateRegion()
        {
            var bounds = ClientRectangle;
            var hRgn = CreateRoundRectRgn(bounds.Left, bounds.Top, bounds.Right, bounds.Bottom, Radius, Radius);
            try
            {
                var old = Region;
                Region = Region.FromHrgn(hRgn); // copies the region, so the handle can be freed
                old?.Dispose();
            }
            finally
            {
                DeleteObject(hRgn);
            }
            Invalidate();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            RecreateRegion();
        }

        #endregion

        public void CreateEdge(VertexLabel vertex)
        {
            if (Edges.ContainsKey(vertex))
            {
                Debug.Print("These Nodes are already connected");
                return;
            }

            Edges.Add(vertex, WeightTo(vertex));
        }

        /// <summary>Recalculates the weight of every edge touching this vertex (after it was moved).</summary>
        public void UpdateEdgeWeights()
        {
            foreach (var neighbor in new List<VertexLabel>(Edges.Keys))
            {
                var w = WeightTo(neighbor);
                Edges[neighbor] = w;
                neighbor.Edges[this] = w;
            }
        }

        // Rounded up so the A* heuristic (straight-line distance, rounded down) stays admissible.
        private int WeightTo(VertexLabel vertex) =>
            (int)Math.Ceiling(PathFinder.Distance(Center, vertex.Center));
    }
}
