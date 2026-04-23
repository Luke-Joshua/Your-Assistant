namespace Your_AI
{
    partial class EIS_Editor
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EIS_Editor));
            this.PB_Logo = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.BTN_Open = new System.Windows.Forms.Button();
            this.BTN_Save = new System.Windows.Forms.Button();
            this.BTN_Run = new System.Windows.Forms.Button();
            this.TB_Code = new System.Windows.Forms.TextBox();
            this.LL_Documentation = new System.Windows.Forms.LinkLabel();
            this.LL_Variables = new System.Windows.Forms.LinkLabel();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.P_FullPanel = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.PB_Logo)).BeginInit();
            this.P_FullPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // PB_Logo
            // 
            this.PB_Logo.Image = global::Your_AI.Properties.Resources.icons8_code_file_96;
            this.PB_Logo.Location = new System.Drawing.Point(3, 3);
            this.PB_Logo.Name = "PB_Logo";
            this.PB_Logo.Size = new System.Drawing.Size(73, 79);
            this.PB_Logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PB_Logo.TabIndex = 1;
            this.PB_Logo.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(81, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(330, 37);
            this.label1.TabIndex = 2;
            this.label1.Text = "Easy Interface Script Editor";
            // 
            // BTN_Open
            // 
            this.BTN_Open.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_Open.Location = new System.Drawing.Point(88, 49);
            this.BTN_Open.Name = "BTN_Open";
            this.BTN_Open.Size = new System.Drawing.Size(75, 30);
            this.BTN_Open.TabIndex = 3;
            this.BTN_Open.Text = "Open";
            this.BTN_Open.UseVisualStyleBackColor = true;
            this.BTN_Open.Click += new System.EventHandler(this.BTN_Open_Click);
            // 
            // BTN_Save
            // 
            this.BTN_Save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_Save.Location = new System.Drawing.Point(250, 49);
            this.BTN_Save.Name = "BTN_Save";
            this.BTN_Save.Size = new System.Drawing.Size(75, 30);
            this.BTN_Save.TabIndex = 4;
            this.BTN_Save.Text = "Save";
            this.BTN_Save.UseVisualStyleBackColor = true;
            this.BTN_Save.Click += new System.EventHandler(this.BTN_Save_Click);
            // 
            // BTN_Run
            // 
            this.BTN_Run.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_Run.Location = new System.Drawing.Point(169, 49);
            this.BTN_Run.Name = "BTN_Run";
            this.BTN_Run.Size = new System.Drawing.Size(75, 30);
            this.BTN_Run.TabIndex = 5;
            this.BTN_Run.Text = "Run";
            this.BTN_Run.UseVisualStyleBackColor = true;
            this.BTN_Run.Click += new System.EventHandler(this.BTN_Run_Click);
            // 
            // TB_Code
            // 
            this.TB_Code.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.TB_Code.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TB_Code.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.TB_Code.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(252)))));
            this.TB_Code.Location = new System.Drawing.Point(0, 88);
            this.TB_Code.Multiline = true;
            this.TB_Code.Name = "TB_Code";
            this.TB_Code.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.TB_Code.Size = new System.Drawing.Size(694, 339);
            this.TB_Code.TabIndex = 6;
            this.TB_Code.TextChanged += new System.EventHandler(this.TB_Code_TextChanged);
            // 
            // LL_Documentation
            // 
            this.LL_Documentation.AutoSize = true;
            this.LL_Documentation.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.LL_Documentation.Location = new System.Drawing.Point(406, 54);
            this.LL_Documentation.Name = "LL_Documentation";
            this.LL_Documentation.Size = new System.Drawing.Size(112, 20);
            this.LL_Documentation.TabIndex = 7;
            this.LL_Documentation.TabStop = true;
            this.LL_Documentation.Text = "Documentation";
            this.LL_Documentation.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.LL_Documentation_LinkClicked);
            // 
            // LL_Variables
            // 
            this.LL_Variables.AutoSize = true;
            this.LL_Variables.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.LL_Variables.Location = new System.Drawing.Point(331, 54);
            this.LL_Variables.Name = "LL_Variables";
            this.LL_Variables.Size = new System.Drawing.Size(69, 20);
            this.LL_Variables.TabIndex = 8;
            this.LL_Variables.TabStop = true;
            this.LL_Variables.Text = "Variables";
            this.LL_Variables.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.LL_Variables_LinkClicked);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.Filter = "Easy Interface Script|*.eis|All Files|*.*";
            this.openFileDialog1.Title = "Open Easy Interface Script";
            // 
            // saveFileDialog1
            // 
            this.saveFileDialog1.FileName = "NewInterface.eis";
            this.saveFileDialog1.Filter = "Easy Interface Script|*.eis|All Files|*.*";
            this.saveFileDialog1.Title = "Save Easy Interface Script";
            // 
            // P_FullPanel
            // 
            this.P_FullPanel.Controls.Add(this.PB_Logo);
            this.P_FullPanel.Controls.Add(this.TB_Code);
            this.P_FullPanel.Controls.Add(this.LL_Variables);
            this.P_FullPanel.Controls.Add(this.label1);
            this.P_FullPanel.Controls.Add(this.LL_Documentation);
            this.P_FullPanel.Controls.Add(this.BTN_Open);
            this.P_FullPanel.Controls.Add(this.BTN_Save);
            this.P_FullPanel.Controls.Add(this.BTN_Run);
            this.P_FullPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.P_FullPanel.Location = new System.Drawing.Point(0, 0);
            this.P_FullPanel.Name = "P_FullPanel";
            this.P_FullPanel.Size = new System.Drawing.Size(694, 427);
            this.P_FullPanel.TabIndex = 9;
            // 
            // EIS_Editor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.ClientSize = new System.Drawing.Size(694, 427);
            this.Controls.Add(this.P_FullPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.White;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "EIS_Editor";
            this.Text = "Easy Interface Script Editor";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.EIS_Editor_FormClosing);
            this.ResizeEnd += new System.EventHandler(this.EIS_Editor_ResizeEnd);
            ((System.ComponentModel.ISupportInitialize)(this.PB_Logo)).EndInit();
            this.P_FullPanel.ResumeLayout(false);
            this.P_FullPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.PictureBox PB_Logo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button BTN_Open;
        private System.Windows.Forms.Button BTN_Save;
        private System.Windows.Forms.Button BTN_Run;
        private System.Windows.Forms.TextBox TB_Code;
        private System.Windows.Forms.LinkLabel LL_Documentation;
        private System.Windows.Forms.LinkLabel LL_Variables;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.Panel P_FullPanel;
    }
}