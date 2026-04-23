using System;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using System.Diagnostics;
using System.Collections.Generic;
using System.Drawing;
using Your_AI.Properties;

namespace Your_AI
{
    public partial class SettingsForm : Form
    {
        public FileListForm AllFiles;
        bool NeedVoiceUpdate;
        bool NeedFileListUpdate;

        public SettingsForm()
        {
            NeedVoiceUpdate = false;
            NeedFileListUpdate = false;
            InitializeComponent();

            try
            {
                pictureBox1.BackgroundImage = Form2.Render(Resources.SettingsPNG);
                //General Preferences
                TB_MyName.Text = Settings.Default.MyName;

                TB_UsersName.Text = Settings.Default.UsersName;

                CB_Gender.Text = Form2.UsersGender;

                CB_Status.Text = Settings.Default.UsersStatus;

                TB_UsersFullName.Text = Settings.Default.UsersFullName;

                TB_VoiceVolume.Value = Form2.VoiceVolume;

                foreach(System.Speech.Synthesis.InstalledVoice v in Form2.Voice.GetInstalledVoices())
                {                    
                    CB_SetVoice.Items.Add(v.VoiceInfo.Name);
                }
                CB_SetVoice.Text = Settings.Default.VoiceName;
                //Voice Commands
                CB_UseMinimumConfidence.Checked = Settings.Default.UseConfidenceCheck;

                CB_UseRejectedInputs.Checked = Settings.Default.UseRejectedWords;

                TB_SleepTimeout.Text = Settings.Default.SleepTimeOut_Seconds.ToString();///error

                CB_StartListeningOnStartup.Checked = Settings.Default.StartListeningOnStartup;

                CB_GiveUpdateOnStartup.Checked = Settings.Default.GiveUpdateOnStartup;
                //Auto Command Builder
                CB_ACB_MakePlayMusic.Checked = Settings.Default.ACB_MakePlayMusic;

                CB_ACB_MakePlayFromVideos.Checked = Settings.Default.ACB_MakePlayVideos;

                CB_ACB_MakeOpenFromDocs.Checked = Settings.Default.ACB_MakeOpenDoc;

                CB_ACB_StartFromLinks.Checked = Settings.Default.ACB_MakePleaseStart;

                CB_ACB_MakeSetVolume.Checked = Settings.Default.ACB_MakeSystemVolume;

                CB_ACB_MakeSetBrightness.Checked = Settings.Default.ACB_MakeScreenBrightness;

                CB_ACB_MakeCommonWebsites.Checked = Settings.Default.ACB_MakeCommonWebsites;

                CB_ACB_MakeAlarmTimes.Checked = Settings.Default.ACB_MakeHelpMakeAlarms;
                //FileList
                if (Settings.Default.DocumentsLibrary != null)
                {
                    foreach (string d in Settings.Default.DocumentsLibrary)
                    {
                        if(d!=null)
                            DGV_Doc_Folders.Rows.Add(new string[] { d, "Delete" });
                    }
                }
                                
                if(Settings.Default.MusicLibrary != null)
                {
                    foreach (string d in Settings.Default.MusicLibrary)
                    {
                        if (d != null)
                            TB_MusicLibaries.Text += d + "\r\n";
                    }
                }

                if (Settings.Default.VideoLibrary != null)
                {
                    foreach (string d in Settings.Default.VideoLibrary)
                    {
                        if (d != null)
                            TB_VideoLibaries.Text += d + "\r\n";
                    }
                }
                
                if(Settings.Default.PiecesToRemoveFromTitles != null)
                {
                    foreach (string d in Settings.Default.PiecesToRemoveFromTitles)
                    {
                        if (d != null)
                            TB_RemoveFromMediaTitles.Text += d + "\r\n";
                    }
                }
                
                if(Settings.Default.RemoveFromBeginningOfMedia != null)
                {
                    foreach (string d in Settings.Default.RemoveFromBeginningOfMedia)
                    {
                        if (d != null)
                            TB_RemoveFromBeginingOfMediaTitles.Text += d + "\r\n";
                    }
                }
                if(Settings.Default.AccessDeniedFolders == null) { LL_AccessToFoldersDenied.Visible = false; }

                CB_Music.Checked = Settings.Default.SearchMusic;

                CB_Videos.Checked = Settings.Default.SearchVideos;

                CB_Documents.Checked = Settings.Default.SearchDocs;

                CB_StartMenu.Checked = Settings.Default.SearchApps;
                //Disabled Commands
                if(Form2.OperationalCommands != null)
                {
                    foreach (Cmd s in Form2.OperationalCommands)
                    {
                        if (s.CommandEnabled == false)
                        {
                            if (s != null)
                                DGV_DisabledCommands.Rows.Add(new string[] { s.ID, s.CommandPhrase.Split("|".ToCharArray())[0], s.Action, s.CommandAuther, s.CommandEnabled.ToString(), s.SuccessResponce });
                        }
                    }
                }
                
                //Disabled Files
                if(FL.FilesList != null)
                {
                    for (int fs = 0; fs < FL.FilesList.Count; fs++)
                    {
                        FileListItem f = FL.FilesList[fs];
                        if (f.Enabled == false)
                        {
                            if (f != null)
                                DGV_DisabledFiles.Rows.Add(new string[] { f.Title, f.URL, f.Extension, f.Enabled.ToString(), f.Calls.ToString(), f.Params });
                        }
                    }
                }                

                //Load Colours
                L_Color_Text.ForeColor = Settings.Default.TextColor;
                L_Color_Background.ForeColor = Settings.Default.BackColor;
                L_Color_Highlighted.ForeColor = Settings.Default.HighlightColor;
                L_Color_Theme.ForeColor = Settings.Default.SpecialColor;

                
            }
            catch (Exception ex)  { new ExHandle(ex, "I failed to load all my settings, "); }

            try { this.Show(); }
            catch (Exception ex) { new ExHandle(ex, "I failed to show my settings form, "); }
        }

