namespace Your_AI
{
    partial class SmallUI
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
            this.circleUI1 = new Your_AI.CircleUI();
            this.SuspendLayout();
            // 
            // circleUI1
            // 
            this.circleUI1.CoreBrushAngle = -90F;
            this.circleUI1.CoreColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.circleUI1.CoreColor2 = System.Drawing.Color.Red;
            this.circleUI1.CoreSize = 130;
            this.circleUI1.ExtraFont = new System.Drawing.Font("Segoe UI", 11F);
            this.circleUI1.ExtraFontColor = System.Drawing.Color.LightGray;
            this.circleUI1.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.circleUI1.ForeColor = System.Drawing.Color.Cyan;
            this.circleUI1.LineThickness = 15;
            this.circleUI1.Location = new System.Drawing.Point(100, 100);
            this.circleUI1.MinimumSize = new System.Drawing.Size(30, 30);
            this.circleUI1.Name = "circleUI1";
            this.circleUI1.ProgressColor1 = System.Drawing.Color.OrangeRed;
            this.circleUI1.ProgressColor2 = System.Drawing.Color.OrangeRed;
            this.circleUI1.SectorCount = 5;
            this.circleUI1.Size = new System.Drawing.Size(300, 300);
            this.circleUI1.StartAngle = -90;
            this.circleUI1.TabIndex = 0;
            this.circleUI1.Text = "•";
            this.circleUI1.TextBottom = "Bottoms";
            this.circleUI1.TextTop = "Up";
            this.circleUI1.Value = 96;
            // 
            // SmallUI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.ClientSize = new System.Drawing.Size(428, 426);
            this.Controls.Add(this.circleUI1);
            this.Name = "SmallUI";
            this.Text = "SmallUI";
            this.TransparencyKey = System.Drawing.Color.Black;
            this.Load += new System.EventHandler(this.SmallUI_Load);
            this.ResumeLayout(false);

        }

        private CircleUI circleUI1;

        #endregion

        //private CircleUI PB_1;
    }
}