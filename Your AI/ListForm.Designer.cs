namespace Your_AI
{
    partial class ListForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ListForm));
            this.P_FullPanel = new System.Windows.Forms.Panel();
            this.L_Caption = new System.Windows.Forms.Label();
            this.iTalk_Icon_Tick1 = new Your_AI.iTalk_Icon_Tick();
            this.BTN_Settings = new System.Windows.Forms.Button();
            this.DGV_L = new System.Windows.Forms.DataGridView();
            this.L_Title = new System.Windows.Forms.Label();
            this.P_FullPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_L)).BeginInit();
            this.SuspendLayout();
            // 
            // P_FullPanel
            // 
            this.P_FullPanel.Controls.Add(this.L_Caption);
            this.P_FullPanel.Controls.Add(this.iTalk_Icon_Tick1);
            this.P_FullPanel.Controls.Add(this.BTN_Settings);
            this.P_FullPanel.Controls.Add(this.DGV_L);
            this.P_FullPanel.Controls.Add(this.L_Title);
            this.P_FullPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.P_FullPanel.Location = new System.Drawing.Point(0, 0);
            this.P_FullPanel.Name = "P_FullPanel";
            this.P_FullPanel.Size = new System.Drawing.Size(443, 490);
            this.P_FullPanel.TabIndex = 0;
            // 
            // L_Caption
            // 
            this.L_Caption.AutoSize = true;
            this.L_Caption.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.L_Caption.ForeColor = System.Drawing.Color.White;
            this.L_Caption.Location = new System.Drawing.Point(9, 36);
            this.L_Caption.Name = "L_Caption";
            this.L_Caption.Size = new System.Drawing.Size(0, 13);
            this.L_Caption.TabIndex = 7;
            // 
            // iTalk_Icon_Tick1
            // 
            this.iTalk_Icon_Tick1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.iTalk_Icon_Tick1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.iTalk_Icon_Tick1.ForeColor = System.Drawing.Color.LawnGreen;
            this.iTalk_Icon_Tick1.Location = new System.Drawing.Point(369, 9);
            this.iTalk_Icon_Tick1.Name = "iTalk_Icon_Tick1";
            this.iTalk_Icon_Tick1.Size = new System.Drawing.Size(32, 32);
            this.iTalk_Icon_Tick1.TabIndex = 6;
            this.iTalk_Icon_Tick1.Text = "Done";
            this.iTalk_Icon_Tick1.Click += new System.EventHandler(this.ITalk_Icon_Tick1_Click);
            // 
            // BTN_Settings
            // 
            this.BTN_Settings.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.BTN_Settings.BackgroundImage = global::Your_AI.Properties.Resources.SettingsPNG;
            this.BTN_Settings.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BTN_Settings.FlatAppearance.BorderSize = 0;
            this.BTN_Settings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_Settings.ForeColor = System.Drawing.Color.OrangeRed;
            this.BTN_Settings.Location = new System.Drawing.Point(407, 9);
            this.BTN_Settings.Name = "BTN_Settings";
            this.BTN_Settings.Size = new System.Drawing.Size(32, 32);
            this.BTN_Settings.TabIndex = 5;
            this.BTN_Settings.UseVisualStyleBackColor = true;
            // 
            // DGV_L
            // 
            this.DGV_L.AllowUserToAddRows = false;
            this.DGV_L.AllowUserToDeleteRows = false;
            this.DGV_L.AllowUserToOrderColumns = true;
            this.DGV_L.AllowUserToResizeRows = false;
            this.DGV_L.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.DGV_L.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.DGV_L.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.DGV_L.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.DGV_L.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.DGV_L.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.DGV_L.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
            this.DGV_L.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI Symbol", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DGV_L.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.DGV_L.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI Symbol", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Teal;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DGV_L.DefaultCellStyle = dataGridViewCellStyle2;
            this.DGV_L.EnableHeadersVisualStyles = false;
            this.DGV_L.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.DGV_L.Location = new System.Drawing.Point(0, 60);
            this.DGV_L.Name = "DGV_L";
            this.DGV_L.ReadOnly = true;
            this.DGV_L.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.DGV_L.RowHeadersVisible = false;
            this.DGV_L.RowHeadersWidth = 10;
            this.DGV_L.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.DGV_L.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGV_L.Size = new System.Drawing.Size(443, 430);
            this.DGV_L.TabIndex = 4;
            // 
            // L_Title
            // 
            this.L_Title.AutoSize = true;
            this.L_Title.Font = new System.Drawing.Font("Segoe UI Symbol", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.L_Title.ForeColor = System.Drawing.Color.White;
            this.L_Title.Location = new System.Drawing.Point(6, 4);
            this.L_Title.Name = "L_Title";
            this.L_Title.Size = new System.Drawing.Size(113, 32);
            this.L_Title.TabIndex = 3;
            this.L_Title.Text = "List Title";
            // 
            // ListForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.ClientSize = new System.Drawing.Size(443, 490);
            this.Controls.Add(this.P_FullPanel);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "ListForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "List Form";
            this.P_FullPanel.ResumeLayout(false);
            this.P_FullPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_L)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel P_FullPanel;
        public System.Windows.Forms.DataGridView DGV_L;
        public System.Windows.Forms.Button BTN_Settings;
        public System.Windows.Forms.Label L_Title;
        public iTalk_Icon_Tick iTalk_Icon_Tick1;
        public System.Windows.Forms.Label L_Caption;
    }
}