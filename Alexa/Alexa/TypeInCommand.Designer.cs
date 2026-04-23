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
            this.CB_Input = new System.Windows.Forms.ComboBox();
            this.BTN_Go = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // CB_Input
            // 
            this.CB_Input.AllowDrop = true;
            this.CB_Input.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.CB_Input.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.CB_Input.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.CB_Input.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CB_Input.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CB_Input.ForeColor = System.Drawing.Color.OrangeRed;
            this.CB_Input.ItemHeight = 25;
            this.CB_Input.Location = new System.Drawing.Point(0, 0);
            this.CB_Input.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.CB_Input.Name = "CB_Input";
            this.CB_Input.Size = new System.Drawing.Size(504, 33);
            this.CB_Input.TabIndex = 0;
            this.CB_Input.SelectedIndexChanged += new System.EventHandler(this.CB_Input_SelectedIndexChanged);
            this.CB_Input.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TypeInCommand_KeyDown);
            this.CB_Input.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.CB_Input_KeyPress);
            // 
            // BTN_Go
            // 
            this.BTN_Go.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_Go.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_Go.ForeColor = System.Drawing.Color.OrangeRed;
            this.BTN_Go.Location = new System.Drawing.Point(510, 0);
            this.BTN_Go.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.BTN_Go.Name = "BTN_Go";
            this.BTN_Go.Size = new System.Drawing.Size(89, 33);
            this.BTN_Go.TabIndex = 1;
            this.BTN_Go.Text = "Go";
            this.BTN_Go.UseVisualStyleBackColor = true;
            this.BTN_Go.Click += new System.EventHandler(this.BTN_Go_Click);
            // 
            // TypeInCommand
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.ClientSize = new System.Drawing.Size(600, 33);
            this.Controls.Add(this.BTN_Go);
            this.Controls.Add(this.CB_Input);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TypeInCommand";
            this.Opacity = 0.85D;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Type In Command";
            this.TopMost = true;
            this.TransparencyKey = System.Drawing.Color.Transparent;
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TypeInCommand_KeyDown);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox CB_Input;
        private System.Windows.Forms.Button BTN_Go;
    }
}