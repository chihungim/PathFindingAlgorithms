
namespace PathFindingAlgorithms.Form
{
    partial class PathFindingGraph
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.Title = new System.Windows.Forms.Label();
            this.toolbar = new System.Windows.Forms.FlowLayoutPanel();
            this.ctrlLogic = new System.Windows.Forms.ComboBox();
            this.ctrlRun = new System.Windows.Forms.Button();
            this.ctrlStep = new System.Windows.Forms.Button();
            this.ctrlFinish = new System.Windows.Forms.Button();
            this.ctrlClearResult = new System.Windows.Forms.Button();
            this.speedLabel = new System.Windows.Forms.Label();
            this.ctrlSpeed = new System.Windows.Forms.TrackBar();
            this.ctrlClear = new System.Windows.Forms.Button();
            this.LoadBG = new System.Windows.Forms.Button();
            this.infoPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.lblAlgorithm = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblProgressTitle = new System.Windows.Forms.Label();
            this.lblProgress = new System.Windows.Forms.Label();
            this.lblLegendTitle = new System.Windows.Forms.Label();
            this.legend = new System.Windows.Forms.FlowLayoutPanel();
            this.graphPanel1 = new PathFindingAlgorithms.CustomControls.GraphPanel();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.ToMyGithub = new System.Windows.Forms.ToolStripStatusLabel();
            this.animationTimer = new System.Windows.Forms.Timer(this.components);
            this.toolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ctrlSpeed)).BeginInit();
            this.infoPanel.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            //
            // Title
            //
            this.Title.Dock = System.Windows.Forms.DockStyle.Top;
            this.Title.Font = new System.Drawing.Font("Georgia", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.Title.Name = "Title";
            this.Title.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.Title.Size = new System.Drawing.Size(1000, 42);
            this.Title.TabIndex = 0;
            this.Title.Text = "PathFinding Visualizer";
            this.Title.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // toolbar
            //
            this.toolbar.AutoSize = true;
            this.toolbar.Controls.Add(this.ctrlLogic);
            this.toolbar.Controls.Add(this.ctrlRun);
            this.toolbar.Controls.Add(this.ctrlStep);
            this.toolbar.Controls.Add(this.ctrlFinish);
            this.toolbar.Controls.Add(this.ctrlClearResult);
            this.toolbar.Controls.Add(this.speedLabel);
            this.toolbar.Controls.Add(this.ctrlSpeed);
            this.toolbar.Controls.Add(this.ctrlClear);
            this.toolbar.Controls.Add(this.LoadBG);
            this.toolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.toolbar.Name = "toolbar";
            this.toolbar.Padding = new System.Windows.Forms.Padding(2);
            this.toolbar.TabIndex = 1;
            //
            // ctrlLogic
            //
            this.ctrlLogic.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ctrlLogic.FormattingEnabled = true;
            this.ctrlLogic.Items.AddRange(new object[] {
            "BFS",
            "Dijkstra",
            "A*"});
            this.ctrlLogic.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this.ctrlLogic.Name = "ctrlLogic";
            this.ctrlLogic.Size = new System.Drawing.Size(110, 23);
            this.ctrlLogic.TabIndex = 0;
            this.ctrlLogic.SelectedIndexChanged += new System.EventHandler(this.ctrlLogic_SelectedIndexChanged);
            //
            // ctrlRun
            //
            this.ctrlRun.Name = "ctrlRun";
            this.ctrlRun.Size = new System.Drawing.Size(80, 32);
            this.ctrlRun.TabIndex = 1;
            this.ctrlRun.Text = "▶ Run";
            this.ctrlRun.UseVisualStyleBackColor = true;
            this.ctrlRun.Click += new System.EventHandler(this.ctrlRun_Click);
            //
            // ctrlStep
            //
            this.ctrlStep.Name = "ctrlStep";
            this.ctrlStep.Size = new System.Drawing.Size(80, 32);
            this.ctrlStep.TabIndex = 2;
            this.ctrlStep.Text = "Step";
            this.ctrlStep.UseVisualStyleBackColor = true;
            this.ctrlStep.Click += new System.EventHandler(this.ctrlStep_Click);
            //
            // ctrlFinish
            //
            this.ctrlFinish.Name = "ctrlFinish";
            this.ctrlFinish.Size = new System.Drawing.Size(80, 32);
            this.ctrlFinish.TabIndex = 3;
            this.ctrlFinish.Text = "Finish ⏭";
            this.ctrlFinish.UseVisualStyleBackColor = true;
            this.ctrlFinish.Click += new System.EventHandler(this.ctrlFinish_Click);
            //
            // ctrlClearResult
            //
            this.ctrlClearResult.Name = "ctrlClearResult";
            this.ctrlClearResult.Size = new System.Drawing.Size(80, 32);
            this.ctrlClearResult.TabIndex = 4;
            this.ctrlClearResult.Text = "Clear";
            this.ctrlClearResult.UseVisualStyleBackColor = true;
            this.ctrlClearResult.Click += new System.EventHandler(this.ctrlClearResult_Click);
            //
            // speedLabel
            //
            this.speedLabel.AutoSize = true;
            this.speedLabel.Margin = new System.Windows.Forms.Padding(12, 11, 0, 0);
            this.speedLabel.Name = "speedLabel";
            this.speedLabel.TabIndex = 5;
            this.speedLabel.Text = "Speed";
            //
            // ctrlSpeed
            //
            this.ctrlSpeed.AutoSize = false;
            this.ctrlSpeed.Minimum = 1;
            this.ctrlSpeed.Maximum = 10;
            this.ctrlSpeed.Value = 5;
            this.ctrlSpeed.Name = "ctrlSpeed";
            this.ctrlSpeed.Size = new System.Drawing.Size(120, 32);
            this.ctrlSpeed.TabIndex = 6;
            this.ctrlSpeed.TickStyle = System.Windows.Forms.TickStyle.None;
            this.ctrlSpeed.ValueChanged += new System.EventHandler(this.ctrlSpeed_ValueChanged);
            //
            // ctrlClear
            //
            this.ctrlClear.ForeColor = System.Drawing.Color.Red;
            this.ctrlClear.Margin = new System.Windows.Forms.Padding(12, 3, 3, 3);
            this.ctrlClear.Name = "ctrlClear";
            this.ctrlClear.Size = new System.Drawing.Size(80, 32);
            this.ctrlClear.TabIndex = 7;
            this.ctrlClear.Text = "Reset all";
            this.ctrlClear.UseVisualStyleBackColor = true;
            this.ctrlClear.Click += new System.EventHandler(this.ctrlReset_Click);
            //
            // LoadBG
            //
            this.LoadBG.Name = "LoadBG";
            this.LoadBG.Size = new System.Drawing.Size(80, 32);
            this.LoadBG.TabIndex = 8;
            this.LoadBG.Text = "Load BG";
            this.LoadBG.UseVisualStyleBackColor = true;
            this.LoadBG.Click += new System.EventHandler(this.ctrlLoadBg_Click);
            //
            // infoPanel
            //
            this.infoPanel.AutoScroll = true;
            this.infoPanel.Controls.Add(this.lblAlgorithm);
            this.infoPanel.Controls.Add(this.lblDescription);
            this.infoPanel.Controls.Add(this.lblProgressTitle);
            this.infoPanel.Controls.Add(this.lblProgress);
            this.infoPanel.Controls.Add(this.lblLegendTitle);
            this.infoPanel.Controls.Add(this.legend);
            this.infoPanel.Dock = System.Windows.Forms.DockStyle.Right;
            this.infoPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.infoPanel.Name = "infoPanel";
            this.infoPanel.Padding = new System.Windows.Forms.Padding(8);
            this.infoPanel.Size = new System.Drawing.Size(250, 500);
            this.infoPanel.TabIndex = 2;
            this.infoPanel.WrapContents = false;
            //
            // lblAlgorithm
            //
            this.lblAlgorithm.AutoSize = true;
            this.lblAlgorithm.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblAlgorithm.MaximumSize = new System.Drawing.Size(225, 0);
            this.lblAlgorithm.Name = "lblAlgorithm";
            this.lblAlgorithm.TabIndex = 0;
            //
            // lblDescription
            //
            this.lblDescription.AutoSize = true;
            this.lblDescription.Margin = new System.Windows.Forms.Padding(3, 6, 3, 12);
            this.lblDescription.MaximumSize = new System.Drawing.Size(225, 0);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.TabIndex = 1;
            //
            // lblProgressTitle
            //
            this.lblProgressTitle.AutoSize = true;
            this.lblProgressTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblProgressTitle.Name = "lblProgressTitle";
            this.lblProgressTitle.TabIndex = 2;
            this.lblProgressTitle.Text = "Progress";
            //
            // lblProgress
            //
            this.lblProgress.AutoSize = true;
            this.lblProgress.Margin = new System.Windows.Forms.Padding(3, 3, 3, 12);
            this.lblProgress.MaximumSize = new System.Drawing.Size(225, 0);
            this.lblProgress.Name = "lblProgress";
            this.lblProgress.TabIndex = 3;
            this.lblProgress.Text = "Not started";
            //
            // lblLegendTitle
            //
            this.lblLegendTitle.AutoSize = true;
            this.lblLegendTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblLegendTitle.Name = "lblLegendTitle";
            this.lblLegendTitle.TabIndex = 4;
            this.lblLegendTitle.Text = "Legend";
            //
            // legend
            //
            this.legend.AutoSize = true;
            this.legend.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.legend.Name = "legend";
            this.legend.TabIndex = 5;
            this.legend.WrapContents = false;
            //
            // graphPanel1
            //
            this.graphPanel1.BackColor = System.Drawing.Color.White;
            this.graphPanel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.graphPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.graphPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.graphPanel1.Name = "graphPanel1";
            this.graphPanel1.TabIndex = 3;
            this.graphPanel1.GraphChanged += new System.EventHandler(this.graphPanel1_GraphChanged);
            //
            // statusStrip
            //
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel,
            this.ToMyGithub});
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.TabIndex = 4;
            //
            // statusLabel
            //
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Spring = true;
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // ToMyGithub
            //
            this.ToMyGithub.IsLink = true;
            this.ToMyGithub.Name = "ToMyGithub";
            this.ToMyGithub.Text = "MyGitHub ♥";
            this.ToMyGithub.Click += new System.EventHandler(this.ToMyGithub_Click);
            //
            // animationTimer
            //
            this.animationTimer.Tick += new System.EventHandler(this.animationTimer_Tick);
            //
            // PathFindingGraph
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1000, 640);
            // Docking is applied in reverse order of this list: status bar, title, toolbar, info panel, then the canvas fills the rest.
            this.Controls.Add(this.graphPanel1);
            this.Controls.Add(this.infoPanel);
            this.Controls.Add(this.toolbar);
            this.Controls.Add(this.Title);
            this.Controls.Add(this.statusStrip);
            this.MinimumSize = new System.Drawing.Size(800, 500);
            this.Name = "PathFindingGraph";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PathFinding Visualizer";
            this.toolbar.ResumeLayout(false);
            this.toolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ctrlSpeed)).EndInit();
            this.infoPanel.ResumeLayout(false);
            this.infoPanel.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label Title;
        private System.Windows.Forms.FlowLayoutPanel toolbar;
        private System.Windows.Forms.ComboBox ctrlLogic;
        private System.Windows.Forms.Button ctrlRun;
        private System.Windows.Forms.Button ctrlStep;
        private System.Windows.Forms.Button ctrlFinish;
        private System.Windows.Forms.Button ctrlClearResult;
        private System.Windows.Forms.Label speedLabel;
        private System.Windows.Forms.TrackBar ctrlSpeed;
        private System.Windows.Forms.Button ctrlClear;
        private System.Windows.Forms.Button LoadBG;
        private System.Windows.Forms.FlowLayoutPanel infoPanel;
        private System.Windows.Forms.Label lblAlgorithm;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblProgressTitle;
        private System.Windows.Forms.Label lblProgress;
        private System.Windows.Forms.Label lblLegendTitle;
        private System.Windows.Forms.FlowLayoutPanel legend;
        private CustomControls.GraphPanel graphPanel1;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel;
        private System.Windows.Forms.ToolStripStatusLabel ToMyGithub;
        private System.Windows.Forms.Timer animationTimer;
    }
}
