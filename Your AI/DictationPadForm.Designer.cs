namespace Your_AI
{
    partial class DictationPadForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DictationPadForm));
            this.RTB_Dictate = new System.Windows.Forms.RichTextBox();
            this.BTN_Dictate = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.CB_FastReading = new System.Windows.Forms.CheckBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openFileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveFileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.autoCorrectToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.runToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.automaticallyAsTextIsPastedToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.findAndReplaceToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.findToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.replaceToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.CB_Page = new System.Windows.Forms.ToolStripComboBox();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.CB_Delayer = new System.Windows.Forms.CheckBox();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // RTB_Dictate
            // 
            this.RTB_Dictate.AcceptsTab = true;
            this.RTB_Dictate.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.RTB_Dictate.AutoWordSelection = true;
            this.RTB_Dictate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.RTB_Dictate.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.RTB_Dictate.BulletIndent = 4;
            this.RTB_Dictate.EnableAutoDragDrop = true;
            this.RTB_Dictate.ForeColor = System.Drawing.Color.White;
            this.RTB_Dictate.Location = new System.Drawing.Point(12, 70);
            this.RTB_Dictate.Name = "RTB_Dictate";
            this.RTB_Dictate.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.RTB_Dictate.Size = new System.Drawing.Size(604, 346);
            this.RTB_Dictate.TabIndex = 0;
            this.RTB_Dictate.Text = "";
            this.RTB_Dictate.TextChanged += new System.EventHandler(this.RTB_Dictate_TextChanged);
            // 
            // BTN_Dictate
            // 
            this.BTN_Dictate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.BTN_Dictate.BackgroundImage = global::Your_AI.Properties.Resources.DictationPNG;
            this.BTN_Dictate.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.BTN_Dictate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_Dictate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.BTN_Dictate.Location = new System.Drawing.Point(460, 27);
            this.BTN_Dictate.Name = "BTN_Dictate";
            this.BTN_Dictate.Size = new System.Drawing.Size(75, 36);
            this.BTN_Dictate.TabIndex = 1;
            this.BTN_Dictate.UseVisualStyleBackColor = true;
            this.BTN_Dictate.Click += new System.EventHandler(this.BTN_Dictate_Click);
            // 
            // button1
            // 
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Red;
            this.button1.Location = new System.Drawing.Point(541, 27);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 36);
            this.button1.TabIndex = 2;
            this.button1.Text = "Stop";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.Button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 13.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(7, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(228, 25);
            this.label1.TabIndex = 3;
            this.label1.Text = "Input text and press dictate";
            // 
            // CB_FastReading
            // 
            this.CB_FastReading.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.CB_FastReading.AutoSize = true;
            this.CB_FastReading.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CB_FastReading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.CB_FastReading.Location = new System.Drawing.Point(361, 40);
            this.CB_FastReading.Name = "CB_FastReading";
            this.CB_FastReading.Size = new System.Drawing.Size(93, 17);
            this.CB_FastReading.TabIndex = 4;
            this.CB_FastReading.Text = "Fast Reading";
            this.CB_FastReading.UseVisualStyleBackColor = true;
            this.CB_FastReading.CheckedChanged += new System.EventHandler(this.CB_FastReading_CheckedChanged);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.autoCorrectToolStripMenuItem,
            this.findAndReplaceToolStripMenuItem,
            this.CB_Page});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(628, 27);
            this.menuStrip1.TabIndex = 5;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openFileToolStripMenuItem,
            this.saveFileToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 23);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // openFileToolStripMenuItem
            // 
            this.openFileToolStripMenuItem.Name = "openFileToolStripMenuItem";
            this.openFileToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
            this.openFileToolStripMenuItem.Text = "Open File";
            this.openFileToolStripMenuItem.Click += new System.EventHandler(this.OpenFileToolStripMenuItem_Click);
            // 
            // saveFileToolStripMenuItem
            // 
            this.saveFileToolStripMenuItem.Name = "saveFileToolStripMenuItem";
            this.saveFileToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
            this.saveFileToolStripMenuItem.Text = "Save File";
            // 
            // autoCorrectToolStripMenuItem
            // 
            this.autoCorrectToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.runToolStripMenuItem,
            this.automaticallyAsTextIsPastedToolStripMenuItem,
            this.toolStripSeparator1,
            this.toolStripMenuItem1});
            this.autoCorrectToolStripMenuItem.Name = "autoCorrectToolStripMenuItem";
            this.autoCorrectToolStripMenuItem.Size = new System.Drawing.Size(87, 23);
            this.autoCorrectToolStripMenuItem.Text = "Auto Correct";
            // 
            // runToolStripMenuItem
            // 
            this.runToolStripMenuItem.Name = "runToolStripMenuItem";
            this.runToolStripMenuItem.Size = new System.Drawing.Size(234, 22);
            this.runToolStripMenuItem.Text = "Run";
            this.runToolStripMenuItem.Click += new System.EventHandler(this.RunToolStripMenuItem_Click);
            // 
            // automaticallyAsTextIsPastedToolStripMenuItem
            // 
            this.automaticallyAsTextIsPastedToolStripMenuItem.Checked = true;
            this.automaticallyAsTextIsPastedToolStripMenuItem.CheckOnClick = true;
            this.automaticallyAsTextIsPastedToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.automaticallyAsTextIsPastedToolStripMenuItem.Name = "automaticallyAsTextIsPastedToolStripMenuItem";
            this.automaticallyAsTextIsPastedToolStripMenuItem.Size = new System.Drawing.Size(234, 22);
            this.automaticallyAsTextIsPastedToolStripMenuItem.Text = "Automatically as text is pasted";
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(231, 6);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(234, 22);
            this.toolStripMenuItem1.Text = "Auto correct word list";
            this.toolStripMenuItem1.Click += new System.EventHandler(this.ToolStripMenuItem1_Click);
            // 
            // findAndReplaceToolStripMenuItem
            // 
            this.findAndReplaceToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.findToolStripMenuItem,
            this.replaceToolStripMenuItem});
            this.findAndReplaceToolStripMenuItem.Name = "findAndReplaceToolStripMenuItem";
            this.findAndReplaceToolStripMenuItem.Size = new System.Drawing.Size(111, 23);
            this.findAndReplaceToolStripMenuItem.Text = "Find And Replace";
            // 
            // findToolStripMenuItem
            // 
            this.findToolStripMenuItem.Name = "findToolStripMenuItem";
            this.findToolStripMenuItem.Size = new System.Drawing.Size(115, 22);
            this.findToolStripMenuItem.Text = "Find";
            this.findToolStripMenuItem.Click += new System.EventHandler(this.FindToolStripMenuItem_Click);
            // 
            // replaceToolStripMenuItem
            // 
            this.replaceToolStripMenuItem.Name = "replaceToolStripMenuItem";
            this.replaceToolStripMenuItem.Size = new System.Drawing.Size(115, 22);
            this.replaceToolStripMenuItem.Text = "Replace";
            this.replaceToolStripMenuItem.Click += new System.EventHandler(this.ReplaceToolStripMenuItem_Click);
            // 
            // CB_Page
            // 
            this.CB_Page.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
            this.CB_Page.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.CB_Page.Enabled = false;
            this.CB_Page.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CB_Page.Name = "CB_Page";
            this.CB_Page.Size = new System.Drawing.Size(90, 23);
            this.CB_Page.TextChanged += new System.EventHandler(this.CB_Page_TextChanged);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            this.openFileDialog1.Filter = "\"PDF File|*.pdf|Text File|*.txt|All Files|*.*\"";
            this.openFileDialog1.Title = "Open File";
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Tick += new System.EventHandler(this.Timer1_Tick);
            // 
            // CB_Delayer
            // 
            this.CB_Delayer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.CB_Delayer.AutoSize = true;
            this.CB_Delayer.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CB_Delayer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.CB_Delayer.Location = new System.Drawing.Point(287, 39);
            this.CB_Delayer.Name = "CB_Delayer";
            this.CB_Delayer.Size = new System.Drawing.Size(68, 17);
            this.CB_Delayer.TabIndex = 6;
            this.CB_Delayer.Text = "De-layer";
            this.CB_Delayer.UseVisualStyleBackColor = true;
            // 
            // DictationPadForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.ClientSize = new System.Drawing.Size(628, 428);
            this.Controls.Add(this.CB_Delayer);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.BTN_Dictate);
            this.Controls.Add(this.CB_FastReading);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.RTB_Dictate);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MinimumSize = new System.Drawing.Size(644, 400);
            this.Name = "DictationPadForm";
            this.Text = "Dictation Pad";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.DictationPadForm_FormClosing);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RichTextBox RTB_Dictate;
        private System.Windows.Forms.Button BTN_Dictate;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox CB_FastReading;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openFileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveFileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem autoCorrectToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem runToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem findAndReplaceToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem findToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem replaceToolStripMenuItem;
        private System.Windows.Forms.ToolStripComboBox CB_Page;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.ToolStripMenuItem automaticallyAsTextIsPastedToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.CheckBox CB_Delayer;
    }
}