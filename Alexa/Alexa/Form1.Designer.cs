namespace Your_AI
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.TB_SongName = new System.Windows.Forms.TextBox();
            this.CTM_F1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.disableAllAudioInputToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.typeInCommandsDoubleClickToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.Timer_Forms = new System.Windows.Forms.Timer(this.components);
            this.P_Settings = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.P_Tools = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.TB_SongArtist = new System.Windows.Forms.TextBox();
            this.P_Music = new System.Windows.Forms.Panel();
            this.PB_1 = new Your_AI.CircleUI();
            this.PB_Button_Close = new Your_AI.iTalk_ProgressBar();
            this.PB_Button_Minimize = new Your_AI.iTalk_ProgressBar();
            this.PB_Button_Settings = new Your_AI.iTalk_ProgressBar();
            this.PB_Button_Tools = new Your_AI.iTalk_ProgressBar();
            this.BTN_IncreaseVolume = new System.Windows.Forms.Button();
            this.BTN_Mute = new System.Windows.Forms.Button();
            this.BTN_Next = new System.Windows.Forms.Button();
            this.BTN_PlayPause = new System.Windows.Forms.Button();
            this.BTN_DecreaseVolume = new System.Windows.Forms.Button();
            this.BTN_Previous = new System.Windows.Forms.Button();
            this.BTN_MusicLibrary = new System.Windows.Forms.Button();
            this.BTN_Shuffle = new System.Windows.Forms.Button();
            this.BTN_Settings = new System.Windows.Forms.Button();
            this.BTN_AddCommand = new System.Windows.Forms.Button();
            this.BTN_CmdSettings = new System.Windows.Forms.Button();
            this.BTN_Dictate = new System.Windows.Forms.Button();
            this.CTM_F1.SuspendLayout();
            this.P_Settings.SuspendLayout();
            this.P_Tools.SuspendLayout();
            this.P_Music.SuspendLayout();
            this.SuspendLayout();
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 700;
            this.timer1.Tick += new System.EventHandler(this.Timer1_tick);
            // 
            // TB_SongName
            // 
            this.TB_SongName.BackColor = System.Drawing.Color.Gray;
            this.TB_SongName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.TB_SongName.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.TB_SongName.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.TB_SongName.ForeColor = System.Drawing.Color.OrangeRed;
            this.TB_SongName.Location = new System.Drawing.Point(59, 0);
            this.TB_SongName.Name = "TB_SongName";
            this.TB_SongName.ReadOnly = true;
            this.TB_SongName.ShortcutsEnabled = false;
            this.TB_SongName.Size = new System.Drawing.Size(244, 25);
            this.TB_SongName.TabIndex = 17;
            // 
            // CTM_F1
            // 
            this.CTM_F1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.CTM_F1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.disableAllAudioInputToolStripMenuItem,
            this.typeInCommandsDoubleClickToolStripMenuItem});
            this.CTM_F1.Name = "CTM_F1";
            this.CTM_F1.ShowImageMargin = false;
            this.CTM_F1.Size = new System.Drawing.Size(231, 48);
            this.CTM_F1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.CTM_F1_ItemClicked);
            // 
            // disableAllAudioInputToolStripMenuItem
            // 
            this.disableAllAudioInputToolStripMenuItem.ForeColor = System.Drawing.Color.OrangeRed;
            this.disableAllAudioInputToolStripMenuItem.Name = "disableAllAudioInputToolStripMenuItem";
            this.disableAllAudioInputToolStripMenuItem.Size = new System.Drawing.Size(230, 22);
            this.disableAllAudioInputToolStripMenuItem.Text = "Disable All Audio Input";
            // 
            // typeInCommandsDoubleClickToolStripMenuItem
            // 
            this.typeInCommandsDoubleClickToolStripMenuItem.ForeColor = System.Drawing.Color.OrangeRed;
            this.typeInCommandsDoubleClickToolStripMenuItem.Name = "typeInCommandsDoubleClickToolStripMenuItem";
            this.typeInCommandsDoubleClickToolStripMenuItem.Size = new System.Drawing.Size(230, 22);
            this.typeInCommandsDoubleClickToolStripMenuItem.Text = "Type In Commands (Double Click)";
            // 
            // Timer_Forms
            // 
            this.Timer_Forms.Enabled = true;
            this.Timer_Forms.Interval = 600;
            this.Timer_Forms.Tick += new System.EventHandler(this.Timer_Forms_Tick);
            // 
            // P_Settings
            // 
            this.P_Settings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.P_Settings.Controls.Add(this.BTN_Settings);
            this.P_Settings.Controls.Add(this.BTN_AddCommand);
            this.P_Settings.Controls.Add(this.BTN_CmdSettings);
            this.P_Settings.Controls.Add(this.label1);
            this.P_Settings.Location = new System.Drawing.Point(62, 110);
            this.P_Settings.Name = "P_Settings";
            this.P_Settings.Size = new System.Drawing.Size(200, 100);
            this.P_Settings.TabIndex = 18;
            this.P_Settings.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Symbol", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(15, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(79, 25);
            this.label1.TabIndex = 14;
            this.label1.Text = "Settings";
            // 
            // P_Tools
            // 
            this.P_Tools.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.P_Tools.Controls.Add(this.BTN_Dictate);
            this.P_Tools.Controls.Add(this.label2);
            this.P_Tools.Location = new System.Drawing.Point(638, 110);
            this.P_Tools.Name = "P_Tools";
            this.P_Tools.Size = new System.Drawing.Size(200, 100);
            this.P_Tools.TabIndex = 20;
            this.P_Tools.Visible = false;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Segoe UI Symbol", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(15, 10);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(57, 25);
            this.label2.TabIndex = 15;
            this.label2.Text = "Tools";
            // 
            // TB_SongArtist
            // 
            this.TB_SongArtist.BackColor = System.Drawing.Color.Gray;
            this.TB_SongArtist.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.TB_SongArtist.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.TB_SongArtist.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.TB_SongArtist.ForeColor = System.Drawing.Color.OrangeRed;
            this.TB_SongArtist.Location = new System.Drawing.Point(59, 29);
            this.TB_SongArtist.Name = "TB_SongArtist";
            this.TB_SongArtist.ReadOnly = true;
            this.TB_SongArtist.ShortcutsEnabled = false;
            this.TB_SongArtist.Size = new System.Drawing.Size(244, 25);
            this.TB_SongArtist.TabIndex = 18;
            // 
            // P_Music
            // 
            this.P_Music.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.P_Music.Controls.Add(this.BTN_IncreaseVolume);
            this.P_Music.Controls.Add(this.BTN_Mute);
            this.P_Music.Controls.Add(this.BTN_Next);
            this.P_Music.Controls.Add(this.BTN_PlayPause);
            this.P_Music.Controls.Add(this.BTN_DecreaseVolume);
            this.P_Music.Controls.Add(this.BTN_Previous);
            this.P_Music.Controls.Add(this.TB_SongArtist);
            this.P_Music.Controls.Add(this.BTN_MusicLibrary);
            this.P_Music.Controls.Add(this.BTN_Shuffle);
            this.P_Music.Controls.Add(this.TB_SongName);
            this.P_Music.Location = new System.Drawing.Point(166, 354);
            this.P_Music.Name = "P_Music";
            this.P_Music.Size = new System.Drawing.Size(618, 54);
            this.P_Music.TabIndex = 21;
            this.P_Music.Visible = false;
            this.P_Music.MouseHover += new System.EventHandler(this.P_Music_MouseHover);
            // 
            // PB_1
            // 
            this.PB_1.AccessibleName = "PB_1";
            this.PB_1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.PB_1.CoreBrushAngle = 270F;
            this.PB_1.CoreClickHandler = null;
            this.PB_1.CoreColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.PB_1.CoreColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.PB_1.CoreSize = 156;
            this.PB_1.ExtraFont = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PB_1.ExtraFontColor = System.Drawing.Color.LightGray;
            this.PB_1.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PB_1.LineThickness = 20;
            this.PB_1.Location = new System.Drawing.Point(285, 12);
            this.PB_1.MinimumSize = new System.Drawing.Size(100, 100);
            this.PB_1.Name = "PB_1";
            this.PB_1.ProgressColor1 = System.Drawing.Color.OrangeRed;
            this.PB_1.ProgressColor2 = System.Drawing.Color.OrangeRed;
            this.PB_1.SectorCount = 0;
            this.PB_1.Size = new System.Drawing.Size(336, 336);
            this.PB_1.StartAngle = 0;
            this.PB_1.TabIndex = 1;
            this.PB_1.TextBottom = "Inititiating";
            this.PB_1.TextTop = "";
            this.PB_1.UseHighQualityRendering = false;
            this.PB_1.Value = 100;
            this.PB_1.DoubleClick += new System.EventHandler(this.PB_1_DoubleClick);
            this.PB_1.MouseEnter += new System.EventHandler(this.PB_1_MouseEnter);
            this.PB_1.MouseLeave += new System.EventHandler(this.PB_1_MouseLeave);
            this.PB_1.MouseHover += new System.EventHandler(this.PB_1_MouseHover);
            // 
            // PB_Button_Close
            // 
            this.PB_Button_Close.CoreBrushAngle = 270F;
            this.PB_Button_Close.CoreColor1 = System.Drawing.Color.Red;
            this.PB_Button_Close.CoreColor2 = System.Drawing.Color.Red;
            this.PB_Button_Close.CoreSize = 52;
            this.PB_Button_Close.ExtraFont = new System.Drawing.Font("Segoe UI", 9F);
            this.PB_Button_Close.ExtraFontColor = System.Drawing.Color.LightGray;
            this.PB_Button_Close.Font = new System.Drawing.Font("Segoe UI", 18F);
            this.PB_Button_Close.ForeColor = System.Drawing.Color.White;
            this.PB_Button_Close.LineThickness = 1;
            this.PB_Button_Close.Location = new System.Drawing.Point(728, 54);
            this.PB_Button_Close.MinimumSize = new System.Drawing.Size(30, 30);
            this.PB_Button_Close.Name = "PB_Button_Close";
            this.PB_Button_Close.ProgressColor1 = System.Drawing.Color.Black;
            this.PB_Button_Close.ProgressColor2 = System.Drawing.Color.Black;
            this.PB_Button_Close.SectorCount = 0;
            this.PB_Button_Close.Size = new System.Drawing.Size(56, 56);
            this.PB_Button_Close.StartAngle = -90;
            this.PB_Button_Close.TabIndex = 24;
            this.PB_Button_Close.Text = "X";
            this.PB_Button_Close.TextBottom = "";
            this.PB_Button_Close.TextTop = "";
            this.PB_Button_Close.Value = 100;
            this.PB_Button_Close.Visible = false;
            this.PB_Button_Close.Click += new System.EventHandler(this.PB_Button_Close_Click);
            // 
            // PB_Button_Minimize
            // 
            this.PB_Button_Minimize.CoreBrushAngle = 270F;
            this.PB_Button_Minimize.CoreColor1 = System.Drawing.Color.MediumTurquoise;
            this.PB_Button_Minimize.CoreColor2 = System.Drawing.Color.MediumTurquoise;
            this.PB_Button_Minimize.CoreSize = 52;
            this.PB_Button_Minimize.ExtraFont = new System.Drawing.Font("Segoe UI", 9F);
            this.PB_Button_Minimize.ExtraFontColor = System.Drawing.Color.LightGray;
            this.PB_Button_Minimize.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.PB_Button_Minimize.ForeColor = System.Drawing.Color.White;
            this.PB_Button_Minimize.LineThickness = 1;
            this.PB_Button_Minimize.Location = new System.Drawing.Point(656, 54);
            this.PB_Button_Minimize.MinimumSize = new System.Drawing.Size(30, 30);
            this.PB_Button_Minimize.Name = "PB_Button_Minimize";
            this.PB_Button_Minimize.ProgressColor1 = System.Drawing.Color.Black;
            this.PB_Button_Minimize.ProgressColor2 = System.Drawing.Color.Black;
            this.PB_Button_Minimize.SectorCount = 0;
            this.PB_Button_Minimize.Size = new System.Drawing.Size(56, 56);
            this.PB_Button_Minimize.StartAngle = -90;
            this.PB_Button_Minimize.TabIndex = 23;
            this.PB_Button_Minimize.Text = "_";
            this.PB_Button_Minimize.TextBottom = "";
            this.PB_Button_Minimize.TextTop = "";
            this.PB_Button_Minimize.Value = 100;
            this.PB_Button_Minimize.Visible = false;
            this.PB_Button_Minimize.Click += new System.EventHandler(this.PB_Button_Minimize_Click);
            // 
            // PB_Button_Settings
            // 
            this.PB_Button_Settings.CoreBrushAngle = 270F;
            this.PB_Button_Settings.CoreColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.PB_Button_Settings.CoreColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.PB_Button_Settings.CoreSize = 60;
            this.PB_Button_Settings.ExtraFont = new System.Drawing.Font("Segoe UI", 9F);
            this.PB_Button_Settings.ExtraFontColor = System.Drawing.Color.LightGray;
            this.PB_Button_Settings.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.PB_Button_Settings.ForeColor = System.Drawing.Color.DarkOrange;
            this.PB_Button_Settings.LineThickness = 2;
            this.PB_Button_Settings.Location = new System.Drawing.Point(213, 216);
            this.PB_Button_Settings.MinimumSize = new System.Drawing.Size(30, 30);
            this.PB_Button_Settings.Name = "PB_Button_Settings";
            this.PB_Button_Settings.ProgressColor1 = System.Drawing.Color.White;
            this.PB_Button_Settings.ProgressColor2 = System.Drawing.Color.White;
            this.PB_Button_Settings.SectorCount = 0;
            this.PB_Button_Settings.Size = new System.Drawing.Size(66, 66);
            this.PB_Button_Settings.StartAngle = -90;
            this.PB_Button_Settings.TabIndex = 22;
            this.PB_Button_Settings.Text = "  Settings";
            this.PB_Button_Settings.TextBottom = "";
            this.PB_Button_Settings.TextTop = "";
            this.PB_Button_Settings.Value = 100;
            this.PB_Button_Settings.Visible = false;
            this.PB_Button_Settings.Click += new System.EventHandler(this.PB_Button_Settings_Click);
            // 
            // PB_Button_Tools
            // 
            this.PB_Button_Tools.CoreBrushAngle = -90F;
            this.PB_Button_Tools.CoreColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.PB_Button_Tools.CoreColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.PB_Button_Tools.CoreSize = 60;
            this.PB_Button_Tools.ExtraFont = null;
            this.PB_Button_Tools.ExtraFontColor = System.Drawing.Color.Empty;
            this.PB_Button_Tools.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.PB_Button_Tools.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.PB_Button_Tools.LineThickness = 2;
            this.PB_Button_Tools.Location = new System.Drawing.Point(627, 216);
            this.PB_Button_Tools.MinimumSize = new System.Drawing.Size(30, 30);
            this.PB_Button_Tools.Name = "PB_Button_Tools";
            this.PB_Button_Tools.ProgressColor1 = System.Drawing.Color.White;
            this.PB_Button_Tools.ProgressColor2 = System.Drawing.Color.White;
            this.PB_Button_Tools.SectorCount = 0;
            this.PB_Button_Tools.Size = new System.Drawing.Size(66, 66);
            this.PB_Button_Tools.StartAngle = 270;
            this.PB_Button_Tools.TabIndex = 15;
            this.PB_Button_Tools.Text = "Tools";
            this.PB_Button_Tools.TextBottom = "";
            this.PB_Button_Tools.TextTop = "";
            this.PB_Button_Tools.Value = 100;
            this.PB_Button_Tools.Visible = false;
            this.PB_Button_Tools.Click += new System.EventHandler(this.PB_Button_Tools_Click);
            // 
            // BTN_IncreaseVolume
            // 
            this.BTN_IncreaseVolume.BackgroundImage = global::Your_AI.Properties.Resources.DeAlfa_MoreVol_100;
            this.BTN_IncreaseVolume.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BTN_IncreaseVolume.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_IncreaseVolume.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_IncreaseVolume.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.BTN_IncreaseVolume.Location = new System.Drawing.Point(580, 12);
            this.BTN_IncreaseVolume.Name = "BTN_IncreaseVolume";
            this.BTN_IncreaseVolume.Size = new System.Drawing.Size(30, 30);
            this.BTN_IncreaseVolume.TabIndex = 9;
            this.BTN_IncreaseVolume.UseVisualStyleBackColor = true;
            this.BTN_IncreaseVolume.Click += new System.EventHandler(this.BTN_IncreaseVolume_Click);
            // 
            // BTN_Mute
            // 
            this.BTN_Mute.AccessibleDescription = "This mute or unmutes the program";
            this.BTN_Mute.AccessibleName = "Mute/Unmute";
            this.BTN_Mute.BackgroundImage = global::Your_AI.Properties.Resources.icons8_audio_100;
            this.BTN_Mute.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BTN_Mute.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_Mute.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_Mute.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.BTN_Mute.Location = new System.Drawing.Point(543, 12);
            this.BTN_Mute.Name = "BTN_Mute";
            this.BTN_Mute.Size = new System.Drawing.Size(30, 30);
            this.BTN_Mute.TabIndex = 8;
            this.BTN_Mute.UseVisualStyleBackColor = true;
            this.BTN_Mute.Click += new System.EventHandler(this.Mute_Click);
            // 
            // BTN_Next
            // 
            this.BTN_Next.BackgroundImage = global::Your_AI.Properties.Resources.DeAlfa_Next_100;
            this.BTN_Next.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.BTN_Next.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_Next.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_Next.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.BTN_Next.Location = new System.Drawing.Point(461, 9);
            this.BTN_Next.Name = "BTN_Next";
            this.BTN_Next.Size = new System.Drawing.Size(40, 36);
            this.BTN_Next.TabIndex = 6;
            this.BTN_Next.UseVisualStyleBackColor = true;
            this.BTN_Next.Click += new System.EventHandler(this.BTN_Next_Click);
            // 
            // BTN_PlayPause
            // 
            this.BTN_PlayPause.BackgroundImage = global::Your_AI.Properties.Resources.icons8_play_100;
            this.BTN_PlayPause.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.BTN_PlayPause.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_PlayPause.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_PlayPause.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.BTN_PlayPause.Location = new System.Drawing.Point(309, 0);
            this.BTN_PlayPause.Name = "BTN_PlayPause";
            this.BTN_PlayPause.Size = new System.Drawing.Size(54, 54);
            this.BTN_PlayPause.TabIndex = 2;
            this.BTN_PlayPause.UseVisualStyleBackColor = true;
            this.BTN_PlayPause.Click += new System.EventHandler(this.BTN_PlayPause_Click);
            // 
            // BTN_DecreaseVolume
            // 
            this.BTN_DecreaseVolume.BackgroundImage = global::Your_AI.Properties.Resources.DeAlfa_LessVol_100;
            this.BTN_DecreaseVolume.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BTN_DecreaseVolume.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_DecreaseVolume.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_DecreaseVolume.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.BTN_DecreaseVolume.Location = new System.Drawing.Point(507, 12);
            this.BTN_DecreaseVolume.Name = "BTN_DecreaseVolume";
            this.BTN_DecreaseVolume.Size = new System.Drawing.Size(30, 30);
            this.BTN_DecreaseVolume.TabIndex = 7;
            this.BTN_DecreaseVolume.UseVisualStyleBackColor = true;
            this.BTN_DecreaseVolume.Click += new System.EventHandler(this.BTN_DecreaseVolume_Click);
            // 
            // BTN_Previous
            // 
            this.BTN_Previous.BackgroundImage = global::Your_AI.Properties.Resources.DeAlfa_Previous_100;
            this.BTN_Previous.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.BTN_Previous.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_Previous.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_Previous.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.BTN_Previous.Location = new System.Drawing.Point(369, 9);
            this.BTN_Previous.Name = "BTN_Previous";
            this.BTN_Previous.Size = new System.Drawing.Size(40, 36);
            this.BTN_Previous.TabIndex = 4;
            this.BTN_Previous.UseVisualStyleBackColor = true;
            this.BTN_Previous.Click += new System.EventHandler(this.BTN_Previous_Click);
            // 
            // BTN_MusicLibrary
            // 
            this.BTN_MusicLibrary.BackgroundImage = global::Your_AI.Properties.Resources.Play_List;
            this.BTN_MusicLibrary.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BTN_MusicLibrary.FlatAppearance.BorderSize = 0;
            this.BTN_MusicLibrary.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_MusicLibrary.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_MusicLibrary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.BTN_MusicLibrary.Location = new System.Drawing.Point(0, 0);
            this.BTN_MusicLibrary.Name = "BTN_MusicLibrary";
            this.BTN_MusicLibrary.Size = new System.Drawing.Size(54, 54);
            this.BTN_MusicLibrary.TabIndex = 3;
            this.BTN_MusicLibrary.UseVisualStyleBackColor = true;
            this.BTN_MusicLibrary.Click += new System.EventHandler(this.BTN_MusicLibrary_Click);
            // 
            // BTN_Shuffle
            // 
            this.BTN_Shuffle.BackgroundImage = global::Your_AI.Properties.Resources.icons8_shuffle_100;
            this.BTN_Shuffle.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.BTN_Shuffle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_Shuffle.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_Shuffle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.BTN_Shuffle.Location = new System.Drawing.Point(415, 9);
            this.BTN_Shuffle.Name = "BTN_Shuffle";
            this.BTN_Shuffle.Size = new System.Drawing.Size(40, 36);
            this.BTN_Shuffle.TabIndex = 5;
            this.BTN_Shuffle.UseVisualStyleBackColor = true;
            this.BTN_Shuffle.Click += new System.EventHandler(this.BTN_Shuffle_Click);
            // 
            // BTN_Settings
            // 
            this.BTN_Settings.BackgroundImage = global::Your_AI.Properties.Resources.Settings;
            this.BTN_Settings.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BTN_Settings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_Settings.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_Settings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.BTN_Settings.Location = new System.Drawing.Point(20, 40);
            this.BTN_Settings.Name = "BTN_Settings";
            this.BTN_Settings.Size = new System.Drawing.Size(40, 40);
            this.BTN_Settings.TabIndex = 11;
            this.BTN_Settings.UseVisualStyleBackColor = true;
            this.BTN_Settings.Click += new System.EventHandler(this.BTN_Settings_Click);
            // 
            // BTN_AddCommand
            // 
            this.BTN_AddCommand.BackgroundImage = global::Your_AI.Properties.Resources.New_Command;
            this.BTN_AddCommand.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BTN_AddCommand.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_AddCommand.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_AddCommand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.BTN_AddCommand.Location = new System.Drawing.Point(66, 40);
            this.BTN_AddCommand.Name = "BTN_AddCommand";
            this.BTN_AddCommand.Size = new System.Drawing.Size(40, 40);
            this.BTN_AddCommand.TabIndex = 12;
            this.BTN_AddCommand.UseVisualStyleBackColor = true;
            this.BTN_AddCommand.Click += new System.EventHandler(this.BTN_AddCommand_Click);
            // 
            // BTN_CmdSettings
            // 
            this.BTN_CmdSettings.BackgroundImage = global::Your_AI.Properties.Resources.Command_Settings;
            this.BTN_CmdSettings.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BTN_CmdSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_CmdSettings.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_CmdSettings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.BTN_CmdSettings.Location = new System.Drawing.Point(112, 40);
            this.BTN_CmdSettings.Name = "BTN_CmdSettings";
            this.BTN_CmdSettings.Size = new System.Drawing.Size(40, 40);
            this.BTN_CmdSettings.TabIndex = 13;
            this.BTN_CmdSettings.UseVisualStyleBackColor = true;
            this.BTN_CmdSettings.Click += new System.EventHandler(this.BTN_CmdSettings_Click);
            // 
            // BTN_Dictate
            // 
            this.BTN_Dictate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_Dictate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_Dictate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.BTN_Dictate.Image = global::Your_AI.Properties.Resources.Dictation;
            this.BTN_Dictate.Location = new System.Drawing.Point(20, 40);
            this.BTN_Dictate.Name = "BTN_Dictate";
            this.BTN_Dictate.Size = new System.Drawing.Size(40, 40);
            this.BTN_Dictate.TabIndex = 10;
            this.BTN_Dictate.UseVisualStyleBackColor = true;
            this.BTN_Dictate.Click += new System.EventHandler(this.BTN_Dictate_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.ClientSize = new System.Drawing.Size(900, 420);
            this.ControlBox = false;
            this.Controls.Add(this.PB_1);
            this.Controls.Add(this.PB_Button_Close);
            this.Controls.Add(this.PB_Button_Minimize);
            this.Controls.Add(this.P_Music);
            this.Controls.Add(this.PB_Button_Settings);
            this.Controls.Add(this.PB_Button_Tools);
            this.Controls.Add(this.P_Settings);
            this.Controls.Add(this.P_Tools);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Your Personal Assistant";
            this.TransparencyKey = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.CTM_F1.ResumeLayout(false);
            this.P_Settings.ResumeLayout(false);
            this.P_Settings.PerformLayout();
            this.P_Tools.ResumeLayout(false);
            this.P_Music.ResumeLayout(false);
            this.P_Music.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private CircleUI PB_1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.TextBox TB_SongName;
        private System.Windows.Forms.Button BTN_Settings;
        private System.Windows.Forms.Button BTN_Next;
        private System.Windows.Forms.Button BTN_Previous;
        private System.Windows.Forms.Button BTN_Mute;
        private System.Windows.Forms.Button BTN_IncreaseVolume;
        private System.Windows.Forms.Button BTN_DecreaseVolume;
        private System.Windows.Forms.Button BTN_Shuffle;
        private System.Windows.Forms.Button BTN_PlayPause;
        private System.Windows.Forms.Button BTN_MusicLibrary;
        private System.Windows.Forms.Button BTN_AddCommand;
        private System.Windows.Forms.Button BTN_CmdSettings;
        private System.Windows.Forms.Button BTN_Dictate;
        private System.Windows.Forms.ContextMenuStrip CTM_F1;
        private System.Windows.Forms.ToolStripMenuItem disableAllAudioInputToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem typeInCommandsDoubleClickToolStripMenuItem;
        private System.Windows.Forms.Timer Timer_Forms;
        private System.Windows.Forms.Panel P_Settings;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox TB_SongArtist;
        private System.Windows.Forms.Panel P_Tools;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel P_Music;
        private iTalk_ProgressBar PB_Button_Settings;
        private iTalk_ProgressBar PB_Button_Minimize;
        private iTalk_ProgressBar PB_Button_Close;
        private iTalk_ProgressBar PB_Button_Tools;
    }
}

