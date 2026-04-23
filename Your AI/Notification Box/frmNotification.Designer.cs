namespace Your_AI
{
    partial class Form_Notification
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_Notification));
            this.L_Title = new System.Windows.Forms.Label();
            this.BTN_Close = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.PB_Icon = new System.Windows.Forms.Button();
            this.L_Message = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // L_Title
            // 
            this.L_Title.AutoEllipsis = true;
            this.L_Title.BackColor = System.Drawing.Color.Transparent;
            this.L_Title.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.L_Title.ForeColor = System.Drawing.Color.White;
            this.L_Title.Location = new System.Drawing.Point(118, 7);
            this.L_Title.Margin = new System.Windows.Forms.Padding(0);
            this.L_Title.MaximumSize = new System.Drawing.Size(262, 45);
            this.L_Title.Name = "L_Title";
            this.L_Title.Size = new System.Drawing.Size(262, 27);
            this.L_Title.TabIndex = 8;
            this.L_Title.UseCompatibleTextRendering = true;
            this.L_Title.Click += new System.EventHandler(this.L_Title_Click);
            // 
            // BTN_Close
            // 
            this.BTN_Close.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_Close.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_Close.ForeColor = System.Drawing.Color.Red;
            this.BTN_Close.Location = new System.Drawing.Point(383, 7);
            this.BTN_Close.Name = "BTN_Close";
            this.BTN_Close.Size = new System.Drawing.Size(24, 24);
            this.BTN_Close.TabIndex = 11;
            this.BTN_Close.Text = "X";
            this.BTN_Close.UseVisualStyleBackColor = true;
            this.BTN_Close.Click += new System.EventHandler(this.BTN_Close_Click);
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.Timer1_Tick);
            // 
            // PB_Icon
            // 
            this.PB_Icon.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.PB_Icon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.PB_Icon.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("PB_Icon.BackgroundImage")));
            this.PB_Icon.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.PB_Icon.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.PB_Icon.FlatAppearance.BorderSize = 0;
            this.PB_Icon.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.PB_Icon.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.PB_Icon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.PB_Icon.Font = new System.Drawing.Font("Segoe UI Symbol", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PB_Icon.ForeColor = System.Drawing.Color.Red;
            this.PB_Icon.Location = new System.Drawing.Point(9, 11);
            this.PB_Icon.Margin = new System.Windows.Forms.Padding(0);
            this.PB_Icon.Name = "PB_Icon";
            this.PB_Icon.Size = new System.Drawing.Size(106, 110);
            this.PB_Icon.TabIndex = 9;
            this.PB_Icon.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.PB_Icon.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.PB_Icon.UseMnemonic = false;
            this.PB_Icon.UseVisualStyleBackColor = false;
            this.PB_Icon.Click += new System.EventHandler(this.PB_Icon_Click);
            // 
            // L_Message
            // 
            this.L_Message.AutoEllipsis = true;
            this.L_Message.BackColor = System.Drawing.Color.Transparent;
            this.L_Message.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.L_Message.ForeColor = System.Drawing.Color.White;
            this.L_Message.Location = new System.Drawing.Point(118, 37);
            this.L_Message.Margin = new System.Windows.Forms.Padding(0);
            this.L_Message.MaximumSize = new System.Drawing.Size(289, 100);
            this.L_Message.Name = "L_Message";
            this.L_Message.Size = new System.Drawing.Size(289, 84);
            this.L_Message.TabIndex = 12;
            this.L_Message.UseCompatibleTextRendering = true;
            this.L_Message.Click += new System.EventHandler(this.L_Message_Click);
            // 
            // Form_Notification
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.ClientSize = new System.Drawing.Size(419, 130);
            this.Controls.Add(this.L_Message);
            this.Controls.Add(this.BTN_Close);
            this.Controls.Add(this.PB_Icon);
            this.Controls.Add(this.L_Title);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Form_Notification";
            this.Opacity = 0.65D;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Notifiction";
            this.TopMost = true;
            this.TransparencyKey = System.Drawing.SystemColors.ActiveCaption;
            this.Click += new System.EventHandler(this.FrmNotification_Click);
            this.ResumeLayout(false);

        }

        #endregion
        public System.Windows.Forms.Button PB_Icon;
        public System.Windows.Forms.Label L_Title;
        private System.Windows.Forms.Button BTN_Close;
        private System.Windows.Forms.Timer timer1;
        public System.Windows.Forms.Label L_Message;
    }
}