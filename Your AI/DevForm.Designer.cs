namespace Your_AI
{
    partial class DevForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DevForm));
            this.TB_Output = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.TB_Dialog = new System.Windows.Forms.TextBox();
            this.TB_CommandInput = new System.Windows.Forms.TextBox();
            this.Timer1 = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // TB_Output
            // 
            this.TB_Output.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(81)))), ((int)(((byte)(81)))), ((int)(((byte)(81)))));
            this.TB_Output.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.TB_Output.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TB_Output.ForeColor = System.Drawing.Color.White;
            this.TB_Output.Location = new System.Drawing.Point(0, 0);
            this.TB_Output.Multiline = true;
            this.TB_Output.Name = "TB_Output";
            this.TB_Output.ReadOnly = true;
            this.TB_Output.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.TB_Output.Size = new System.Drawing.Size(575, 383);
            this.TB_Output.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(581, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(93, 20);
            this.label1.TabIndex = 1;
            this.label1.Text = "Dialog Panel";
            // 
            // TB_Dialog
            // 
            this.TB_Dialog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(81)))), ((int)(((byte)(81)))), ((int)(((byte)(81)))));
            this.TB_Dialog.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.TB_Dialog.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TB_Dialog.ForeColor = System.Drawing.Color.White;
            this.TB_Dialog.Location = new System.Drawing.Point(581, 23);
            this.TB_Dialog.Multiline = true;
            this.TB_Dialog.Name = "TB_Dialog";
            this.TB_Dialog.ReadOnly = true;
            this.TB_Dialog.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.TB_Dialog.Size = new System.Drawing.Size(253, 360);
            this.TB_Dialog.TabIndex = 2;
            // 
            // TB_CommandInput
            // 
            this.TB_CommandInput.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.TB_CommandInput.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.TB_CommandInput.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TB_CommandInput.ForeColor = System.Drawing.SystemColors.Info;
            this.TB_CommandInput.Location = new System.Drawing.Point(0, 389);
            this.TB_CommandInput.Multiline = true;
            this.TB_CommandInput.Name = "TB_CommandInput";
            this.TB_CommandInput.Size = new System.Drawing.Size(834, 28);
            this.TB_CommandInput.TabIndex = 3;
            this.TB_CommandInput.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TB_CommandInput_KeyDown);
            // 
            // Timer1
            // 
            this.Timer1.Enabled = true;
            this.Timer1.Interval = 300;
            this.Timer1.Tick += new System.EventHandler(this.Timer1_Tick);
            // 
            // DevForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.WindowFrame;
            this.ClientSize = new System.Drawing.Size(834, 415);
            this.Controls.Add(this.TB_CommandInput);
            this.Controls.Add(this.TB_Dialog);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.TB_Output);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.Silver;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "DevForm";
            this.Text = "Development Tools";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox TB_Output;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox TB_Dialog;
        private System.Windows.Forms.TextBox TB_CommandInput;
        private System.Windows.Forms.Timer Timer1;
    }
}