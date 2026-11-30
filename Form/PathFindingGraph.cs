using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using PathFindingAlgorithms.CustomControls;

namespace PathFindingAlgorithms.Form
{
    public partial class PathFindingGraph : System.Windows.Forms.Form
    {
        public PathFindingGraph()
        {
            InitializeComponent();
            ctrlLogic.SelectedIndex = 0;
        }

        #region ctrl
        private void ctrlReset_Click(object sender, EventArgs e)
        {
            SetBackground(null);
            graphPanel1.RemoveAllVertex();
        }

        private void ctrlPathFinding_Click(object sender, EventArgs e)
        {
            var start = graphPanel1.VertexControlMenu.Start;
            var end = graphPanel1.VertexControlMenu.End;
            if (start == null || end == null)
            {
                MessageBox.Show(this, "Right-click vertices to choose a start and a dest first.", Text);
                return;
            }

            graphPanel1.ResetVertexColors();

            var path = PathFinder.Find((Algorithms)ctrlLogic.SelectedIndex, graphPanel1, start, end);
            if (path == null)
            {
                MessageBox.Show(this, "No path found.", Text);
                return;
            }

            foreach (var v in path)
                v.BackColor = VertexLabel.PathVertexColor;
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

        #region etc
        private void ToMyGithub_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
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
        #endregion
    }
}
