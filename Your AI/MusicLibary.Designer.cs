using System;

namespace Your_AI
{
    partial class MusicLibrary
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
            try
            {
                live = false;
                System.Threading.Thread.Sleep(305);
                if (disposing && (components != null))
                {
                    components.Dispose();
                }
                base.Dispose(disposing);
            }
            catch (Exception ex) { new ExHandle(ex, true); this.Hide(); }
            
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle19 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle20 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle21 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle22 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle24 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle25 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle23 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle26 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle27 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle29 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle30 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle28 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle31 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle32 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle34 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle35 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle33 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MusicLibrary));
            this.TB_Volume = new System.Windows.Forms.TrackBar();
            this.panel1 = new System.Windows.Forms.Panel();
            this.P_RefreshIndicator = new System.Windows.Forms.Panel();
            this.PI_RefreshingLibraries = new Your_AI.iTalk_ProgressIndicator();
            this.BTN_RescanLibaries = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.L_CurrentTime = new System.Windows.Forms.Label();
            this.TB_SongTitle = new System.Windows.Forms.TextBox();
            this.CMenu_Playing = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItem8 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripMenuItem9 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem10 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem11 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripMenuItem12 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem13 = new System.Windows.Forms.ToolStripMenuItem();
            this.TB_SongUrl = new System.Windows.Forms.TextBox();
            this.L_TotalTime = new System.Windows.Forms.TextBox();
            this.CMenu_DGV = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.DGV_All_Play_MenuItem16 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem14 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem7 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem15 = new System.Windows.Forms.ToolStripMenuItem();
            this.startToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.starToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.starToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.starToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.starToolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripMenuItem6 = new System.Windows.Forms.ToolStripMenuItem();
            this.Rename = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem17 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem18 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripMenuItem19 = new System.Windows.Forms.ToolStripMenuItem();
            this.OpenFileFolder = new System.Windows.Forms.ToolStripMenuItem();
            this.CMenu_DGV_Disabled = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem4 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem5 = new System.Windows.Forms.ToolStripMenuItem();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.TB_CP_CurrentSongArtist = new System.Windows.Forms.TextBox();
            this.PB_CP_CurrentSongImage = new System.Windows.Forms.PictureBox();
            this.BTN_PlayPause = new System.Windows.Forms.PictureBox();
            this.BTN_Next = new System.Windows.Forms.Button();
            this.BTN_Previous = new System.Windows.Forms.Button();
            this.BTN_Shuffle = new System.Windows.Forms.Button();
            this.BTN_DecreaseVolume = new System.Windows.Forms.Button();
            this.BTN_IncreaseVolume = new System.Windows.Forms.Button();
            this.BTN_Mute = new System.Windows.Forms.Button();
            this.TB_SongPosition = new Your_AI.iTalk_TrackBar2();
            this.iTalk_TabControl1 = new Your_AI.iTalk_TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.DGV_AllSongs = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.DGV_Search = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TB_Search = new System.Windows.Forms.TextBox();
            this.PI_SearchIndicated = new Your_AI.iTalk_ProgressIndicator();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.DGV_DisabledSongs = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.BTN_AddAssociatedFileExtentions = new System.Windows.Forms.Button();
            this.BTN_AddRemoveBegginigs = new System.Windows.Forms.Button();
            this.BTN_AddRemoveBits = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.DGV_RemoveFromBeginging = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewButtonColumn3 = new System.Windows.Forms.DataGridViewButtonColumn();
            this.DGV_RemoveFromSongTitle = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewButtonColumn2 = new System.Windows.Forms.DataGridViewButtonColumn();
            this.BTN_Add_MusicFolder = new System.Windows.Forms.Button();
            this.DGV_LibFolders = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewButtonColumn1 = new System.Windows.Forms.DataGridViewButtonColumn();
            this.DGV_Exts = new System.Windows.Forms.DataGridView();
            this.Column9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column10 = new System.Windows.Forms.DataGridViewButtonColumn();
            ((System.ComponentModel.ISupportInitialize)(this.TB_Volume)).BeginInit();
            this.panel1.SuspendLayout();
            this.P_RefreshIndicator.SuspendLayout();
            this.CMenu_Playing.SuspendLayout();
            this.CMenu_DGV.SuspendLayout();
            this.CMenu_DGV_Disabled.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PB_CP_CurrentSongImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.BTN_PlayPause)).BeginInit();
            this.iTalk_TabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_AllSongs)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_Search)).BeginInit();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_DisabledSongs)).BeginInit();
            this.tabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_RemoveFromBeginging)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_RemoveFromSongTitle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_LibFolders)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_Exts)).BeginInit();
            this.SuspendLayout();
            // 
            // TB_Volume
            // 
            this.TB_Volume.AutoSize = false;
            this.TB_Volume.LargeChange = 10;
            this.TB_Volume.Location = new System.Drawing.Point(773, 360);
            this.TB_Volume.Maximum = 100;
            this.TB_Volume.MaximumSize = new System.Drawing.Size(45, 90);
            this.TB_Volume.Name = "TB_Volume";
            this.TB_Volume.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.TB_Volume.Size = new System.Drawing.Size(19, 68);
            this.TB_Volume.TabIndex = 34;
            this.TB_Volume.TickFrequency = 0;
            this.TB_Volume.TickStyle = System.Windows.Forms.TickStyle.None;
            this.TB_Volume.Value = 20;
            this.TB_Volume.Scroll += new System.EventHandler(this.TB_Volume_Scroll);
            // 
            // panel1
            // 
            this.panel1.AllowDrop = true;
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.panel1.Controls.Add(this.P_RefreshIndicator);
            this.panel1.Controls.Add(this.BTN_RescanLibaries);
            this.panel1.ForeColor = System.Drawing.Color.White;
            this.panel1.Location = new System.Drawing.Point(0, 235);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(183, 120);
            this.panel1.TabIndex = 38;
            this.panel1.DragDrop += new System.Windows.Forms.DragEventHandler(this.MusicLibrary_DragDrop);
            // 
            // P_RefreshIndicator
            // 
            this.P_RefreshIndicator.Controls.Add(this.PI_RefreshingLibraries);
            this.P_RefreshIndicator.Location = new System.Drawing.Point(0, 41);
            this.P_RefreshIndicator.Name = "P_RefreshIndicator";
            this.P_RefreshIndicator.Size = new System.Drawing.Size(32, 29);
            this.P_RefreshIndicator.TabIndex = 7;
            // 
            // PI_RefreshingLibraries
            // 
            this.PI_RefreshingLibraries.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.PI_RefreshingLibraries.Location = new System.Drawing.Point(0, 0);
            this.PI_RefreshingLibraries.MaximumSize = new System.Drawing.Size(45, 45);
            this.PI_RefreshingLibraries.MinimumSize = new System.Drawing.Size(40, 40);
            this.PI_RefreshingLibraries.Name = "PI_RefreshingLibraries";
            this.PI_RefreshingLibraries.P_AnimationColor = System.Drawing.Color.LightCyan;
            this.PI_RefreshingLibraries.P_AnimationSpeed = 100;
            this.PI_RefreshingLibraries.P_BaseColor = System.Drawing.Color.DarkCyan;
            this.PI_RefreshingLibraries.PointSize = new System.Drawing.Size(5, 5);
            this.PI_RefreshingLibraries.Size = new System.Drawing.Size(45, 45);
            this.PI_RefreshingLibraries.StartingpointLocation = new System.Drawing.Point(19, 19);
            this.PI_RefreshingLibraries.TabIndex = 6;
            this.PI_RefreshingLibraries.Text = "Searching";
            // 
            // BTN_RescanLibaries
            // 
            this.BTN_RescanLibaries.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.BTN_RescanLibaries.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_RescanLibaries.Font = new System.Drawing.Font("Segoe UI Symbol", 8.25F);
            this.BTN_RescanLibaries.ForeColor = System.Drawing.Color.LightSeaGreen;
            this.BTN_RescanLibaries.Location = new System.Drawing.Point(0, 76);
            this.BTN_RescanLibaries.Name = "BTN_RescanLibaries";
            this.BTN_RescanLibaries.Size = new System.Drawing.Size(183, 44);
            this.BTN_RescanLibaries.TabIndex = 5;
            this.BTN_RescanLibaries.Text = "Rescan Libaries";
            this.BTN_RescanLibaries.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BTN_RescanLibaries.UseVisualStyleBackColor = false;
            this.BTN_RescanLibaries.Click += new System.EventHandler(this.BTN_RescanLibaries_Click);
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 700;
            this.timer1.Tick += new System.EventHandler(this.Timer1_Tick);
            // 
            // L_CurrentTime
            // 
            this.L_CurrentTime.AutoSize = true;
            this.L_CurrentTime.Font = new System.Drawing.Font("Segoe UI Symbol", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.L_CurrentTime.Location = new System.Drawing.Point(399, 411);
            this.L_CurrentTime.Name = "L_CurrentTime";
            this.L_CurrentTime.Size = new System.Drawing.Size(0, 13);
            this.L_CurrentTime.TabIndex = 40;
            // 
            // TB_SongTitle
            // 
            this.TB_SongTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.TB_SongTitle.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.TB_SongTitle.ContextMenuStrip = this.CMenu_Playing;
            this.TB_SongTitle.Font = new System.Drawing.Font("Segoe UI Symbol", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TB_SongTitle.ForeColor = System.Drawing.Color.Snow;
            this.TB_SongTitle.Location = new System.Drawing.Point(97, 363);
            this.TB_SongTitle.Name = "TB_SongTitle";
            this.TB_SongTitle.ReadOnly = true;
            this.TB_SongTitle.Size = new System.Drawing.Size(670, 20);
            this.TB_SongTitle.TabIndex = 42;
            // 
            // CMenu_Playing
            // 
            this.CMenu_Playing.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.CMenu_Playing.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem8,
            this.toolStripSeparator3,
            this.toolStripMenuItem9,
            this.toolStripMenuItem10,
            this.toolStripMenuItem11,
            this.toolStripSeparator5,
            this.toolStripMenuItem12,
            this.toolStripMenuItem13});
            this.CMenu_Playing.Name = "contextMenuStrip1";
            this.CMenu_Playing.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.CMenu_Playing.ShowImageMargin = false;
            this.CMenu_Playing.Size = new System.Drawing.Size(136, 148);
            this.CMenu_Playing.Text = "Play";
            this.CMenu_Playing.Opening += new System.ComponentModel.CancelEventHandler(this.CMenu_Playing_Opening);
            this.CMenu_Playing.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.CMenu_Playing_ItemClicked);
            // 
            // toolStripMenuItem8
            // 
            this.toolStripMenuItem8.Name = "toolStripMenuItem8";
            this.toolStripMenuItem8.Size = new System.Drawing.Size(135, 22);
            this.toolStripMenuItem8.Text = "Disable";
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(132, 6);
            // 
            // toolStripMenuItem9
            // 
            this.toolStripMenuItem9.Name = "toolStripMenuItem9";
            this.toolStripMenuItem9.Size = new System.Drawing.Size(135, 22);
            this.toolStripMenuItem9.Text = "Copy";
            // 
            // toolStripMenuItem10
            // 
            this.toolStripMenuItem10.Name = "toolStripMenuItem10";
            this.toolStripMenuItem10.Size = new System.Drawing.Size(135, 22);
            this.toolStripMenuItem10.Text = "Rename";
            // 
            // toolStripMenuItem11
            // 
            this.toolStripMenuItem11.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolStripMenuItem11.ForeColor = System.Drawing.Color.Red;
            this.toolStripMenuItem11.Name = "toolStripMenuItem11";
            this.toolStripMenuItem11.Size = new System.Drawing.Size(135, 22);
            this.toolStripMenuItem11.Text = "Delete";
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(132, 6);
            // 
            // toolStripMenuItem12
            // 
            this.toolStripMenuItem12.Name = "toolStripMenuItem12";
            this.toolStripMenuItem12.Size = new System.Drawing.Size(135, 22);
            this.toolStripMenuItem12.Text = "Properties";
            // 
            // toolStripMenuItem13
            // 
            this.toolStripMenuItem13.Name = "toolStripMenuItem13";
            this.toolStripMenuItem13.Size = new System.Drawing.Size(135, 22);
            this.toolStripMenuItem13.Text = "Open File Folder";
            // 
            // TB_SongUrl
            // 
            this.TB_SongUrl.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.TB_SongUrl.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.TB_SongUrl.ContextMenuStrip = this.CMenu_Playing;
            this.TB_SongUrl.Font = new System.Drawing.Font("Segoe UI Symbol", 6.5F);
            this.TB_SongUrl.ForeColor = System.Drawing.Color.Snow;
            this.TB_SongUrl.Location = new System.Drawing.Point(340, 427);
            this.TB_SongUrl.Name = "TB_SongUrl";
            this.TB_SongUrl.ReadOnly = true;
            this.TB_SongUrl.Size = new System.Drawing.Size(450, 12);
            this.TB_SongUrl.TabIndex = 43;
            this.TB_SongUrl.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.TB_SongUrl.DragDrop += new System.Windows.Forms.DragEventHandler(this.MusicLibrary_DragDrop);
            // 
            // L_TotalTime
            // 
            this.L_TotalTime.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.L_TotalTime.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.L_TotalTime.Font = new System.Drawing.Font("Segoe UI Symbol", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.L_TotalTime.ForeColor = System.Drawing.Color.White;
            this.L_TotalTime.Location = new System.Drawing.Point(667, 409);
            this.L_TotalTime.Name = "L_TotalTime";
            this.L_TotalTime.ReadOnly = true;
            this.L_TotalTime.Size = new System.Drawing.Size(100, 15);
            this.L_TotalTime.TabIndex = 44;
            this.L_TotalTime.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // CMenu_DGV
            // 
            this.CMenu_DGV.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.CMenu_DGV.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.DGV_All_Play_MenuItem16,
            this.toolStripMenuItem14,
            this.toolStripMenuItem7,
            this.toolStripMenuItem15,
            this.toolStripSeparator4,
            this.toolStripMenuItem6,
            this.Rename,
            this.toolStripMenuItem17,
            this.toolStripMenuItem18,
            this.toolStripSeparator2,
            this.toolStripMenuItem19,
            this.OpenFileFolder});
            this.CMenu_DGV.Name = "contextMenuStrip1";
            this.CMenu_DGV.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.CMenu_DGV.ShowImageMargin = false;
            this.CMenu_DGV.Size = new System.Drawing.Size(136, 256);
            this.CMenu_DGV.Text = "Play";
            this.CMenu_DGV.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.CMenu_DGV_ItemClicked);
            // 
            // DGV_All_Play_MenuItem16
            // 
            this.DGV_All_Play_MenuItem16.Font = new System.Drawing.Font("Segoe UI Symbol", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DGV_All_Play_MenuItem16.ForeColor = System.Drawing.Color.Black;
            this.DGV_All_Play_MenuItem16.Name = "DGV_All_Play_MenuItem16";
            this.DGV_All_Play_MenuItem16.Size = new System.Drawing.Size(135, 24);
            this.DGV_All_Play_MenuItem16.Text = "Play";
            // 
            // toolStripMenuItem14
            // 
            this.toolStripMenuItem14.Name = "toolStripMenuItem14";
            this.toolStripMenuItem14.Size = new System.Drawing.Size(135, 24);
            this.toolStripMenuItem14.Text = "Play Next";
            // 
            // toolStripMenuItem7
            // 
            this.toolStripMenuItem7.Name = "toolStripMenuItem7";
            this.toolStripMenuItem7.Size = new System.Drawing.Size(135, 24);
            this.toolStripMenuItem7.Text = "I Like This";
            // 
            // toolStripMenuItem15
            // 
            this.toolStripMenuItem15.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.startToolStripMenuItem,
            this.starToolStripMenuItem,
            this.starToolStripMenuItem1,
            this.starToolStripMenuItem2,
            this.starToolStripMenuItem3});
            this.toolStripMenuItem15.Name = "toolStripMenuItem15";
            this.toolStripMenuItem15.Size = new System.Drawing.Size(135, 24);
            this.toolStripMenuItem15.Text = "Rating";
            // 
            // startToolStripMenuItem
            // 
            this.startToolStripMenuItem.Name = "startToolStripMenuItem";
            this.startToolStripMenuItem.Size = new System.Drawing.Size(102, 22);
            this.startToolStripMenuItem.Text = "1 star";
            // 
            // starToolStripMenuItem
            // 
            this.starToolStripMenuItem.Name = "starToolStripMenuItem";
            this.starToolStripMenuItem.Size = new System.Drawing.Size(102, 22);
            this.starToolStripMenuItem.Text = "2 star";
            // 
            // starToolStripMenuItem1
            // 
            this.starToolStripMenuItem1.Name = "starToolStripMenuItem1";
            this.starToolStripMenuItem1.Size = new System.Drawing.Size(102, 22);
            this.starToolStripMenuItem1.Text = "3 star";
            // 
            // starToolStripMenuItem2
            // 
            this.starToolStripMenuItem2.Name = "starToolStripMenuItem2";
            this.starToolStripMenuItem2.Size = new System.Drawing.Size(102, 22);
            this.starToolStripMenuItem2.Text = "4 star";
            // 
            // starToolStripMenuItem3
            // 
            this.starToolStripMenuItem3.Name = "starToolStripMenuItem3";
            this.starToolStripMenuItem3.Size = new System.Drawing.Size(102, 22);
            this.starToolStripMenuItem3.Text = "5 star";
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(132, 6);
            // 
            // toolStripMenuItem6
            // 
            this.toolStripMenuItem6.Name = "toolStripMenuItem6";
            this.toolStripMenuItem6.Size = new System.Drawing.Size(135, 24);
            this.toolStripMenuItem6.Text = "Copy";
            // 
            // Rename
            // 
            this.Rename.Name = "Rename";
            this.Rename.Size = new System.Drawing.Size(135, 24);
            this.Rename.Text = "Rename";
            // 
            // toolStripMenuItem17
            // 
            this.toolStripMenuItem17.Name = "toolStripMenuItem17";
            this.toolStripMenuItem17.Size = new System.Drawing.Size(135, 24);
            this.toolStripMenuItem17.Text = "Disable";
            // 
            // toolStripMenuItem18
            // 
            this.toolStripMenuItem18.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolStripMenuItem18.ForeColor = System.Drawing.Color.Red;
            this.toolStripMenuItem18.Name = "toolStripMenuItem18";
            this.toolStripMenuItem18.Size = new System.Drawing.Size(135, 24);
            this.toolStripMenuItem18.Text = "Delete";
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(132, 6);
            // 
            // toolStripMenuItem19
            // 
            this.toolStripMenuItem19.Name = "toolStripMenuItem19";
            this.toolStripMenuItem19.Size = new System.Drawing.Size(135, 24);
            this.toolStripMenuItem19.Text = "Properties";
            // 
            // OpenFileFolder
            // 
            this.OpenFileFolder.Name = "OpenFileFolder";
            this.OpenFileFolder.Size = new System.Drawing.Size(135, 24);
            this.OpenFileFolder.Text = "Open File Folder";
            // 
            // CMenu_DGV_Disabled
            // 
            this.CMenu_DGV_Disabled.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.CMenu_DGV_Disabled.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1,
            this.toolStripMenuItem2,
            this.toolStripSeparator1,
            this.toolStripMenuItem3,
            this.toolStripMenuItem4,
            this.toolStripMenuItem5});
            this.CMenu_DGV_Disabled.Name = "contextMenuStrip1";
            this.CMenu_DGV_Disabled.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.CMenu_DGV_Disabled.ShowImageMargin = false;
            this.CMenu_DGV_Disabled.Size = new System.Drawing.Size(136, 130);
            this.CMenu_DGV_Disabled.Text = "Play";
            this.CMenu_DGV_Disabled.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.CMenu_DGV_ItemClicked);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Font = new System.Drawing.Font("Segoe UI Symbol", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolStripMenuItem1.ForeColor = System.Drawing.Color.Black;
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(135, 24);
            this.toolStripMenuItem1.Text = "Play";
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(135, 24);
            this.toolStripMenuItem2.Text = "Enable";
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(132, 6);
            // 
            // toolStripMenuItem3
            // 
            this.toolStripMenuItem3.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolStripMenuItem3.ForeColor = System.Drawing.Color.Red;
            this.toolStripMenuItem3.Name = "toolStripMenuItem3";
            this.toolStripMenuItem3.Size = new System.Drawing.Size(135, 24);
            this.toolStripMenuItem3.Text = "Delete";
            // 
            // toolStripMenuItem4
            // 
            this.toolStripMenuItem4.Name = "toolStripMenuItem4";
            this.toolStripMenuItem4.Size = new System.Drawing.Size(135, 24);
            this.toolStripMenuItem4.Text = "Properties";
            // 
            // toolStripMenuItem5
            // 
            this.toolStripMenuItem5.Name = "toolStripMenuItem5";
            this.toolStripMenuItem5.Size = new System.Drawing.Size(135, 24);
            this.toolStripMenuItem5.Text = "Open File Folder";
            // 
            // folderBrowserDialog1
            // 
            this.folderBrowserDialog1.RootFolder = System.Environment.SpecialFolder.MyComputer;
            // 
            // TB_CP_CurrentSongArtist
            // 
            this.TB_CP_CurrentSongArtist.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.TB_CP_CurrentSongArtist.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.TB_CP_CurrentSongArtist.ContextMenuStrip = this.CMenu_Playing;
            this.TB_CP_CurrentSongArtist.Cursor = System.Windows.Forms.Cursors.Default;
            this.TB_CP_CurrentSongArtist.Font = new System.Drawing.Font("Segoe UI Symbol", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TB_CP_CurrentSongArtist.ForeColor = System.Drawing.Color.Snow;
            this.TB_CP_CurrentSongArtist.Location = new System.Drawing.Point(97, 389);
            this.TB_CP_CurrentSongArtist.Name = "TB_CP_CurrentSongArtist";
            this.TB_CP_CurrentSongArtist.ReadOnly = true;
            this.TB_CP_CurrentSongArtist.Size = new System.Drawing.Size(292, 20);
            this.TB_CP_CurrentSongArtist.TabIndex = 47;
            // 
            // PB_CP_CurrentSongImage
            // 
            this.PB_CP_CurrentSongImage.BackgroundImage = global::Your_AI.Properties.Resources.Play_List;
            this.PB_CP_CurrentSongImage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.PB_CP_CurrentSongImage.Location = new System.Drawing.Point(0, 357);
            this.PB_CP_CurrentSongImage.Name = "PB_CP_CurrentSongImage";
            this.PB_CP_CurrentSongImage.Size = new System.Drawing.Size(91, 83);
            this.PB_CP_CurrentSongImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PB_CP_CurrentSongImage.TabIndex = 45;
            this.PB_CP_CurrentSongImage.TabStop = false;
            this.PB_CP_CurrentSongImage.DoubleClick += new System.EventHandler(this.PB_CP_CurrentSongImage_DoubleClick);
            // 
            // BTN_PlayPause
            // 
            this.BTN_PlayPause.BackColor = System.Drawing.Color.Transparent;
            this.BTN_PlayPause.BackgroundImage = global::Your_AI.Properties.Resources.icons8_play_100;
            this.BTN_PlayPause.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BTN_PlayPause.Location = new System.Drawing.Point(172, 416);
            this.BTN_PlayPause.Name = "BTN_PlayPause";
            this.BTN_PlayPause.Size = new System.Drawing.Size(24, 24);
            this.BTN_PlayPause.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.BTN_PlayPause.TabIndex = 39;
            this.BTN_PlayPause.TabStop = false;
            this.BTN_PlayPause.Click += new System.EventHandler(this.BTN_PlayPause_Click);
            this.BTN_PlayPause.MouseEnter += new System.EventHandler(this.BTN_PlayPause_MouseEnter);
            this.BTN_PlayPause.MouseLeave += new System.EventHandler(this.BTN_PlayPause_MouseLeave);
            // 
            // BTN_Next
            // 
            this.BTN_Next.BackgroundImage = global::Your_AI.Properties.Resources.DeAlfa_Next_100;
            this.BTN_Next.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BTN_Next.FlatAppearance.BorderSize = 0;
            this.BTN_Next.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_Next.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_Next.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.BTN_Next.Location = new System.Drawing.Point(241, 416);
            this.BTN_Next.Name = "BTN_Next";
            this.BTN_Next.Size = new System.Drawing.Size(24, 24);
            this.BTN_Next.TabIndex = 27;
            this.BTN_Next.UseVisualStyleBackColor = true;
            this.BTN_Next.Click += new System.EventHandler(this.BTN_Next_Click);
            // 
            // BTN_Previous
            // 
            this.BTN_Previous.BackgroundImage = global::Your_AI.Properties.Resources.DeAlfa_Previous_100;
            this.BTN_Previous.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BTN_Previous.FlatAppearance.BorderSize = 0;
            this.BTN_Previous.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_Previous.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_Previous.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.BTN_Previous.Location = new System.Drawing.Point(104, 415);
            this.BTN_Previous.Name = "BTN_Previous";
            this.BTN_Previous.Size = new System.Drawing.Size(24, 24);
            this.BTN_Previous.TabIndex = 28;
            this.BTN_Previous.UseVisualStyleBackColor = true;
            this.BTN_Previous.Click += new System.EventHandler(this.BTN_Previous_Click);
            // 
            // BTN_Shuffle
            // 
            this.BTN_Shuffle.BackgroundImage = global::Your_AI.Properties.Resources.icons8_shuffle_100;
            this.BTN_Shuffle.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BTN_Shuffle.FlatAppearance.BorderSize = 0;
            this.BTN_Shuffle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_Shuffle.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_Shuffle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.BTN_Shuffle.Location = new System.Drawing.Point(310, 415);
            this.BTN_Shuffle.Name = "BTN_Shuffle";
            this.BTN_Shuffle.Size = new System.Drawing.Size(24, 24);
            this.BTN_Shuffle.TabIndex = 32;
            this.BTN_Shuffle.UseVisualStyleBackColor = true;
            this.BTN_Shuffle.Click += new System.EventHandler(this.BTN_Shuffle_Click);
            // 
            // BTN_DecreaseVolume
            // 
            this.BTN_DecreaseVolume.BackgroundImage = global::Your_AI.Properties.Resources.DeAlfa_LessVol_100;
            this.BTN_DecreaseVolume.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BTN_DecreaseVolume.FlatAppearance.BorderSize = 0;
            this.BTN_DecreaseVolume.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_DecreaseVolume.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_DecreaseVolume.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.BTN_DecreaseVolume.Location = new System.Drawing.Point(798, 389);
            this.BTN_DecreaseVolume.Name = "BTN_DecreaseVolume";
            this.BTN_DecreaseVolume.Size = new System.Drawing.Size(24, 24);
            this.BTN_DecreaseVolume.TabIndex = 31;
            this.BTN_DecreaseVolume.UseVisualStyleBackColor = true;
            this.BTN_DecreaseVolume.Click += new System.EventHandler(this.BTN_DecreaseVolume_Click);
            // 
            // BTN_IncreaseVolume
            // 
            this.BTN_IncreaseVolume.BackgroundImage = global::Your_AI.Properties.Resources.DeAlfa_MoreVol_100;
            this.BTN_IncreaseVolume.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BTN_IncreaseVolume.FlatAppearance.BorderSize = 0;
            this.BTN_IncreaseVolume.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_IncreaseVolume.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_IncreaseVolume.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.BTN_IncreaseVolume.Location = new System.Drawing.Point(798, 362);
            this.BTN_IncreaseVolume.Name = "BTN_IncreaseVolume";
            this.BTN_IncreaseVolume.Size = new System.Drawing.Size(24, 24);
            this.BTN_IncreaseVolume.TabIndex = 30;
            this.BTN_IncreaseVolume.UseVisualStyleBackColor = true;
            this.BTN_IncreaseVolume.Click += new System.EventHandler(this.BTN_IncreaseVolume_Click);
            // 
            // BTN_Mute
            // 
            this.BTN_Mute.AccessibleDescription = "This mute or unmutes the program";
            this.BTN_Mute.AccessibleName = "Mute/Unmute";
            this.BTN_Mute.BackgroundImage = global::Your_AI.Properties.Resources.icons8_audio_100;
            this.BTN_Mute.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BTN_Mute.FlatAppearance.BorderSize = 0;
            this.BTN_Mute.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_Mute.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_Mute.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.BTN_Mute.Location = new System.Drawing.Point(798, 416);
            this.BTN_Mute.Name = "BTN_Mute";
            this.BTN_Mute.Size = new System.Drawing.Size(24, 24);
            this.BTN_Mute.TabIndex = 29;
            this.BTN_Mute.UseVisualStyleBackColor = true;
            this.BTN_Mute.Click += new System.EventHandler(this.BTN_Mute_Click);
            // 
            // TB_SongPosition
            // 
            this.TB_SongPosition.DrawHatch = false;
            this.TB_SongPosition.DrawValueString = false;
            this.TB_SongPosition.JumpToMouse = false;
            this.TB_SongPosition.Location = new System.Drawing.Point(395, 389);
            this.TB_SongPosition.Maximum = 100;
            this.TB_SongPosition.Minimum = 0;
            this.TB_SongPosition.MinimumSize = new System.Drawing.Size(37, 22);
            this.TB_SongPosition.Name = "TB_SongPosition";
            this.TB_SongPosition.P_OutLineColor = System.Drawing.Color.LightSeaGreen;
            this.TB_SongPosition.P_PipeBoarderHeight = 8;
            this.TB_SongPosition.P_ProgressColor1 = System.Drawing.Color.DarkSlateGray;
            this.TB_SongPosition.P_ProgressColor2 = System.Drawing.Color.Teal;
            this.TB_SongPosition.P_RoundEffect = 3;
            this.TB_SongPosition.P_ScrollerSize = new System.Drawing.Size(10, 20);
            this.TB_SongPosition.P_ToggleColor1 = System.Drawing.Color.Gold;
            this.TB_SongPosition.P_ToggleColor2 = System.Drawing.Color.OrangeRed;
            this.TB_SongPosition.Size = new System.Drawing.Size(372, 22);
            this.TB_SongPosition.TabIndex = 3;
            this.TB_SongPosition.Text = "iTalk_TrackBar21";
            this.TB_SongPosition.Value = 0;
            this.TB_SongPosition.ValueDivison = Your_AI.iTalk_TrackBar2.ValueDivisor.By1;
            this.TB_SongPosition.ValueToSet = 0F;
            this.TB_SongPosition.ValueChanged += new Your_AI.iTalk_TrackBar2.ValueChangedEventHandler(this.TB_SongPosition_ValueChanged);
            this.TB_SongPosition.Click += new System.EventHandler(this.TB_SongPosition_Click);
            // 
            // iTalk_TabControl1
            // 
            this.iTalk_TabControl1.Alignment = System.Windows.Forms.TabAlignment.Left;
            this.iTalk_TabControl1.BackColour = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.iTalk_TabControl1.Controls.Add(this.tabPage1);
            this.iTalk_TabControl1.Controls.Add(this.tabPage2);
            this.iTalk_TabControl1.Controls.Add(this.tabPage3);
            this.iTalk_TabControl1.Controls.Add(this.tabPage4);
            this.iTalk_TabControl1.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed;
            this.iTalk_TabControl1.Font = new System.Drawing.Font("Segoe UI Symbol", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.iTalk_TabControl1.ImageSize = new System.Drawing.Size(32, 32);
            this.iTalk_TabControl1.ItemSize = new System.Drawing.Size(44, 185);
            this.iTalk_TabControl1.Location = new System.Drawing.Point(0, 0);
            this.iTalk_TabControl1.Multiline = true;
            this.iTalk_TabControl1.Name = "iTalk_TabControl1";
            this.iTalk_TabControl1.SelectedIndex = 0;
            this.iTalk_TabControl1.SelectedTabBackColour = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.iTalk_TabControl1.SelectedTabFont = new System.Drawing.Font("Segoe UI Symbol", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.iTalk_TabControl1.SelectedTabSideLineColour = System.Drawing.Color.DimGray;
            this.iTalk_TabControl1.SelectedTabTextColour = System.Drawing.Color.White;
            this.iTalk_TabControl1.Size = new System.Drawing.Size(834, 354);
            this.iTalk_TabControl1.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.iTalk_TabControl1.TabBackgroundColour = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.iTalk_TabControl1.TabIndex = 0;
            this.iTalk_TabControl1.TabSeperatorLineColour = System.Drawing.Color.Black;
            this.iTalk_TabControl1.UnSelectedTabFont = new System.Drawing.Font("Segoe UI Symbol", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.iTalk_TabControl1.UnSelectedTabTextColour = System.Drawing.Color.White;
            this.iTalk_TabControl1.UseImages = false;
            this.iTalk_TabControl1.Click += new System.EventHandler(this.TabControl1_Click);
            this.iTalk_TabControl1.DragDrop += new System.Windows.Forms.DragEventHandler(this.MusicLibrary_DragDrop);
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.Transparent;
            this.tabPage1.Controls.Add(this.DGV_AllSongs);
            this.tabPage1.Location = new System.Drawing.Point(189, 4);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(0);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Size = new System.Drawing.Size(641, 346);
            this.tabPage1.TabIndex = 1;
            this.tabPage1.Text = "All Songs";
            // 
            // DGV_AllSongs
            // 
            this.DGV_AllSongs.AllowUserToAddRows = false;
            this.DGV_AllSongs.AllowUserToDeleteRows = false;
            this.DGV_AllSongs.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI Symbol", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.DGV_AllSongs.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.DGV_AllSongs.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.DGV_AllSongs.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.DGV_AllSongs.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.DGV_AllSongs.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
            this.DGV_AllSongs.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI Symbol", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DGV_AllSongs.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.DGV_AllSongs.ColumnHeadersHeight = 35;
            this.DGV_AllSongs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.DGV_AllSongs.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4,
            this.Column5});
            this.DGV_AllSongs.ContextMenuStrip = this.CMenu_DGV;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI Symbol", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DGV_AllSongs.DefaultCellStyle = dataGridViewCellStyle3;
            this.DGV_AllSongs.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.DGV_AllSongs.EnableHeadersVisualStyles = false;
            this.DGV_AllSongs.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.DGV_AllSongs.Location = new System.Drawing.Point(0, 0);
            this.DGV_AllSongs.MultiSelect = false;
            this.DGV_AllSongs.Name = "DGV_AllSongs";
            this.DGV_AllSongs.ReadOnly = true;
            this.DGV_AllSongs.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI Symbol", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DGV_AllSongs.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.DGV_AllSongs.RowHeadersVisible = false;
            this.DGV_AllSongs.RowHeadersWidth = 4;
            this.DGV_AllSongs.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI Symbol", 11.25F);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.DGV_AllSongs.RowsDefaultCellStyle = dataGridViewCellStyle5;
            this.DGV_AllSongs.RowTemplate.ErrorText = "Interface Error";
            this.DGV_AllSongs.RowTemplate.Height = 35;
            this.DGV_AllSongs.RowTemplate.ReadOnly = true;
            this.DGV_AllSongs.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.DGV_AllSongs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGV_AllSongs.ShowEditingIcon = false;
            this.DGV_AllSongs.Size = new System.Drawing.Size(640, 346);
            this.DGV_AllSongs.TabIndex = 1;
            this.DGV_AllSongs.DragDrop += new System.Windows.Forms.DragEventHandler(this.MusicLibrary_DragDrop);
            this.DGV_AllSongs.GiveFeedback += new System.Windows.Forms.GiveFeedbackEventHandler(this.DGV_AllSongs_GiveFeedback);
            this.DGV_AllSongs.DoubleClick += new System.EventHandler(this.DGV_DoubleClick);
            // 
            // Column1
            // 
            this.Column1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column1.HeaderText = "Title";
            this.Column1.MinimumWidth = 200;
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "File Location";
            this.Column2.MinimumWidth = 100;
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            this.Column2.Visible = false;
            // 
            // Column3
            // 
            this.Column3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column3.HeaderText = "Artist";
            this.Column3.MinimumWidth = 100;
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            // 
            // Column4
            // 
            this.Column4.HeaderText = "BPM";
            this.Column4.MinimumWidth = 45;
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            this.Column4.Width = 65;
            // 
            // Column5
            // 
            this.Column5.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Column5.HeaderText = "Length";
            this.Column5.MinimumWidth = 45;
            this.Column5.Name = "Column5";
            this.Column5.ReadOnly = true;
            this.Column5.Width = 78;
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.Color.Transparent;
            this.tabPage2.Controls.Add(this.DGV_Search);
            this.tabPage2.Controls.Add(this.TB_Search);
            this.tabPage2.Controls.Add(this.PI_SearchIndicated);
            this.tabPage2.Location = new System.Drawing.Point(189, 4);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Size = new System.Drawing.Size(641, 346);
            this.tabPage2.TabIndex = 2;
            this.tabPage2.Text = "Search";
            // 
            // DGV_Search
            // 
            this.DGV_Search.AllowUserToAddRows = false;
            this.DGV_Search.AllowUserToDeleteRows = false;
            this.DGV_Search.AllowUserToResizeRows = false;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI Symbol", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.DGV_Search.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle6;
            this.DGV_Search.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.ColumnHeader;
            this.DGV_Search.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            this.DGV_Search.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.DGV_Search.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.DGV_Search.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.DGV_Search.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
            this.DGV_Search.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Segoe UI Symbol", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DGV_Search.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.DGV_Search.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGV_Search.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.Column6,
            this.Column7,
            this.Column8});
            this.DGV_Search.ContextMenuStrip = this.CMenu_DGV;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Segoe UI Symbol", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DGV_Search.DefaultCellStyle = dataGridViewCellStyle8;
            this.DGV_Search.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.DGV_Search.EnableHeadersVisualStyles = false;
            this.DGV_Search.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.DGV_Search.Location = new System.Drawing.Point(0, 36);
            this.DGV_Search.MultiSelect = false;
            this.DGV_Search.Name = "DGV_Search";
            this.DGV_Search.ReadOnly = true;
            this.DGV_Search.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Segoe UI Symbol", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DGV_Search.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
            this.DGV_Search.RowHeadersVisible = false;
            this.DGV_Search.RowHeadersWidth = 4;
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Segoe UI Symbol", 11.25F);
            dataGridViewCellStyle10.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.DGV_Search.RowsDefaultCellStyle = dataGridViewCellStyle10;
            this.DGV_Search.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGV_Search.ShowEditingIcon = false;
            this.DGV_Search.Size = new System.Drawing.Size(641, 310);
            this.DGV_Search.TabIndex = 4;
            this.DGV_Search.DoubleClick += new System.EventHandler(this.DGV_Search_DoubleClick);
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn3.HeaderText = "Title";
            this.dataGridViewTextBoxColumn3.MinimumWidth = 200;
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.HeaderText = "File Location";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.ReadOnly = true;
            this.dataGridViewTextBoxColumn4.Visible = false;
            this.dataGridViewTextBoxColumn4.Width = 117;
            // 
            // Column6
            // 
            this.Column6.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column6.HeaderText = "Artist";
            this.Column6.MinimumWidth = 150;
            this.Column6.Name = "Column6";
            this.Column6.ReadOnly = true;
            // 
            // Column7
            // 
            this.Column7.HeaderText = "BPM";
            this.Column7.Name = "Column7";
            this.Column7.ReadOnly = true;
            this.Column7.Width = 63;
            // 
            // Column8
            // 
            this.Column8.HeaderText = "Length";
            this.Column8.Name = "Column8";
            this.Column8.ReadOnly = true;
            this.Column8.Width = 78;
            // 
            // TB_Search
            // 
            this.TB_Search.BackColor = System.Drawing.Color.LightSeaGreen;
            this.TB_Search.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.TB_Search.Font = new System.Drawing.Font("Segoe UI Symbol", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TB_Search.ForeColor = System.Drawing.Color.White;
            this.TB_Search.Location = new System.Drawing.Point(0, 3);
            this.TB_Search.Name = "TB_Search";
            this.TB_Search.Size = new System.Drawing.Size(604, 26);
            this.TB_Search.TabIndex = 0;
            // 
            // PI_SearchIndicated
            // 
            this.PI_SearchIndicated.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.PI_SearchIndicated.Location = new System.Drawing.Point(608, 3);
            this.PI_SearchIndicated.MinimumSize = new System.Drawing.Size(10, 10);
            this.PI_SearchIndicated.Name = "PI_SearchIndicated";
            this.PI_SearchIndicated.P_AnimationColor = System.Drawing.Color.LightCyan;
            this.PI_SearchIndicated.P_AnimationSpeed = 100;
            this.PI_SearchIndicated.P_BaseColor = System.Drawing.Color.DarkCyan;
            this.PI_SearchIndicated.PointSize = new System.Drawing.Size(5, 5);
            this.PI_SearchIndicated.Size = new System.Drawing.Size(49, 49);
            this.PI_SearchIndicated.StartingpointLocation = new System.Drawing.Point(19, 19);
            this.PI_SearchIndicated.TabIndex = 3;
            this.PI_SearchIndicated.Text = "Searching";
            // 
            // tabPage3
            // 
            this.tabPage3.BackColor = System.Drawing.Color.Transparent;
            this.tabPage3.Controls.Add(this.DGV_DisabledSongs);
            this.tabPage3.Font = new System.Drawing.Font("Segoe UI Symbol", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabPage3.Location = new System.Drawing.Point(189, 4);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(641, 346);
            this.tabPage3.TabIndex = 3;
            this.tabPage3.Text = "Disabled Songs";
            // 
            // DGV_DisabledSongs
            // 
            this.DGV_DisabledSongs.AllowUserToAddRows = false;
            this.DGV_DisabledSongs.AllowUserToDeleteRows = false;
            this.DGV_DisabledSongs.AllowUserToResizeRows = false;
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Segoe UI Symbol", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle11.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.DGV_DisabledSongs.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle11;
            this.DGV_DisabledSongs.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.DGV_DisabledSongs.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.DGV_DisabledSongs.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.DGV_DisabledSongs.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
            this.DGV_DisabledSongs.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Segoe UI Symbol", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle12.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DGV_DisabledSongs.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle12;
            this.DGV_DisabledSongs.ColumnHeadersHeight = 35;
            this.DGV_DisabledSongs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.DGV_DisabledSongs.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn7,
            this.dataGridViewTextBoxColumn6,
            this.dataGridViewTextBoxColumn8,
            this.dataGridViewTextBoxColumn9});
            this.DGV_DisabledSongs.ContextMenuStrip = this.CMenu_DGV_Disabled;
            dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle13.BackColor = System.Drawing.Color.Turquoise;
            dataGridViewCellStyle13.Font = new System.Drawing.Font("Segoe UI Symbol", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle13.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle13.SelectionBackColor = System.Drawing.Color.MediumTurquoise;
            dataGridViewCellStyle13.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle13.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DGV_DisabledSongs.DefaultCellStyle = dataGridViewCellStyle13;
            this.DGV_DisabledSongs.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.DGV_DisabledSongs.EnableHeadersVisualStyles = false;
            this.DGV_DisabledSongs.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.DGV_DisabledSongs.Location = new System.Drawing.Point(0, 0);
            this.DGV_DisabledSongs.MultiSelect = false;
            this.DGV_DisabledSongs.Name = "DGV_DisabledSongs";
            this.DGV_DisabledSongs.ReadOnly = true;
            this.DGV_DisabledSongs.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle14.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            dataGridViewCellStyle14.Font = new System.Drawing.Font("Segoe UI Symbol", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle14.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle14.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            dataGridViewCellStyle14.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DGV_DisabledSongs.RowHeadersDefaultCellStyle = dataGridViewCellStyle14;
            this.DGV_DisabledSongs.RowHeadersVisible = false;
            this.DGV_DisabledSongs.RowHeadersWidth = 4;
            this.DGV_DisabledSongs.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dataGridViewCellStyle15.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            dataGridViewCellStyle15.Font = new System.Drawing.Font("Segoe UI Symbol", 11.25F);
            dataGridViewCellStyle15.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle15.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.DGV_DisabledSongs.RowsDefaultCellStyle = dataGridViewCellStyle15;
            this.DGV_DisabledSongs.RowTemplate.ErrorText = "Interface Error";
            this.DGV_DisabledSongs.RowTemplate.Height = 35;
            this.DGV_DisabledSongs.RowTemplate.ReadOnly = true;
            this.DGV_DisabledSongs.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.DGV_DisabledSongs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGV_DisabledSongs.ShowEditingIcon = false;
            this.DGV_DisabledSongs.Size = new System.Drawing.Size(641, 346);
            this.DGV_DisabledSongs.TabIndex = 3;
            this.DGV_DisabledSongs.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.DGV_DisabledSongs_MouseDoubleClick);
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn5.HeaderText = "Title";
            this.dataGridViewTextBoxColumn5.MinimumWidth = 200;
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn7
            // 
            this.dataGridViewTextBoxColumn7.HeaderText = "File Location";
            this.dataGridViewTextBoxColumn7.MinimumWidth = 100;
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            this.dataGridViewTextBoxColumn7.ReadOnly = true;
            this.dataGridViewTextBoxColumn7.Visible = false;
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn6.HeaderText = "Artist";
            this.dataGridViewTextBoxColumn6.MinimumWidth = 100;
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            this.dataGridViewTextBoxColumn6.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn8
            // 
            this.dataGridViewTextBoxColumn8.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.dataGridViewTextBoxColumn8.HeaderText = "BPM";
            this.dataGridViewTextBoxColumn8.MinimumWidth = 45;
            this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            this.dataGridViewTextBoxColumn8.ReadOnly = true;
            this.dataGridViewTextBoxColumn8.Width = 63;
            // 
            // dataGridViewTextBoxColumn9
            // 
            this.dataGridViewTextBoxColumn9.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.dataGridViewTextBoxColumn9.HeaderText = "Length";
            this.dataGridViewTextBoxColumn9.MinimumWidth = 45;
            this.dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            this.dataGridViewTextBoxColumn9.ReadOnly = true;
            this.dataGridViewTextBoxColumn9.Width = 78;
            // 
            // tabPage4
            // 
            this.tabPage4.AutoScroll = true;
            this.tabPage4.AutoScrollMinSize = new System.Drawing.Size(0, 660);
            this.tabPage4.BackColor = System.Drawing.Color.Transparent;
            this.tabPage4.Controls.Add(this.BTN_AddAssociatedFileExtentions);
            this.tabPage4.Controls.Add(this.BTN_AddRemoveBegginigs);
            this.tabPage4.Controls.Add(this.BTN_AddRemoveBits);
            this.tabPage4.Controls.Add(this.label1);
            this.tabPage4.Controls.Add(this.DGV_RemoveFromBeginging);
            this.tabPage4.Controls.Add(this.DGV_RemoveFromSongTitle);
            this.tabPage4.Controls.Add(this.BTN_Add_MusicFolder);
            this.tabPage4.Controls.Add(this.DGV_LibFolders);
            this.tabPage4.Controls.Add(this.DGV_Exts);
            this.tabPage4.Cursor = System.Windows.Forms.Cursors.Default;
            this.tabPage4.ForeColor = System.Drawing.Color.White;
            this.tabPage4.Location = new System.Drawing.Point(189, 4);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Size = new System.Drawing.Size(641, 346);
            this.tabPage4.TabIndex = 4;
            this.tabPage4.Text = "Settings";
            // 
            // BTN_AddAssociatedFileExtentions
            // 
            this.BTN_AddAssociatedFileExtentions.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_AddAssociatedFileExtentions.Location = new System.Drawing.Point(265, 450);
            this.BTN_AddAssociatedFileExtentions.Name = "BTN_AddAssociatedFileExtentions";
            this.BTN_AddAssociatedFileExtentions.Size = new System.Drawing.Size(32, 32);
            this.BTN_AddAssociatedFileExtentions.TabIndex = 53;
            this.BTN_AddAssociatedFileExtentions.Text = "+";
            this.BTN_AddAssociatedFileExtentions.UseVisualStyleBackColor = true;
            this.BTN_AddAssociatedFileExtentions.Click += new System.EventHandler(this.BTN_AddAssociatedFileExtentions_Click);
            // 
            // BTN_AddRemoveBegginigs
            // 
            this.BTN_AddRemoveBegginigs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_AddRemoveBegginigs.Location = new System.Drawing.Point(589, 181);
            this.BTN_AddRemoveBegginigs.Name = "BTN_AddRemoveBegginigs";
            this.BTN_AddRemoveBegginigs.Size = new System.Drawing.Size(32, 32);
            this.BTN_AddRemoveBegginigs.TabIndex = 52;
            this.BTN_AddRemoveBegginigs.Text = "+";
            this.BTN_AddRemoveBegginigs.UseVisualStyleBackColor = true;
            this.BTN_AddRemoveBegginigs.Click += new System.EventHandler(this.BTN_AddRemoveBegginigs_Click);
            // 
            // BTN_AddRemoveBits
            // 
            this.BTN_AddRemoveBits.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_AddRemoveBits.Location = new System.Drawing.Point(265, 181);
            this.BTN_AddRemoveBits.Name = "BTN_AddRemoveBits";
            this.BTN_AddRemoveBits.Size = new System.Drawing.Size(32, 32);
            this.BTN_AddRemoveBits.TabIndex = 51;
            this.BTN_AddRemoveBits.Text = "+";
            this.BTN_AddRemoveBits.UseVisualStyleBackColor = true;
            this.BTN_AddRemoveBits.Click += new System.EventHandler(this.BTN_AddRemoveBits_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Symbol", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(-5, 417);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(185, 30);
            this.label1.TabIndex = 50;
            this.label1.Text = "Advanced Settings";
            // 
            // DGV_RemoveFromBeginging
            // 
            this.DGV_RemoveFromBeginging.AllowUserToResizeRows = false;
            dataGridViewCellStyle16.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            dataGridViewCellStyle16.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle16.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            dataGridViewCellStyle16.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.DGV_RemoveFromBeginging.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle16;
            this.DGV_RemoveFromBeginging.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.DGV_RemoveFromBeginging.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle17.BackColor = System.Drawing.Color.Black;
            dataGridViewCellStyle17.Font = new System.Drawing.Font("Segoe UI Symbol", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle17.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle17.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(22)))), ((int)(((byte)(22)))));
            dataGridViewCellStyle17.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle17.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DGV_RemoveFromBeginging.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle17;
            this.DGV_RemoveFromBeginging.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGV_RemoveFromBeginging.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn10,
            this.dataGridViewButtonColumn3});
            this.DGV_RemoveFromBeginging.EnableHeadersVisualStyles = false;
            this.DGV_RemoveFromBeginging.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.DGV_RemoveFromBeginging.Location = new System.Drawing.Point(306, 181);
            this.DGV_RemoveFromBeginging.Name = "DGV_RemoveFromBeginging";
            this.DGV_RemoveFromBeginging.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle19.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle19.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            dataGridViewCellStyle19.Font = new System.Drawing.Font("Segoe UI Symbol", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle19.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle19.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            dataGridViewCellStyle19.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle19.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DGV_RemoveFromBeginging.RowHeadersDefaultCellStyle = dataGridViewCellStyle19;
            this.DGV_RemoveFromBeginging.RowHeadersWidth = 25;
            dataGridViewCellStyle20.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            dataGridViewCellStyle20.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle20.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            dataGridViewCellStyle20.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.DGV_RemoveFromBeginging.RowsDefaultCellStyle = dataGridViewCellStyle20;
            this.DGV_RemoveFromBeginging.RowTemplate.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.DGV_RemoveFromBeginging.Size = new System.Drawing.Size(283, 216);
            this.DGV_RemoveFromBeginging.TabIndex = 49;
            this.DGV_RemoveFromBeginging.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGV_RemoveFromBeginging_CellContentClick);
            this.DGV_RemoveFromBeginging.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGV_RemoveFromBeginging_CellEndEdit);
            this.DGV_RemoveFromBeginging.UserAddedRow += new System.Windows.Forms.DataGridViewRowEventHandler(this.DGV_RemoveFromBeginging_UserAddedRow);
            // 
            // dataGridViewTextBoxColumn10
            // 
            this.dataGridViewTextBoxColumn10.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn10.HeaderText = "Remove these bits from the beggining of the media titles";
            this.dataGridViewTextBoxColumn10.MinimumWidth = 100;
            this.dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
            // 
            // dataGridViewButtonColumn3
            // 
            this.dataGridViewButtonColumn3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle18.BackColor = System.Drawing.Color.Turquoise;
            dataGridViewCellStyle18.SelectionBackColor = System.Drawing.Color.DarkTurquoise;
            this.dataGridViewButtonColumn3.DefaultCellStyle = dataGridViewCellStyle18;
            this.dataGridViewButtonColumn3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.dataGridViewButtonColumn3.HeaderText = "";
            this.dataGridViewButtonColumn3.Name = "dataGridViewButtonColumn3";
            this.dataGridViewButtonColumn3.Text = "Delete";
            this.dataGridViewButtonColumn3.Width = 24;
            // 
            // DGV_RemoveFromSongTitle
            // 
            this.DGV_RemoveFromSongTitle.AllowUserToResizeRows = false;
            dataGridViewCellStyle21.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            dataGridViewCellStyle21.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle21.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            dataGridViewCellStyle21.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.DGV_RemoveFromSongTitle.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle21;
            this.DGV_RemoveFromSongTitle.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.DGV_RemoveFromSongTitle.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle22.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle22.BackColor = System.Drawing.Color.Black;
            dataGridViewCellStyle22.Font = new System.Drawing.Font("Segoe UI Symbol", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle22.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle22.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(22)))), ((int)(((byte)(22)))));
            dataGridViewCellStyle22.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle22.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DGV_RemoveFromSongTitle.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle22;
            this.DGV_RemoveFromSongTitle.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGV_RemoveFromSongTitle.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewButtonColumn2});
            this.DGV_RemoveFromSongTitle.EnableHeadersVisualStyles = false;
            this.DGV_RemoveFromSongTitle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.DGV_RemoveFromSongTitle.Location = new System.Drawing.Point(0, 181);
            this.DGV_RemoveFromSongTitle.Name = "DGV_RemoveFromSongTitle";
            this.DGV_RemoveFromSongTitle.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle24.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle24.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            dataGridViewCellStyle24.Font = new System.Drawing.Font("Segoe UI Symbol", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle24.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle24.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            dataGridViewCellStyle24.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle24.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DGV_RemoveFromSongTitle.RowHeadersDefaultCellStyle = dataGridViewCellStyle24;
            this.DGV_RemoveFromSongTitle.RowHeadersWidth = 25;
            dataGridViewCellStyle25.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            dataGridViewCellStyle25.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle25.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            dataGridViewCellStyle25.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.DGV_RemoveFromSongTitle.RowsDefaultCellStyle = dataGridViewCellStyle25;
            this.DGV_RemoveFromSongTitle.RowTemplate.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.DGV_RemoveFromSongTitle.Size = new System.Drawing.Size(264, 216);
            this.DGV_RemoveFromSongTitle.TabIndex = 47;
            this.DGV_RemoveFromSongTitle.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGV_RemoveFromSongTitle_CellContentClick);
            this.DGV_RemoveFromSongTitle.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGV_RemoveFromSongTitle_CellEndEdit);
            this.DGV_RemoveFromSongTitle.UserAddedRow += new System.Windows.Forms.DataGridViewRowEventHandler(this.DGV_RemoveFromSongTitle_UserAddedRow);
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn2.HeaderText = "Remove bits from Media Titles";
            this.dataGridViewTextBoxColumn2.MinimumWidth = 100;
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // dataGridViewButtonColumn2
            // 
            this.dataGridViewButtonColumn2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewCellStyle23.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle23.BackColor = System.Drawing.Color.Turquoise;
            dataGridViewCellStyle23.SelectionBackColor = System.Drawing.Color.DarkTurquoise;
            this.dataGridViewButtonColumn2.DefaultCellStyle = dataGridViewCellStyle23;
            this.dataGridViewButtonColumn2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.dataGridViewButtonColumn2.HeaderText = "";
            this.dataGridViewButtonColumn2.Name = "dataGridViewButtonColumn2";
            this.dataGridViewButtonColumn2.Text = "Delete";
            this.dataGridViewButtonColumn2.Width = 24;
            // 
            // BTN_Add_MusicFolder
            // 
            this.BTN_Add_MusicFolder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_Add_MusicFolder.Location = new System.Drawing.Point(562, 0);
            this.BTN_Add_MusicFolder.Name = "BTN_Add_MusicFolder";
            this.BTN_Add_MusicFolder.Size = new System.Drawing.Size(32, 32);
            this.BTN_Add_MusicFolder.TabIndex = 45;
            this.BTN_Add_MusicFolder.Text = "+";
            this.BTN_Add_MusicFolder.UseVisualStyleBackColor = true;
            this.BTN_Add_MusicFolder.Click += new System.EventHandler(this.BTN_Add_MusicFolder_Click);
            // 
            // DGV_LibFolders
            // 
            this.DGV_LibFolders.AllowUserToResizeRows = false;
            dataGridViewCellStyle26.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            dataGridViewCellStyle26.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.DGV_LibFolders.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle26;
            this.DGV_LibFolders.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.DGV_LibFolders.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
            this.DGV_LibFolders.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle27.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle27.BackColor = System.Drawing.Color.Black;
            dataGridViewCellStyle27.Font = new System.Drawing.Font("Segoe UI Symbol", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle27.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle27.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            dataGridViewCellStyle27.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle27.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DGV_LibFolders.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle27;
            this.DGV_LibFolders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGV_LibFolders.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewButtonColumn1});
            this.DGV_LibFolders.EnableHeadersVisualStyles = false;
            this.DGV_LibFolders.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.DGV_LibFolders.Location = new System.Drawing.Point(0, 0);
            this.DGV_LibFolders.Name = "DGV_LibFolders";
            this.DGV_LibFolders.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle29.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle29.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            dataGridViewCellStyle29.Font = new System.Drawing.Font("Segoe UI Symbol", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle29.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle29.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            dataGridViewCellStyle29.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle29.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DGV_LibFolders.RowHeadersDefaultCellStyle = dataGridViewCellStyle29;
            this.DGV_LibFolders.RowHeadersVisible = false;
            this.DGV_LibFolders.RowHeadersWidth = 25;
            dataGridViewCellStyle30.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            dataGridViewCellStyle30.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle30.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            dataGridViewCellStyle30.SelectionForeColor = System.Drawing.Color.White;
            this.DGV_LibFolders.RowsDefaultCellStyle = dataGridViewCellStyle30;
            this.DGV_LibFolders.RowTemplate.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.DGV_LibFolders.Size = new System.Drawing.Size(556, 162);
            this.DGV_LibFolders.TabIndex = 5;
            this.DGV_LibFolders.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGV_LibFolders_CellContentClick);
            this.DGV_LibFolders.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGV_LibFolders_CellEndEdit);
            this.DGV_LibFolders.UserAddedRow += new System.Windows.Forms.DataGridViewRowEventHandler(this.DGV_LibFolders_UserAddedRow);
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn1.HeaderText = "Music Library Folders";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 300;
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            // 
            // dataGridViewButtonColumn1
            // 
            this.dataGridViewButtonColumn1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewCellStyle28.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle28.BackColor = System.Drawing.Color.Turquoise;
            dataGridViewCellStyle28.SelectionBackColor = System.Drawing.Color.DarkTurquoise;
            this.dataGridViewButtonColumn1.DefaultCellStyle = dataGridViewCellStyle28;
            this.dataGridViewButtonColumn1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.dataGridViewButtonColumn1.HeaderText = "";
            this.dataGridViewButtonColumn1.Name = "dataGridViewButtonColumn1";
            this.dataGridViewButtonColumn1.Text = "Delete";
            this.dataGridViewButtonColumn1.Width = 24;
            // 
            // DGV_Exts
            // 
            this.DGV_Exts.AllowUserToResizeRows = false;
            dataGridViewCellStyle31.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            dataGridViewCellStyle31.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle31.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            dataGridViewCellStyle31.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.DGV_Exts.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle31;
            this.DGV_Exts.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.DGV_Exts.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle32.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle32.BackColor = System.Drawing.Color.Black;
            dataGridViewCellStyle32.Font = new System.Drawing.Font("Segoe UI Symbol", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle32.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle32.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(22)))), ((int)(((byte)(22)))));
            dataGridViewCellStyle32.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle32.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DGV_Exts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle32;
            this.DGV_Exts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGV_Exts.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column9,
            this.Column10});
            this.DGV_Exts.EnableHeadersVisualStyles = false;
            this.DGV_Exts.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.DGV_Exts.Location = new System.Drawing.Point(0, 450);
            this.DGV_Exts.Name = "DGV_Exts";
            this.DGV_Exts.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle34.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle34.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            dataGridViewCellStyle34.Font = new System.Drawing.Font("Segoe UI Symbol", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle34.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle34.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            dataGridViewCellStyle34.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle34.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DGV_Exts.RowHeadersDefaultCellStyle = dataGridViewCellStyle34;
            this.DGV_Exts.RowHeadersVisible = false;
            this.DGV_Exts.RowHeadersWidth = 25;
            dataGridViewCellStyle35.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            dataGridViewCellStyle35.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle35.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            dataGridViewCellStyle35.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.DGV_Exts.RowsDefaultCellStyle = dataGridViewCellStyle35;
            this.DGV_Exts.RowTemplate.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.DGV_Exts.Size = new System.Drawing.Size(264, 207);
            this.DGV_Exts.TabIndex = 3;
            this.DGV_Exts.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGV_Exts_CellContentClick);
            this.DGV_Exts.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGV_Exts_CellEndEdit);
            this.DGV_Exts.UserAddedRow += new System.Windows.Forms.DataGridViewRowEventHandler(this.DGV_Exts_UserAddedRow);
            // 
            // Column9
            // 
            this.Column9.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column9.HeaderText = "Associated File Extensions For Music";
            this.Column9.MinimumWidth = 100;
            this.Column9.Name = "Column9";
            // 
            // Column10
            // 
            dataGridViewCellStyle33.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle33.BackColor = System.Drawing.Color.Turquoise;
            dataGridViewCellStyle33.SelectionBackColor = System.Drawing.Color.DarkTurquoise;
            this.Column10.DefaultCellStyle = dataGridViewCellStyle33;
            this.Column10.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Column10.HeaderText = "";
            this.Column10.Name = "Column10";
            this.Column10.Text = "Delete";
            this.Column10.Width = 55;
            // 
            // MusicLibrary
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(834, 441);
            this.Controls.Add(this.TB_CP_CurrentSongArtist);
            this.Controls.Add(this.L_TotalTime);
            this.Controls.Add(this.TB_SongUrl);
            this.Controls.Add(this.PB_CP_CurrentSongImage);
            this.Controls.Add(this.TB_SongTitle);
            this.Controls.Add(this.TB_SongPosition);
            this.Controls.Add(this.L_CurrentTime);
            this.Controls.Add(this.BTN_PlayPause);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.BTN_Next);
            this.Controls.Add(this.BTN_Previous);
            this.Controls.Add(this.TB_Volume);
            this.Controls.Add(this.BTN_Shuffle);
            this.Controls.Add(this.BTN_DecreaseVolume);
            this.Controls.Add(this.BTN_IncreaseVolume);
            this.Controls.Add(this.BTN_Mute);
            this.Controls.Add(this.iTalk_TabControl1);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "MusicLibrary";
            this.Text = "Music Library";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MusicLibrary_FormClosing);
            this.DragDrop += new System.Windows.Forms.DragEventHandler(this.MusicLibrary_DragDrop);
            ((System.ComponentModel.ISupportInitialize)(this.TB_Volume)).EndInit();
            this.panel1.ResumeLayout(false);
            this.P_RefreshIndicator.ResumeLayout(false);
            this.CMenu_Playing.ResumeLayout(false);
            this.CMenu_DGV.ResumeLayout(false);
            this.CMenu_DGV_Disabled.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.PB_CP_CurrentSongImage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.BTN_PlayPause)).EndInit();
            this.iTalk_TabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DGV_AllSongs)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_Search)).EndInit();
            this.tabPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DGV_DisabledSongs)).EndInit();
            this.tabPage4.ResumeLayout(false);
            this.tabPage4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_RemoveFromBeginging)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_RemoveFromSongTitle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_LibFolders)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_Exts)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private iTalk_TabControl iTalk_TabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.TextBox TB_Search;
        private System.Windows.Forms.Button BTN_Shuffle;
        private System.Windows.Forms.Button BTN_DecreaseVolume;
        private System.Windows.Forms.Button BTN_IncreaseVolume;
        private System.Windows.Forms.Button BTN_Mute;
        private System.Windows.Forms.Button BTN_Previous;
        private System.Windows.Forms.Button BTN_Next;
        private System.Windows.Forms.TrackBar TB_Volume;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox BTN_PlayPause;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label L_CurrentTime;
        private iTalk_TrackBar2 TB_SongPosition;
        private System.Windows.Forms.TextBox TB_SongTitle;
        private System.Windows.Forms.TextBox TB_SongUrl;
        private iTalk_ProgressIndicator PI_SearchIndicated;
        private System.Windows.Forms.TextBox L_TotalTime;
        private System.Windows.Forms.ContextMenuStrip CMenu_DGV;
        private System.Windows.Forms.ToolStripMenuItem DGV_All_Play_MenuItem16;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem17;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem18;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem19;
        private System.Windows.Forms.ToolStripMenuItem OpenFileFolder;
        private System.Windows.Forms.DataGridView DGV_Search;
        private System.Windows.Forms.DataGridView DGV_AllSongs;
        private System.Windows.Forms.ContextMenuStrip CMenu_DGV_Disabled;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem4;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem5;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem6;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem Rename;
        private System.Windows.Forms.DataGridView DGV_DisabledSongs;
        private System.Windows.Forms.ContextMenuStrip CMenu_Playing;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem8;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem9;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem10;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem11;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem12;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem13;
        private System.Windows.Forms.Button BTN_RescanLibaries;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private System.Windows.Forms.DataGridView DGV_Exts;
        private System.Windows.Forms.DataGridView DGV_LibFolders;
        private System.Windows.Forms.Button BTN_Add_MusicFolder;
        public System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column7;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column8;
        private System.Windows.Forms.DataGridView DGV_RemoveFromBeginging;
        private System.Windows.Forms.DataGridView DGV_RemoveFromSongTitle;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem14;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem7;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem15;
        private System.Windows.Forms.ToolStripMenuItem startToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem starToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem starToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem starToolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem starToolStripMenuItem3;
        private System.Windows.Forms.TextBox TB_CP_CurrentSongArtist;
        private System.Windows.Forms.PictureBox PB_CP_CurrentSongImage;
        private System.Windows.Forms.Label label1;
        private iTalk_ProgressIndicator PI_RefreshingLibraries;
        private System.Windows.Forms.Button BTN_AddRemoveBegginigs;
        private System.Windows.Forms.Button BTN_AddRemoveBits;
        private System.Windows.Forms.Button BTN_AddAssociatedFileExtentions;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column9;
        private System.Windows.Forms.DataGridViewButtonColumn Column10;
        private System.Windows.Forms.Panel P_RefreshIndicator;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;
        private System.Windows.Forms.DataGridViewButtonColumn dataGridViewButtonColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewButtonColumn dataGridViewButtonColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewButtonColumn dataGridViewButtonColumn1;
    }
}