        private void BTN_AddMusicLibrary_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                if (TB_MusicLibaries.Text.EndsWith("\r\n"))
                { TB_MusicLibaries.Text += folderBrowserDialog1.SelectedPath; }
                else
                { TB_MusicLibaries.Text += "\r\n" + folderBrowserDialog1.SelectedPath; }
            }
            folderBrowserDialog1.SelectedPath = "";
        }

        private void BTN_AddVideoFolder_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                if (TB_VideoLibaries.Text.EndsWith("\r\n"))
                { TB_VideoLibaries.Text += folderBrowserDialog1.SelectedPath; }
                else
                { TB_VideoLibaries.Text += "\r\n" + folderBrowserDialog1.SelectedPath; }
            }
            folderBrowserDialog1.SelectedPath = "";
        }

        private void BTN_AddDocumentsFolder_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                DGV_Doc_Folders.Rows.Add(new string[] { folderBrowserDialog1.SelectedPath, "Delete" });
            }
            folderBrowserDialog1.SelectedPath = "";
            DGV_Doc_Folder_Set();
        }

        private void LL_FileListDB_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            AllFiles = new FileListForm();
        }

        private void TB_VoiceVolume_Scroll(object sender, EventArgs e)
        {
            Form2.VoiceVolume = TB_VoiceVolume.Value;
            Form2.Voice.Volume = Form2.VoiceVolume;
            Settings.Default.Volume = TB_VoiceVolume.Value;
            Settings.Default.Save();
        }

        private void TB_MyName_TextChanged(object sender, EventArgs e)
        {
            if (TB_MyName.Text != "" && TB_MyName.Text != Settings.Default.MyName) { Settings.Default.MyName = TB_MyName.Text; NeedVoiceUpdate = true; }            
        }

        private void TB_FullName_TextChanged(object sender, EventArgs e)
        {
            Settings.Default.UsersFullName = TB_UsersFullName.Text;
        }

        private void CB_Gender_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CB_Gender.Text == "Male")
            { Settings.Default.UserIsMale = true; }
            else if (CB_Gender.Text == "Female")
            { Settings.Default.UserIsMale = false; }
            else
            { Settings.Default.UserIsMale = true; Form2.Cw("SettingsForm>CB_Gender> Invalid input"); }
        }

        private void CB_Status_SelectedIndexChanged(object sender, EventArgs e)
        {
            CB_Status_TextUpdate(sender, e);
        }

        private void CB_Status_TextUpdate(object sender, EventArgs e)
        {
            Settings.Default.UsersStatus = CB_Status.Text;
        }

        private void CB_SetVoice_TextUpdate(object sender, EventArgs e)
        {
            Settings.Default.VoiceName = CB_SetVoice.Text;
        }
        
        private void LL_OperationalCommandsDatabase(object sender, LinkLabelLinkClickedEventArgs e)
        {
            new CommandsListForm();
        }

        private void TB_UsersName_TextChanged(object sender, EventArgs e)
        {
            if (TB_UsersName.Text!="") { Settings.Default.UsersName = TB_UsersName.Text; }
        }

        private void LL_NewFXCmd_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            new NewFxCmdForm();
        }

        private void LL_NewCommandAction_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            
        }

        private void CB_UseMinimumConfidence_CheckedChanged(object sender, EventArgs e)
        {
            Settings.Default.UseConfidenceCheck = CB_UseMinimumConfidence.Checked;
        }

        private void CB_UseRejectedInputs_CheckedChanged(object sender, EventArgs e)
        {
            Settings.Default.UseRejectedWords = CB_UseRejectedInputs.Checked;
        }

        private void CB_ACB_MakePlayMusic_CheckedChanged(object sender, EventArgs e)
        {
            Settings.Default.ACB_MakePlayMusic = CB_ACB_MakePlayMusic.Checked;
        }

        private void CB_ACB_MakePlayFromVideos_CheckedChanged(object sender, EventArgs e)
        {
            Settings.Default.ACB_MakePlayVideos = CB_ACB_MakePlayFromVideos.Checked;
        }

        private void CB_ACB_MakeOpenFromDocs_CheckedChanged(object sender, EventArgs e)
        {
            Settings.Default.ACB_MakeOpenDoc = CB_ACB_MakeOpenFromDocs.Checked;
        }

        private void CB_ACB_StartFromLinks_CheckedChanged(object sender, EventArgs e)
        {
            Settings.Default.ACB_MakePleaseStart = CB_ACB_StartFromLinks.Checked;
        }

        private void CB_ACB_MakeSetVolume_CheckedChanged(object sender, EventArgs e)
        {
            Settings.Default.ACB_MakeSystemVolume = CB_ACB_MakeSetVolume.Checked;
        }

        private void CB_ACB_MakeSetBrightness_CheckedChanged(object sender, EventArgs e)
        {
            Settings.Default.ACB_MakeScreenBrightness = CB_ACB_MakeSetBrightness.Checked;
        }

        private void CB_ACB_MakeCommonWebsites_CheckedChanged(object sender, EventArgs e)
        {
            Settings.Default.ACB_MakeCommonWebsites = CB_ACB_MakeCommonWebsites.Checked;
        }

        private void CB_ACB_MakeAlarmTimes_CheckedChanged(object sender, EventArgs e)
        {
            Settings.Default.ACB_MakeHelpMakeAlarms = CB_ACB_MakeAlarmTimes.Checked;
        }

        private void TB_VideoLibaries_TextChanged(object sender, EventArgs e)
        {
            string[] items = TB_VideoLibaries.Text.Split(new string[] { "\r\n" }, StringSplitOptions.None);
            Settings.Default.VideoLibrary = new System.Collections.Specialized.StringCollection();
            foreach(string l in items)
            {
                if (!FL.IsA(l.ToLower(), Settings.Default.VideoLibrary))
                {
                    Settings.Default.VideoLibrary.Add(l.ToLower());
                }                
            }
        }

        private void TB_MusicLibaries_TextChanged(object sender, EventArgs e)
        {
            string[] items = TB_MusicLibaries.Text.Split(new string[] { "\r\n" }, StringSplitOptions.None);
            Settings.Default.MusicLibrary = new System.Collections.Specialized.StringCollection();
            foreach (string l in items)
            {
                if (!FL.IsA(l.ToLower(), Settings.Default.MusicLibrary))
                {
                    Settings.Default.MusicLibrary.Add(l.ToLower());
                }
            }
        }

        private void TB_RemoveFromMediaTitles_TextChanged(object sender, EventArgs e)
        {
            string[] items = TB_RemoveFromMediaTitles.Text.Split(new string[] { "\r\n" }, StringSplitOptions.None);
            Settings.Default.PiecesToRemoveFromTitles = new System.Collections.Specialized.StringCollection();
            foreach (string l in items)
            {
                if (!FL.IsA(l, Settings.Default.PiecesToRemoveFromTitles))
                {
                    Settings.Default.PiecesToRemoveFromTitles.Add(l);
                }
            }
        }

        private void TB_RemoveFromBeginingOfMediaTitles_TextChanged(object sender, EventArgs e)
        {
            string[] items = TB_RemoveFromBeginingOfMediaTitles.Text.Split(new string[] { "\r\n" }, StringSplitOptions.None);
            Settings.Default.RemoveFromBeginningOfMedia = new System.Collections.Specialized.StringCollection();
            foreach (string l in items)
            {
                if (!FL.IsA(l, Settings.Default.RemoveFromBeginningOfMedia))
                {
                    Settings.Default.RemoveFromBeginningOfMedia.Add(l);
                }
            }
        }

        private void CB_Music_CheckedChanged(object sender, EventArgs e)
        {
            if (Settings.Default.SearchMusic != CB_Music.Checked)
            {
                new NB("Changed music settings", "Auto Command Builder");
                NeedFileListUpdate = true;
            }
            Settings.Default.SearchMusic = CB_Music.Checked;
        }

        private void CB_Videos_CheckedChanged(object sender, EventArgs e)
        {
            if (Settings.Default.SearchVideos != CB_Videos.Checked)
            {
                new NB("Changed video settings.", "Auto Command Builder");
                NeedFileListUpdate = true;
            }
            Settings.Default.SearchVideos = CB_Videos.Checked;
        }

        private void CB_Documents_CheckedChanged(object sender, EventArgs e)
        {
            if (Settings.Default.SearchDocs != CB_Documents.Checked)
            {
                new NB("Changed document settings.", "Auto Command Builder");
                NeedFileListUpdate = true;
            }
            Settings.Default.SearchDocs = CB_Documents.Checked;
        }

        private void CB_StartMenu_CheckedChanged(object sender, EventArgs e)
        {
            if (Settings.Default.SearchApps != CB_StartMenu.Checked)
            {
                new NB("Changed start menu settings", "Auto Command Builder");
                NeedFileListUpdate = true;
            }
            Settings.Default.SearchApps = CB_StartMenu.Checked;
        }

        private void CB_SetVoice_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(CB_SetVoice.Text != "")
            {
                string was = Settings.Default.VoiceName;
                try
                {
                    Form2.Voice.SelectVoice(CB_SetVoice.Text);
                    Settings.Default.VoiceName = CB_SetVoice.Text;
                }
                catch (Exception ex)  { new ExHandle(ex, "I failed to set the voice " + CB_SetVoice.Text + ". "); Settings.Default.VoiceName = was; }
            }            
        }

        private void CMenu_DisabledCommands_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            if (DGV_DisabledCommands.SelectedRows.Count!=0)
            {
                bool found = false;


                if (e.ClickedItem.Text == "Enable")
                {
                    
                    for(int y = 0; y<Form2.OperationalCommands.Count;y++)
                    {
                        if(Form2.OperationalCommands[y].ID == DGV_DisabledCommands.SelectedRows[0].Cells[0].Value.ToString())
                        {
                            Form2.OperationalCommands[y].CommandEnabled = true;
                            found = true;
                            NeedVoiceUpdate = true;
                        }
                    }
                }
                else if (e.ClickedItem.Text == "Delete")
                {
                    if (DGV_DisabledCommands.SelectedRows[0].Cells[3].Value.ToString() == Cmd.CommandAuthers.User)
                    {
                        for (int y = 0; y < Form2.OperationalCommands.Count; y++)
                        {
                            if (Form2.OperationalCommands[y].ID == DGV_DisabledCommands.SelectedRows[0].Cells[0].Value.ToString())
                            {

                                Form2.OperationalCommands.Remove(Form2.OperationalCommands[y]);
                                found = true;
                            }
                        }
                    }
                    else { Form2.Say("You can only disable a command you did  not make, you cannot delete it."); }
                    
                }

                if (found)
                {
                    FileListForm.SearchCleared = false;

                    DGV_DisabledCommands.Rows.Clear();

                    foreach (Cmd s in Form2.OperationalCommands)
                    {
                        DGV_DisabledCommands.Rows.Add(new string[] { s.ID, s.CommandPhrase.Split("|".ToCharArray())[0], s.Action, s.CommandAuther, s.CommandEnabled.ToString(), s.SuccessResponce });
                    }
                }
                else
                {
                    Form2.Say("I failed to find the command to " + e.ClickedItem.Text + " it");
                }
            }
            else { Form2.Say("Please select a command to " + e.ClickedItem.Text); }
        }

        private void CMenu_DisabledFiles_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            if (DGV_DisabledFiles.SelectedRows.Count != 0)
            {
                bool found = false;


                if (e.ClickedItem.Text == "Enable")
                {

                    for (int y = 0; y < FL.FilesList.Count; y++)
                    {
                        if (FL.FilesList[y].URL == DGV_DisabledFiles.SelectedRows[0].Cells[1].Value.ToString())
                        {
                            FL.FilesList[y].Enabled = true;
                            found = true;
                        }
                    }
                }
                else if (e.ClickedItem.Text == "Delete")
                {
                    DialogResult res = MessageBox.Show("Are you sure you want to delete " + DGV_DisabledFiles.SelectedRows[0].Cells[1].Value.ToString(), Settings.Default.MyName, MessageBoxButtons.YesNo);

                    if (res == DialogResult.Yes)
                    {
                        for (int y = 0; y < FL.FilesList.Count; y++)
                        {
                            if (FL.FilesList[y].URL == DGV_DisabledFiles.SelectedRows[0].Cells[1].Value.ToString())
                            {
                                File.Delete(DGV_DisabledFiles.SelectedRows[0].Cells[1].Value.ToString());

                                FL.FilesList.Remove(FL.FilesList[y]);

                                NeedFileListUpdate = true;
                                found = true;
                            }
                        }
                    }

                }

                if (found)
                {
                    FileListForm.SearchCleared = false;

                    DGV_DisabledFiles.Rows.Clear();

                    for (int fs = 0; fs < FL.FilesList.Count; fs++)
                    {
                        FileListItem f = FL.FilesList[fs];
                        DGV_DisabledFiles.Rows.Add(new string[] { f.Title, f.URL, f.Extension, f.Enabled.ToString(), f.Calls.ToString(), f.Params });
                    }
                }
                else
                {
                    Form2.Say("I failed to find the file in my databases to " + e.ClickedItem.Text + " it");
                }
            }
            else { Form2.Say("Please select a file to " + e.ClickedItem.Text); }
        }

        private void TB_SleepTimeout_TextChanged(object sender, EventArgs e)
        {
            bool badinput = false;
            for (int x = 0; x < TB_SleepTimeout.Text.Length; x++)
            {
                if (!FL.HasA(TB_SleepTimeout.Text.Substring(x, 1), new string[] { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" }))
                {
                    badinput = true;
                }
            }

            if (badinput) { TB_SleepTimeout.Text = ""; new NB(this.Icon.ToBitmap(), "Please only enter numbers in the sleep timeout text box", "Settings Input error", null); }
            else if (TB_SleepTimeout.Text!="")
            { Settings.Default.SleepTimeOut_Seconds = Convert.ToInt32(TB_SleepTimeout.Text); }
        }
        
        void FileListUpdateNeeded()
        {
            Form2.Say("I am rescanning the files with the changes and then updating my voice commands");
            FL.Update();            
            Form2.UpdateVoiceCommandsFromAThread();
        }

        void VoiceUpdateNeeded()
        {
            Form2.Say("Updating Commands, I will relaunch in a few moments");
            Form2.StopAllAudioInput();
            Form2.UpdatingCommands = true;
            Form2.CreateOperationalCommandsList();
            Cmd.SaveDatabase();
            Process.Start(Application.ExecutablePath);
            Form2.Killapp();
        }

        private void SettingsForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            DGV_Doc_Folder_Set();
            this.Hide();
            Settings.Default.Save();

            if (NeedFileListUpdate)
            {
                new Thread(FileListUpdateNeeded).Start();
            }
            else if(NeedVoiceUpdate)
            {
                new Thread(VoiceUpdateNeeded).Start();
            }
        }

        private void DGV_Doc_Folders_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 1 && e.RowIndex != DGV_Doc_Folders.Rows.Count - 1)
            { DGV_Doc_Folders.Rows.RemoveAt(e.RowIndex); }
            DGV_Doc_Folder_Set();
        }

        private void DGV_Doc_Folders_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            DGV_Doc_Folder_Set();
        }

        private void DGV_Doc_Folders_UserAddedRow(object sender, DataGridViewRowEventArgs e)
        {
            DGV_Doc_Folder_Set();
        }

        void DGV_Doc_Folder_Set()
        {
            Settings.Default.DocumentsLibrary = new System.Collections.Specialized.StringCollection();
            if (Settings.Default.DocumentsLibrary.Count!= 0) { Settings.Default.DocumentsLibrary.Clear(); }

            Form2.Cw(">>>DGV_Doc_Folder_Set");

            for (int y = 0; y < DGV_Doc_Folders.Rows.Count - 1; y++)
            {
                if (!DGV_Doc_Folders.Rows[y].IsNewRow)
                {
                    DGV_Doc_Folders.Rows[y].Cells[1].Value = "Delete";
                    if (DGV_Doc_Folders.Rows[y].Cells[0].Value == null)
                    {
                        DGV_Doc_Folders.Rows[y].Cells[0].Style.BackColor = Color.Red;
                        Form2.Cw("DGV_Doc_Folder_Set> Row[" + y + "].Cell[0].Value is null. Shouldn't happen");
                    }
                    else if (Directory.Exists(DGV_Doc_Folders.Rows[y].Cells[0].Value.ToString()))
                    {
                        Settings.Default.DocumentsLibrary.Add(DGV_Doc_Folders.Rows[y].Cells[0].Value.ToString());
                        Form2.Cw("Adding Directory: " + DGV_Doc_Folders.Rows[y].Cells[0].Value.ToString());
                        DGV_Doc_Folders.Rows[y].Cells[0].Style.BackColor = DGV_Doc_Folders.BackgroundColor;
                    }
                    else
                    {
                        DGV_Doc_Folders.Rows[y].Cells[0].Style.BackColor = Color.Red;
                    }
                }
            }
        }

        private void BTN_Colour_Text_Click(object sender, EventArgs e)
        {
            if(colorDialog1.ShowDialog() == DialogResult.OK)
            {
                Settings.Default.TextColor = colorDialog1.Color;
                L_Color_Text.ForeColor = colorDialog1.Color;
            }
        }

        private void BTN_Colour_Back_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                Settings.Default.BackColor = colorDialog1.Color;
                L_Color_Background.ForeColor = colorDialog1.Color;
            }
        }

        private void BTN_Colour_Highlight_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                Settings.Default.HighlightColor = colorDialog1.Color;
                L_Color_Highlighted.ForeColor = colorDialog1.Color;
            }
        }

        private void BTN_Colour_Theme_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                Settings.Default.SpecialColor = colorDialog1.Color;
                L_Color_Theme.ForeColor = colorDialog1.Color;
            }
        }

        private void LL_AccessToFoldersDenied_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if(Settings.Default.AccessDeniedFolders == null) { return; }
            List<string[]> list = new List<string[]>();

            for(int s = 0; s < Settings.Default.AccessDeniedFolders.Count; s++)
            {
                list.Add(new string[] { Settings.Default.AccessDeniedFolders[s] });
            }

            ListForm settings = new ListForm(true, "Access Denied Folders", null, new string[] { "Folder"}, list);
        }

        private void LL_MusicExtensions_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (Settings.Default.MusicExtensions == null) { return; }
            List<string[]> list = new List<string[]>();

            for (int s = 0; s < Settings.Default.MusicExtensions.Count; s++)
            {
                list.Add(new string[] { Settings.Default.MusicExtensions[s] });
            }

            ListForm settings = new ListForm(false, "Music Extensions", null, new string[] { "Music file extension" }, list);
            settings.L_Caption.Text = "Blank typo entries will not be saved";

            if (settings.ShowDialog() == DialogResult.OK)
            {
                list = settings.Result;
                int itemscount = 0, remed = 0;

                for (int m = 0; m < list.Count; m++)
                {
                    if (list[m][0] == "")
                    {
                        remed++;
                        list.Remove(list[m]);
                    }
                    itemscount++;
                }

                Settings.Default.MusicExtensions = new System.Collections.Specialized.StringCollection();
                foreach(string[] item in list)
                {
                    Settings.Default.MusicExtensions.Add(item[0]);
                }
            }
        }

        private void LL_VideoExtensions_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (Settings.Default.VideoExtensions == null) { return; }
            List<string[]> list = new List<string[]>();

            for (int s = 0; s < Settings.Default.VideoExtensions.Count; s++)
            {
                list.Add(new string[] { Settings.Default.VideoExtensions[s] });
            }

            ListForm settings = new ListForm(false, "Video Extensions", null, new string[] { "Video file extension" }, list);
            settings.L_Caption.Text = "Blank typo entries will not be saved";

            if (settings.ShowDialog() == DialogResult.OK)
            {
                list = settings.Result;
                int itemscount = 0, remed = 0;

                for (int m = 0; m < list.Count; m++)
                {
                    if (list[m][0] == "")
                    {
                        remed++;
                        list.Remove(list[m]);
                    }
                    itemscount++;
                }

                Settings.Default.VideoExtensions = new System.Collections.Specialized.StringCollection();
                foreach (string[] item in list)
                {
                    Settings.Default.VideoExtensions.Add(item[0]);
                }
            }
        }

        private void TB_VideoLibaries_Leave(object sender, EventArgs e)
        {
            string[] paths = TB_VideoLibaries.Text.Split(new string[] { "\n" }, StringSplitOptions.RemoveEmptyEntries);

            if (paths.Length != Settings.Default.VideoLibrary.Count) { NeedFileListUpdate = true; }

            Settings.Default.VideoLibrary = new System.Collections.Specialized.StringCollection();
            foreach (string path in paths)
            {
                Settings.Default.VideoLibrary.Add(path);
            }

        }

        private void TB_MusicLibaries_Leave(object sender, EventArgs e)
        {
            string[] paths = TB_MusicLibaries.Text.Split(new string[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);

            if (paths.Length != Settings.Default.VideoLibrary.Count) { NeedFileListUpdate = true; }

            Settings.Default.MusicLibrary = new System.Collections.Specialized.StringCollection();
            foreach (string path in paths)
            {
                Settings.Default.MusicLibrary.Add(path);
            }
        }

        private void TB_RemoveFromMediaTitles_Leave(object sender, EventArgs e)
        {
            string[] paths = TB_RemoveFromMediaTitles.Text.Split(new string[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);

            if (paths.Length != Settings.Default.VideoLibrary.Count) { NeedFileListUpdate = true; }

            Settings.Default.PiecesToRemoveFromTitles = new System.Collections.Specialized.StringCollection();
            foreach (string path in paths)
            {
                Settings.Default.PiecesToRemoveFromTitles.Add(path);
            }
        }

        private void TB_RemoveFromBeginingOfMediaTitles_Leave(object sender, EventArgs e)
        {
            string[] paths = TB_RemoveFromBeginingOfMediaTitles.Text.Split(new string[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);

            if (paths.Length != Settings.Default.VideoLibrary.Count) { NeedFileListUpdate = true; }

            Settings.Default.RemoveFromBeginningOfMedia = new System.Collections.Specialized.StringCollection();
            foreach (string path in paths)
            {
                Settings.Default.RemoveFromBeginningOfMedia.Add(path);
            }
        }

        private void CB_StartListeningOnStartup_CheckedChanged(object sender, EventArgs e)
        {
            Settings.Default.StartListeningOnStartup = CB_StartListeningOnStartup.Checked;
        }

        private void CB_GiveUpdateOnStartup_CheckedChanged(object sender, EventArgs e)
        {
            Settings.Default.GiveUpdateOnStartup = CB_GiveUpdateOnStartup.Checked;
        }
    }
}
