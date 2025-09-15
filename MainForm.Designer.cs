
namespace BitcoinLogAnalyzer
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
      menuStrip1 = new MenuStrip();
      loadFileToolStripMenuItem = new ToolStripMenuItem();
      saveSyncTimesToolStripMenuItem = new ToolStripMenuItem();
      openFileDialog1 = new OpenFileDialog();
      textBox1 = new TextBox();
      saveFileDialog1 = new SaveFileDialog();
      menuStrip1.SuspendLayout();
      SuspendLayout();
      // 
      // menuStrip1
      // 
      menuStrip1.Items.AddRange(new ToolStripItem[] { loadFileToolStripMenuItem, saveSyncTimesToolStripMenuItem });
      menuStrip1.Location = new Point(0, 0);
      menuStrip1.Name = "menuStrip1";
      menuStrip1.Size = new Size(800, 24);
      menuStrip1.TabIndex = 0;
      menuStrip1.Text = "menuStrip1";
      // 
      // loadFileToolStripMenuItem
      // 
      loadFileToolStripMenuItem.Name = "loadFileToolStripMenuItem";
      loadFileToolStripMenuItem.Size = new Size(73, 20);
      loadFileToolStripMenuItem.Text = "Load file...";
      loadFileToolStripMenuItem.Click += loadFileToolStripMenuItem_Click;
      // 
      // saveSyncTimesToolStripMenuItem
      // 
      saveSyncTimesToolStripMenuItem.Name = "saveSyncTimesToolStripMenuItem";
      saveSyncTimesToolStripMenuItem.Size = new Size(111, 20);
      saveSyncTimesToolStripMenuItem.Text = "Save sync times...";
      saveSyncTimesToolStripMenuItem.Click += saveSyncTimesToolStripMenuItem_Click;
      // 
      // openFileDialog1
      // 
      openFileDialog1.FileName = "openFileDialog1";
      // 
      // textBox1
      // 
      textBox1.Dock = DockStyle.Fill;
      textBox1.Location = new Point(0, 24);
      textBox1.Multiline = true;
      textBox1.Name = "textBox1";
      textBox1.ReadOnly = true;
      textBox1.ScrollBars = ScrollBars.Both;
      textBox1.Size = new Size(800, 426);
      textBox1.TabIndex = 1;
      // 
      // MainForm
      // 
      AutoScaleDimensions = new SizeF(7F, 15F);
      AutoScaleMode = AutoScaleMode.Font;
      ClientSize = new Size(800, 450);
      Controls.Add(textBox1);
      Controls.Add(menuStrip1);
      MainMenuStrip = menuStrip1;
      Name = "MainForm";
      Text = "Bitcoin log analyzer";
      menuStrip1.ResumeLayout(false);
      menuStrip1.PerformLayout();
      ResumeLayout(false);
      PerformLayout();
    }
    #endregion

    private MenuStrip menuStrip1;
    private ToolStripMenuItem loadFileToolStripMenuItem;
    private OpenFileDialog openFileDialog1;
    private TextBox textBox1;
    private ToolStripMenuItem saveSyncTimesToolStripMenuItem;
    private SaveFileDialog saveFileDialog1;
  }
}
