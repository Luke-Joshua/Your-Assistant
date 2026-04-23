namespace Your_AI
{
    public partial class Form2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.CTM_F1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.disableAllAudioInputToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.typeInCommandsDoubleClickToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.Timer_Forms = new System.Windows.Forms.Timer(this.components);
            this.PB_1 = new Your_AI.CircleUI();
            this.PB_11 = new Your_AI.CircleUI();
            this.CTM_F1.SuspendLayout();
            this.SuspendLayout();
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Tick += new System.EventHandler(this.Timer1_tick);
            // 
            // CTM_F1
            // 
            this.CTM_F1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.CTM_F1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.disableAllAudioInputToolStripMenuItem,
            this.typeInCommandsDoubleClickToolStripMenuItem});
            this.CTM_F1.Name = "CTM_F1";
            this.CTM_F1.ShowImageMargin = false;
            this.CTM_F1.Size = new System.Drawing.Size(230, 48);
            this.CTM_F1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.CTM_F1_ItemClicked);
            // 
            // disableAllAudioInputToolStripMenuItem
            // 
            this.disableAllAudioInputToolStripMenuItem.ForeColor = System.Drawing.Color.OrangeRed;
            this.disableAllAudioInputToolStripMenuItem.Name = "disableAllAudioInputToolStripMenuItem";
            this.disableAllAudioInputToolStripMenuItem.Size = new System.Drawing.Size(229, 22);
            this.disableAllAudioInputToolStripMenuItem.Text = "Disable All Audio Input";
            // 
            // typeInCommandsDoubleClickToolStripMenuItem
            // 
            this.typeInCommandsDoubleClickToolStripMenuItem.ForeColor = System.Drawing.Color.OrangeRed;
            this.typeInCommandsDoubleClickToolStripMenuItem.Name = "typeInCommandsDoubleClickToolStripMenuItem";
            this.typeInCommandsDoubleClickToolStripMenuItem.Size = new System.Drawing.Size(229, 22);
            this.typeInCommandsDoubleClickToolStripMenuItem.Text = "Type In Commands (Double Click)";
            // 
            // Timer_Forms
            // 
            this.Timer_Forms.Enabled = true;
            this.Timer_Forms.Interval = 600;
            this.Timer_Forms.Tick += new System.EventHandler(this.Timer_Forms_Tick);
            // 
            // PB_1
            // 
            this.PB_1.CoreBrushAngle = 270F;
            this.PB_1.CoreClickHandler = null;
            this.PB_1.CoreColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.PB_1.CoreColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.PB_1.CoreSize = 164;
            this.PB_1.ExtraFont = new System.Drawing.Font("Segoe UI", 9F);
            this.PB_1.ExtraFontColor = System.Drawing.Color.LightGray;
            this.PB_1.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.PB_1.LineThickness = 20;
            this.PB_1.Location = new System.Drawing.Point(12, 12);
            this.PB_1.MinimumSize = new System.Drawing.Size(100, 100);
            this.PB_1.Name = "PB_1";
            this.PB_1.ProgressColor1 = System.Drawing.Color.OrangeRed;
            this.PB_1.ProgressColor2 = System.Drawing.Color.OrangeRed;
            this.PB_1.SectorCount = 0;
            this.PB_1.Size = new System.Drawing.Size(336, 336);
            this.PB_1.StartAngle = 0;
            this.PB_1.TabIndex = 1;
            this.PB_1.TextBottom = "Initializing";
            this.PB_1.TextTop = "";
            this.PB_1.UseHighQualityRendering = false;
            this.PB_1.Value = 100;
            // 
            // PB_11
            // 
            this.PB_11.AccessibleName = "PB_1";
            this.PB_11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.PB_11.CoreBrushAngle = 270F;
            this.PB_11.CoreClickHandler = null;
            this.PB_11.CoreColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.PB_11.CoreColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.PB_11.CoreSize = 164;
            this.PB_11.ExtraFont = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PB_11.ExtraFontColor = System.Drawing.Color.LightGray;
            this.PB_11.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PB_11.LineThickness = 20;
            this.PB_11.Location = new System.Drawing.Point(144, 12);
            this.PB_11.MinimumSize = new System.Drawing.Size(100, 100);
            this.PB_11.Name = "PB_11";
            this.PB_11.ProgressColor1 = System.Drawing.Color.OrangeRed;
            this.PB_11.ProgressColor2 = System.Drawing.Color.OrangeRed;
            this.PB_11.SectorCount = 0;
            this.PB_11.Size = new System.Drawing.Size(336, 336);
            this.PB_11.StartAngle = 0;
            this.PB_11.TabIndex = 1;
            this.PB_11.TextBottom = "Inititiating";
            this.PB_11.TextTop = "";
            this.PB_11.UseHighQualityRendering = false;
            this.PB_11.Value = 100;
            this.PB_11.DoubleClick += new System.EventHandler(this.PB_1_DoubleClick);
            this.PB_11.MouseEnter += new System.EventHandler(this.PB_1_MouseEnter);
            this.PB_11.MouseLeave += new System.EventHandler(this.PB_1_MouseLeave);
            this.PB_11.MouseHover += new System.EventHandler(this.PB_1_MouseHover);
            // 
            // Form2
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.ClientSize = new System.Drawing.Size(361, 360);
            this.ControlBox = false;
            this.Controls.Add(this.PB_1);
            this.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "Form2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Your Personal Assistant";
            this.TransparencyKey = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.CTM_F1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private CircleUI PB_11;
        private System.Windows.Forms.Timer Timer_Forms;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.ToolStripMenuItem disableAllAudioInputToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem typeInCommandsDoubleClickToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip CTM_F1;
        private CircleUI PB_1;
    }
}