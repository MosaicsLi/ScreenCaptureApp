
using System.Windows.Forms;

namespace ScreenCaptureApp
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnStartCapture = new Button();
            btnStopCapture = new Button();
            btnAddRegion = new Button();
            RegionPanel = new Panel();
            ButtonPanel = new Panel();
            btnShowAllRegion = new Button();
            tableLayoutPanel = new TableLayoutPanel();
            btnCloseAllRegion = new Button();
            ButtonPanel.SuspendLayout();
            tableLayoutPanel.SuspendLayout();
            SuspendLayout();
            // 
            // btnStartCapture
            // 
            btnStartCapture.Location = new Point(4, 44);
            btnStartCapture.Margin = new Padding(4, 3, 4, 3);
            btnStartCapture.Name = "btnStartCapture";
            btnStartCapture.Size = new Size(140, 35);
            btnStartCapture.TabIndex = 0;
            btnStartCapture.Text = "Start Capture";
            btnStartCapture.UseVisualStyleBackColor = true;
            btnStartCapture.Click += btnStartCapture_Click;
            // 
            // btnStopCapture
            // 
            btnStopCapture.Location = new Point(4, 85);
            btnStopCapture.Margin = new Padding(4, 3, 4, 3);
            btnStopCapture.Name = "btnStopCapture";
            btnStopCapture.Size = new Size(140, 35);
            btnStopCapture.TabIndex = 1;
            btnStopCapture.Text = "Stop Capture";
            btnStopCapture.UseVisualStyleBackColor = true;
            btnStopCapture.Click += btnStopCapture_Click;
            // 
            // btnAddRegion
            // 
            btnAddRegion.Location = new Point(4, 3);
            btnAddRegion.Margin = new Padding(4, 3, 4, 3);
            btnAddRegion.Name = "btnAddRegion";
            btnAddRegion.Size = new Size(140, 35);
            btnAddRegion.TabIndex = 2;
            btnAddRegion.Text = "AddRegion";
            btnAddRegion.UseVisualStyleBackColor = true;
            btnAddRegion.Click += btnAddRegion_Click;
            // 
            // RegionPanel
            // 
            RegionPanel.AutoScroll = true;
            RegionPanel.AutoSize = true;
            RegionPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            RegionPanel.BorderStyle = BorderStyle.FixedSingle;
            RegionPanel.Dock = DockStyle.Fill;
            RegionPanel.Location = new Point(213, 3);
            RegionPanel.Name = "RegionPanel";
            RegionPanel.Size = new Size(484, 435);
            RegionPanel.TabIndex = 3;
            // 
            // ButtonPanel
            // 
            ButtonPanel.AutoSize = true;
            ButtonPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ButtonPanel.Controls.Add(btnCloseAllRegion);
            ButtonPanel.Controls.Add(btnShowAllRegion);
            ButtonPanel.Controls.Add(btnAddRegion);
            ButtonPanel.Controls.Add(btnStartCapture);
            ButtonPanel.Controls.Add(btnStopCapture);
            ButtonPanel.Dock = DockStyle.Fill;
            ButtonPanel.Location = new Point(3, 3);
            ButtonPanel.Name = "ButtonPanel";
            ButtonPanel.Size = new Size(204, 435);
            ButtonPanel.TabIndex = 4;
            // 
            // btnShowAllRegion
            // 
            btnShowAllRegion.Location = new Point(4, 126);
            btnShowAllRegion.Margin = new Padding(4, 3, 4, 3);
            btnShowAllRegion.Name = "btnShowAllRegion";
            btnShowAllRegion.Size = new Size(140, 32);
            btnShowAllRegion.TabIndex = 3;
            btnShowAllRegion.Text = "ShowAllRegion";
            btnShowAllRegion.UseVisualStyleBackColor = true;
            btnShowAllRegion.Click += btnShowAllRegion_Click;
            // 
            // tableLayoutPanel
            // 
            tableLayoutPanel.ColumnCount = 2;
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            tableLayoutPanel.Controls.Add(RegionPanel, 1, 0);
            tableLayoutPanel.Controls.Add(ButtonPanel, 0, 0);
            tableLayoutPanel.Dock = DockStyle.Fill;
            tableLayoutPanel.Location = new Point(0, 0);
            tableLayoutPanel.Name = "tableLayoutPanel";
            tableLayoutPanel.RowCount = 1;
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel.Size = new Size(700, 441);
            tableLayoutPanel.TabIndex = 5;
            // 
            // btnCloseAllRegion
            // 
            btnCloseAllRegion.Location = new Point(4, 164);
            btnCloseAllRegion.Margin = new Padding(4, 3, 4, 3);
            btnCloseAllRegion.Name = "btnCloseAllRegion";
            btnCloseAllRegion.Size = new Size(140, 32);
            btnCloseAllRegion.TabIndex = 4;
            btnCloseAllRegion.Text = "CloseAllRegion";
            btnCloseAllRegion.UseVisualStyleBackColor = true;
            btnCloseAllRegion.Click += btnCloseAllRegion_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(700, 441);
            Controls.Add(tableLayoutPanel);
            Margin = new Padding(4, 3, 4, 3);
            Name = "MainForm";
            Text = "Screen Capture App";
            FormClosing += MainForm_FormClosing;
            Load += MainForm_Load;
            ButtonPanel.ResumeLayout(false);
            tableLayoutPanel.ResumeLayout(false);
            tableLayoutPanel.PerformLayout();
            ResumeLayout(false);
        }

        private Button btnStartCapture;
        private Button btnStopCapture;
        private Button btnAddRegion;

        #endregion

        private Panel RegionPanel;
        private Panel ButtonPanel;
        private TableLayoutPanel tableLayoutPanel;
        private Button btnShowAllRegion;
        private Button btnCloseAllRegion;
    }
}
