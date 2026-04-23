using System;

namespace Your_AI
{
    partial class CommandsListForm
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
            bool tried = false;
            PointX:

            try { base.Dispose(disposing); }
            catch (Exception ex) { if (tried) { new ExHandle(true, ex); } else { tried = true; goto PointX; } }
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CommandsListForm));
            this.DGV = new System.Windows.Forms.DataGridView();
            this.CusCol_ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CusCol_CommandPhrase = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CusCol_CommandAction = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CusCol_MinimumConfidence = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CusCol_Enabled = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.CusCol_SuccessfulResponce = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CMenu_1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItem6 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem5 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripMenuItem4 = new System.Windows.Forms.ToolStripMenuItem();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.P_SelectedInfo = new System.Windows.Forms.Panel();
            this.LV_AlternateCommands = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.TB_SelectionID = new System.Windows.Forms.TextBox();
            this.TB_Description = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.BTN_AddCommand = new System.Windows.Forms.Button();
            this.CB_SearchField = new System.Windows.Forms.ComboBox();
            this.CB_CommandAuthers = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.TB_Search = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.DGV)).BeginInit();
            this.CMenu_1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.P_SelectedInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // DGV
            // 
            this.DGV.AllowUserToAddRows = false;
            this.DGV.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI Symbol", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.DGV.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.DGV.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.DGV.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.DGV.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(50)))));
            this.DGV.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.DGV.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.MenuHighlight;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DGV.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.DGV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGV.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.CusCol_ID,
            this.CusCol_CommandPhrase,
            this.CusCol_CommandAction,
            this.CusCol_MinimumConfidence,
            this.CusCol_Enabled,
            this.CusCol_SuccessfulResponce});
            this.DGV.ContextMenuStrip = this.CMenu_1;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(70)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DGV.DefaultCellStyle = dataGridViewCellStyle3;
            this.DGV.EnableHeadersVisualStyles = false;
            this.DGV.GridColor = System.Drawing.Color.Gray;
            this.DGV.Location = new System.Drawing.Point(200, 0);
            this.DGV.Name = "DGV";
            this.DGV.ReadOnly = true;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI Symbol", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DGV.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.DGV.RowHeadersWidth = 5;
            this.DGV.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(70)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI Symbol", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.DGV.RowsDefaultCellStyle = dataGridViewCellStyle5;
            this.DGV.RowTemplate.Height = 25;
            this.DGV.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGV.Size = new System.Drawing.Size(800, 433);
            this.DGV.TabIndex = 1;
            this.DGV.SelectionChanged += new System.EventHandler(this.DGV_SelectionChanged);
            this.DGV.DoubleClick += new System.EventHandler(this.DGV_DoubleClick);
            // 
            // CusCol_ID
            // 
            this.CusCol_ID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.CusCol_ID.HeaderText = "ID";
            this.CusCol_ID.Name = "CusCol_ID";
            this.CusCol_ID.ReadOnly = true;
            this.CusCol_ID.Width = 43;
            // 
            // CusCol_CommandPhrase
            // 
            this.CusCol_CommandPhrase.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.CusCol_CommandPhrase.HeaderText = "Command Phrase";
            this.CusCol_CommandPhrase.MinimumWidth = 150;
            this.CusCol_CommandPhrase.Name = "CusCol_CommandPhrase";
            this.CusCol_CommandPhrase.ReadOnly = true;
            this.CusCol_CommandPhrase.Width = 150;
            // 
            // CusCol_CommandAction
            // 
            this.CusCol_CommandAction.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.CusCol_CommandAction.HeaderText = "Command Action";
            this.CusCol_CommandAction.Name = "CusCol_CommandAction";
            this.CusCol_CommandAction.ReadOnly = true;
            this.CusCol_CommandAction.Width = 120;
            // 
            // CusCol_MinimumConfidence
            // 
            this.CusCol_MinimumConfidence.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.CusCol_MinimumConfidence.HeaderText = "Minimum Confidence";
            this.CusCol_MinimumConfidence.Name = "CusCol_MinimumConfidence";
            this.CusCol_MinimumConfidence.ReadOnly = true;
            this.CusCol_MinimumConfidence.Width = 75;
            // 
            // CusCol_Enabled
            // 
            this.CusCol_Enabled.HeaderText = "Enabled";
            this.CusCol_Enabled.Name = "CusCol_Enabled";
            this.CusCol_Enabled.ReadOnly = true;
            this.CusCol_Enabled.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.CusCol_Enabled.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.CusCol_Enabled.Width = 78;
            // 
            // CusCol_SuccessfulResponce
            // 
            this.CusCol_SuccessfulResponce.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.CusCol_SuccessfulResponce.HeaderText = "Responces";
            this.CusCol_SuccessfulResponce.Name = "CusCol_SuccessfulResponce";
            this.CusCol_SuccessfulResponce.ReadOnly = true;
            // 
            // CMenu_1
            // 
            this.CMenu_1.BackColor = System.Drawing.SystemColors.Highlight;
            this.CMenu_1.DropShadowEnabled = false;
            this.CMenu_1.ImageScalingSize = new System.Drawing.Size(0, 0);
            this.CMenu_1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem6,
            this.toolStripMenuItem5,
            this.toolStripSeparator2,
            this.toolStripMenuItem3,
            this.toolStripMenuItem2,
            this.toolStripSeparator1,
            this.toolStripMenuItem4});
            this.CMenu_1.Name = "CMenu_1";
            this.CMenu_1.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional;
            this.CMenu_1.ShowImageMargin = false;
            this.CMenu_1.Size = new System.Drawing.Size(88, 126);
            this.CMenu_1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.CMenu_1_ItemClicked);
            // 
            // toolStripMenuItem6
            // 
            this.toolStripMenuItem6.Name = "toolStripMenuItem6";
            this.toolStripMenuItem6.Size = new System.Drawing.Size(87, 22);
            this.toolStripMenuItem6.Text = "New";
            // 
            // toolStripMenuItem5
            // 
            this.toolStripMenuItem5.Name = "toolStripMenuItem5";
            this.toolStripMenuItem5.Size = new System.Drawing.Size(87, 22);
            this.toolStripMenuItem5.Text = "Edit";
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(84, 6);
            // 
            // toolStripMenuItem3
            // 
            this.toolStripMenuItem3.Name = "toolStripMenuItem3";
            this.toolStripMenuItem3.Size = new System.Drawing.Size(87, 22);
            this.toolStripMenuItem3.Text = "Enable";
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(87, 22);
            this.toolStripMenuItem2.Text = "Disable";
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(84, 6);
            // 
            // toolStripMenuItem4
            // 
            this.toolStripMenuItem4.ForeColor = System.Drawing.Color.Red;
            this.toolStripMenuItem4.Name = "toolStripMenuItem4";
            this.toolStripMenuItem4.Size = new System.Drawing.Size(87, 22);
            this.toolStripMenuItem4.Text = "Delete";
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 700;
            this.timer1.Tick += new System.EventHandler(this.Timer1_Tick);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.panel1.Controls.Add(this.P_SelectedInfo);
            this.panel1.Controls.Add(this.BTN_AddCommand);
            this.panel1.Controls.Add(this.CB_SearchField);
            this.panel1.Controls.Add(this.CB_CommandAuthers);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.TB_Search);
            this.panel1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(200, 433);
            this.panel1.TabIndex = 3;
            // 
            // P_SelectedInfo
            // 
            this.P_SelectedInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.P_SelectedInfo.Controls.Add(this.LV_AlternateCommands);
            this.P_SelectedInfo.Controls.Add(this.TB_SelectionID);
            this.P_SelectedInfo.Controls.Add(this.TB_Description);
            this.P_SelectedInfo.Controls.Add(this.label7);
            this.P_SelectedInfo.Location = new System.Drawing.Point(0, 210);
            this.P_SelectedInfo.Name = "P_SelectedInfo";
            this.P_SelectedInfo.Size = new System.Drawing.Size(200, 223);
            this.P_SelectedInfo.TabIndex = 8;
            // 
            // LV_AlternateCommands
            // 
            this.LV_AlternateCommands.Alignment = System.Windows.Forms.ListViewAlignment.Left;
            this.LV_AlternateCommands.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.LV_AlternateCommands.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.LV_AlternateCommands.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1});
            this.LV_AlternateCommands.ForeColor = System.Drawing.Color.LightSteelBlue;
            this.LV_AlternateCommands.Location = new System.Drawing.Point(0, 26);
            this.LV_AlternateCommands.MultiSelect = false;
            this.LV_AlternateCommands.Name = "LV_AlternateCommands";
            this.LV_AlternateCommands.Size = new System.Drawing.Size(200, 122);
            this.LV_AlternateCommands.Sorting = System.Windows.Forms.SortOrder.Ascending;
            this.LV_AlternateCommands.TabIndex = 8;
            this.LV_AlternateCommands.UseCompatibleStateImageBehavior = false;
            this.LV_AlternateCommands.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Alternate Command Phrases";
            this.columnHeader1.Width = 179;
            // 
            // TB_SelectionID
            // 
            this.TB_SelectionID.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.TB_SelectionID.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.TB_SelectionID.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TB_SelectionID.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.TB_SelectionID.Location = new System.Drawing.Point(7, 0);
            this.TB_SelectionID.Name = "TB_SelectionID";
            this.TB_SelectionID.Size = new System.Drawing.Size(193, 20);
            this.TB_SelectionID.TabIndex = 5;
            this.TB_SelectionID.Text = "Info : ID";
            // 
            // TB_Description
            // 
            this.TB_Description.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.TB_Description.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.TB_Description.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TB_Description.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.TB_Description.Location = new System.Drawing.Point(0, 169);
            this.TB_Description.Multiline = true;
            this.TB_Description.Name = "TB_Description";
            this.TB_Description.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.TB_Description.Size = new System.Drawing.Size(200, 54);
            this.TB_Description.TabIndex = 4;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.label7.Location = new System.Drawing.Point(3, 151);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(68, 15);
            this.label7.TabIndex = 3;
            this.label7.Text = "Description";
            // 
            // BTN_AddCommand
            // 
            this.BTN_AddCommand.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.BTN_AddCommand.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BTN_AddCommand.FlatAppearance.BorderSize = 0;
            this.BTN_AddCommand.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_AddCommand.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_AddCommand.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.BTN_AddCommand.Location = new System.Drawing.Point(106, 3);
            this.BTN_AddCommand.Margin = new System.Windows.Forms.Padding(0);
            this.BTN_AddCommand.Name = "BTN_AddCommand";
            this.BTN_AddCommand.Size = new System.Drawing.Size(91, 40);
            this.BTN_AddCommand.TabIndex = 7;
            this.BTN_AddCommand.Text = "Create A Command";
            this.BTN_AddCommand.UseVisualStyleBackColor = false;
            this.BTN_AddCommand.Click += new System.EventHandler(this.BTN_AddCommand_Click);
            // 
            // CB_SearchField
            // 
            this.CB_SearchField.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CB_SearchField.Items.AddRange(new object[] {
            "Command Phrase",
            "Responces",
            "Command ID",
            "Command Actions",
            "Minimum Confidence",
            "File Location",
            "Parameters",
            "Description"});
            this.CB_SearchField.Location = new System.Drawing.Point(7, 148);
            this.CB_SearchField.Name = "CB_SearchField";
            this.CB_SearchField.Size = new System.Drawing.Size(190, 23);
            this.CB_SearchField.TabIndex = 6;
            this.CB_SearchField.SelectedIndexChanged += new System.EventHandler(this.CB_SearchField_SelectedIndexChanged);
            // 
            // CB_CommandAuthers
            // 
            this.CB_CommandAuthers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CB_CommandAuthers.FormattingEnabled = true;
            this.CB_CommandAuthers.Items.AddRange(new object[] {
            "All"});
            this.CB_CommandAuthers.Location = new System.Drawing.Point(6, 104);
            this.CB_CommandAuthers.Name = "CB_CommandAuthers";
            this.CB_CommandAuthers.Size = new System.Drawing.Size(190, 23);
            this.CB_CommandAuthers.Sorted = true;
            this.CB_CommandAuthers.TabIndex = 5;
            this.CB_CommandAuthers.SelectedIndexChanged += new System.EventHandler(this.CB_CommandAuthers_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.label4.Location = new System.Drawing.Point(3, 130);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(70, 15);
            this.label4.TabIndex = 4;
            this.label4.Text = "Search Field";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.label3.Location = new System.Drawing.Point(4, 86);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(139, 15);
            this.label3.TabIndex = 3;
            this.label3.Text = "From Command Authers";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.label2.Location = new System.Drawing.Point(3, 42);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(42, 15);
            this.label2.TabIndex = 2;
            this.label2.Text = "Search";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.label1.Location = new System.Drawing.Point(2, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 20);
            this.label1.TabIndex = 1;
            this.label1.Text = "Filter";
            // 
            // TB_Search
            // 
            this.TB_Search.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TB_Search.Location = new System.Drawing.Point(6, 60);
            this.TB_Search.Name = "TB_Search";
            this.TB_Search.Size = new System.Drawing.Size(191, 23);
            this.TB_Search.TabIndex = 0;
            // 
            // CommandsListForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.CornflowerBlue;
            this.ClientSize = new System.Drawing.Size(1000, 433);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.DGV);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "CommandsListForm";
            this.Text = "Operational Commands Database";
            this.ResizeEnd += new System.EventHandler(this.CommandsListForm_ResizeEnd);
            ((System.ComponentModel.ISupportInitialize)(this.DGV)).EndInit();
            this.CMenu_1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.P_SelectedInfo.ResumeLayout(false);
            this.P_SelectedInfo.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView DGV;
        private System.Windows.Forms.ContextMenuStrip CMenu_1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem6;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem5;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem4;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox TB_Search;
        private System.Windows.Forms.Button BTN_AddCommand;
        private System.Windows.Forms.ComboBox CB_SearchField;
        private System.Windows.Forms.ComboBox CB_CommandAuthers;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel P_SelectedInfo;
        private System.Windows.Forms.TextBox TB_Description;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox TB_SelectionID;
        private System.Windows.Forms.ListView LV_AlternateCommands;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.DataGridViewTextBoxColumn CusCol_ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn CusCol_CommandPhrase;
        private System.Windows.Forms.DataGridViewTextBoxColumn CusCol_CommandAction;
        private System.Windows.Forms.DataGridViewTextBoxColumn CusCol_MinimumConfidence;
        private System.Windows.Forms.DataGridViewCheckBoxColumn CusCol_Enabled;
        private System.Windows.Forms.DataGridViewTextBoxColumn CusCol_SuccessfulResponce;
    }
}