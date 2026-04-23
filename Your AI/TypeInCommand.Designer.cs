namespace Your_AI
{
    partial class TypeInCommand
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TypeInCommand));
            this.TB_Command = new System.Windows.Forms.TextBox();
            this.LB_Suggestions = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // TB_Command
            // 
            this.TB_Command.AcceptsTab = true;
            this.TB_Command.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.TB_Command.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.TB_Command.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.TB_Command.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.TB_Command.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TB_Command.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.TB_Command.ForeColor = System.Drawing.Color.OrangeRed;
            this.TB_Command.Location = new System.Drawing.Point(1, 1);
            this.TB_Command.Margin = new System.Windows.Forms.Padding(0);
            this.TB_Command.Multiline = true;
            this.TB_Command.Name = "TB_Command";
            this.TB_Command.Size = new System.Drawing.Size(465, 32);
            this.TB_Command.TabIndex = 2;
            this.TB_Command.TextChanged += new System.EventHandler(this.TB_Command_TextChanged);
            // 
            // LB_Suggestions
            // 
            this.LB_Suggestions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.LB_Suggestions.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.LB_Suggestions.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.LB_Suggestions.ForeColor = System.Drawing.Color.OrangeRed;
            this.LB_Suggestions.FormattingEnabled = true;
            this.LB_Suggestions.ItemHeight = 28;
            this.LB_Suggestions.Location = new System.Drawing.Point(1, 33);
            this.LB_Suggestions.Margin = new System.Windows.Forms.Padding(0);
            this.LB_Suggestions.Name = "LB_Suggestions";
            this.LB_Suggestions.Size = new System.Drawing.Size(465, 112);
            this.LB_Suggestions.TabIndex = 4;
            this.LB_Suggestions.TabStop = false;
            this.LB_Suggestions.SelectedIndexChanged += new System.EventHandler(this.LB_Suggestions_SelectedIndexChanged);
            // 
            // TypeInCommand
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.ClientSize = new System.Drawing.Size(467, 145);
            this.Controls.Add(this.LB_Suggestions);
            this.Controls.Add(this.TB_Command);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TypeInCommand";
            this.Opacity = 0.85D;
            this.Padding = new System.Windows.Forms.Padding(1);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Type In Command And Press Enter";
            this.TopMost = true;
            this.TransparencyKey = System.Drawing.Color.Transparent;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox TB_Command;
        private System.Windows.Forms.ListBox LB_Suggestions;
    }
}