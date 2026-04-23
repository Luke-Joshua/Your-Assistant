using System;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using System.Drawing;
using Your_AI.Properties;

namespace Your_AI
{
    public partial class SettingsForm : Form
    {
        public FileListForm AllFiles;
        bool NeedVoiceUpdate = false;
        bool NeedFileListUpdate = false;

        public SettingsForm()
        {
            InitializeComponent();

            try
            {
                //General Preferences
                TB_MyName.Text = Settings.Default.MyName;

                TB_UsersName.Text = Settings.Default.UsersName;

                CB_Gender.Text = Form1.UsersGender;

                CB_Status.Text = Settings.Default.UsersStatus;

                TB_UsersFullName.Text = Settings.Default.UsersFullName;

                TB_VoiceVolume.Value = Form1.VoiceVolume;

                foreach(System.Speech.Synthesis.InstalledVoice v in Form1.Voice.GetInstalledVoices())
                {                    
                    CB_SetVoice.Items.Add(v.VoiceInfo.Name);
                }
                CB_SetVoice.Text = Settings.Default.VoiceName;
                //Voice Commands
                CB_UseMinimumConfidence.Checked = Settings.Default.UseConfidenceCheck;

                CB_UseRejectedInputs.Checked = Settings.Default.UseRejectedWords;

                TB_SleepTimeout.Text = Settings.Default.SleepTimeOut_Seconds.ToString();
                //Auo Command Builder
                CB_ACB_MakePlayMusic.Checked = Settings.Default.ACB_MakePlayMusic;

                CB_ACB_MakePlayFromVideos.Checked = Settings.Default.ACB_MakePlayVideos;

                CB_ACB_MakeOpenFromDocs.Checked = Settings.Default.ACB_MakeOpenDoc;

                CB_ACB_StartFromLinks.Checked = Settings.Default.ACB_MakePleaseStart;

                CB_ACB_MakeSetVolume.Checked = Settings.Default.ACB_MakeSystemVolume;

                CB_ACB_MakeSetBrightness.Checked = Settings.Default.ACB_MakeScreenBrightness;

                CB_ACB_MakeCommonWebsites.Checked = Settings.Default.ACB_MakeCommonWebsites;

                CB_ACB_MakeAlarmTimes.Checked = Settings.Default.ACB_MakeHelpMakeAlarms;
                //FileList
                foreach (string d in Settings.Default.DocumentsLibrary)
                {
                    DGV_Doc_Folders.Rows.Add(new string[] { d, "Delete"});
                }                

                foreach (string d in Settings.Default.MusicLibrary)
                {
                    TB_MusicLibaries.Text += d + "\r\n";
                }

                foreach (string d in Settings.Default.VideoLibrary)
                {
                    TB_VideoLibaries.Text += d + "\r\n";
                }

                foreach (string d in Settings.Default.PiecesToRemoveFromTitles)
                {
                    TB_RemoveFromMediaTitles.Text += d + "\r\n";
                }

                foreach (string d in Settings.Default.RemoveFromBeginningOfMedia)
                {
                    TB_RemoveFromBeginingOfMediaTitles.Text += d + "\r\n";
                }

                CB_Music.Checked = Settings.Default.SearchMusic;

                CB_Videos.Checked = Settings.Default.SearchVideos;

                CB_Documents.Checked = Settings.Default.SearchDocs;

                CB_StartMenu.Checked = Settings.Default.SearchApps;
                //Disabled Commands
                foreach (Cmd s in Form1.OperationalCommands)
                {
                    if(s.CommandEnabled == false)
                    {
                        DGV_DisabledCommands.Rows.Add(new string[] { s.ID, s.CommandPhrase.Split("|".ToCharArray())[0], s.Action, s.CommandAuther, s.CommandEnabled.ToString(), s.SuccessResponce });
                    }
                }
                //Disabled Files
                foreach (FileListItem f in FileList.FilesList)
                {
                    if(f.Enabled == false)
                    {
                        DGV_DisabledFiles.Rows.Add(new string[] { f.Title, f.URL, f.Extension, f.Enabled.ToString(), f.Calls.ToString(), f.Params });
                    }                    
                }

            }
            catch (Exception ex)  { new ExHandle(ex, "I failed to show my settings form, "); }
            this.Show();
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
            Form1.VoiceVolume = TB_VoiceVolume.Value;
            Settings.Default.Volume = TB_VoiceVolume.Value;
            Settings.Default.Save();
        }

        private void TB_MyName_TextChanged(object sender, EventArgs e)
        {
            if (TB_MyName.Text != "") { Settings.Default.MyName = TB_MyName.Text; NeedVoiceUpdate = true; }            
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
            { Settings.Default.UserIsMale = true; Form1.Cw("SettingsForm>CB_Gender> Invalid input"); }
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
            string[] paths = TB_VideoLibaries.Text.Split(new string[] { "\n" }, StringSplitOptions.RemoveEmptyEntries);

            Settings.Default.VideoLibrary = new System.Collections.Specialized.StringCollection();
            foreach (string path in paths)
            {
                Settings.Default.VideoLibrary.Add(path);
            }
            NeedFileListUpdate = true;
        }

        private void TB_MusicLibaries_TextChanged(object sender, EventArgs e)
        {
            string[] paths = TB_MusicLibaries.Text.Split(new string[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);

            Settings.Default.MusicLibrary = new System.Collections.Specialized.StringCollection();
            foreach (string path in paths)
            {
                Settings.Default.MusicLibrary.Add(path);
            }
            NeedFileListUpdate = true;
        }

        private void TB_RemoveFromMediaTitles_TextChanged(object sender, EventArgs e)
        {
            string[] paths = TB_RemoveFromMediaTitles.Text.Split(new string[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);

            Settings.Default.PiecesToRemoveFromTitles = new System.Collections.Specialized.StringCollection();
            foreach (string path in paths)
            {
                Settings.Default.PiecesToRemoveFromTitles.Add(path);
            }
            NeedFileListUpdate = true;
        }

        private void TB_RemoveFromBeginingOfMediaTitles_TextChanged(object sender, EventArgs e)
        {
            string[] paths = TB_RemoveFromBeginingOfMediaTitles.Text.Split(new string[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);

            Settings.Default.RemoveFromBeginningOfMedia = new System.Collections.Specialized.StringCollection();
            foreach (string path in paths)
            {
                Settings.Default.RemoveFromBeginningOfMedia.Add(path);
            }
            NeedFileListUpdate = true;
        }

        private void CB_Music_CheckedChanged(object sender, EventArgs e)
        {
            if (Settings.Default.SearchMusic != CB_Music.Checked) { NeedFileListUpdate = true; }
            Settings.Default.SearchMusic = CB_Music.Checked;
        }

        private void CB_Videos_CheckedChanged(object sender, EventArgs e)
        {
            if (Settings.Default.SearchVideos != CB_Videos.Checked) { NeedFileListUpdate = true; }
            Settings.Default.SearchVideos = CB_Videos.Checked;
        }

        private void CB_Documents_CheckedChanged(object sender, EventArgs e)
        {
            if (Settings.Default.SearchDocs != CB_Documents.Checked) { NeedFileListUpdate = true; }
            Settings.Default.SearchDocs = CB_Documents.Checked;
        }

        private void CB_StartMenu_CheckedChanged(object sender, EventArgs e)
        {
            if (Settings.Default.SearchApps != CB_StartMenu.Checked) { NeedFileListUpdate = true; }
            Settings.Default.SearchApps = CB_StartMenu.Checked;
        }

        private void CB_SetVoice_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(CB_SetVoice.Text != "")
            {
                string was = Settings.Default.VoiceName;
                try
                {
                    Form1.Voice.SelectVoice(CB_SetVoice.Text);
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
                    
                    for(int y = 0; y<Form1.OperationalCommands.Count;y++)
                    {
                        if(Form1.OperationalCommands[y].ID == DGV_DisabledCommands.SelectedRows[0].Cells[0].Value.ToString())
                        {
                            Form1.OperationalCommands[y].CommandEnabled = true;
                            found = true;
                            NeedVoiceUpdate = true;
                        }
                    }
                }
                else if (e.ClickedItem.Text == "Delete")
                {
                    if (DGV_DisabledCommands.SelectedRows[0].Cells[3].Value.ToString() == Cmd.CommandAuthers.User)
                    {
                        for (int y = 0; y < Form1.OperationalCommands.Count; y++)
                        {
                            if (Form1.OperationalCommands[y].ID == DGV_DisabledCommands.SelectedRows[0].Cells[0].Value.ToString())
                            {

                                Form1.OperationalCommands.Remove(Form1.OperationalCommands[y]);
                                found = true;
                            }
                        }
                    }
                    else { Form1.Say("You can only disable a command you did  not make, you cannot delete it."); }
                    
                }

                if (found)
                {
                    FileListForm.SearchCleared = false;

                    DGV_DisabledCommands.Rows.Clear();

                    foreach (Cmd s in Form1.OperationalCommands)
                    {
                        DGV_DisabledCommands.Rows.Add(new string[] { s.ID, s.CommandPhrase.Split("|".ToCharArray())[0], s.Action, s.CommandAuther, s.CommandEnabled.ToString(), s.SuccessResponce });
                    }
                }
                else
                {
                    Form1.Say("I failed to find the command to " + e.ClickedItem.Text + " it");
                }
            }
            else { Form1.Say("Please select a command to " + e.ClickedItem.Text); }
        }

        private void CMenu_DisabledFiles_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            if (DGV_DisabledFiles.SelectedRows.Count != 0)
            {
                bool found = false;


                if (e.ClickedItem.Text == "Enable")
                {

                    for (int y = 0; y < FileList.FilesList.Count; y++)
                    {
                        if (FileList.FilesList[y].URL == DGV_DisabledFiles.SelectedRows[0].Cells[1].Value.ToString())
                        {
                            FileList.FilesList[y].Enabled = true;
                            found = true;
                        }
                    }
                }
                else if (e.ClickedItem.Text == "Delete")
                {
                    DialogResult res = MessageBox.Show("Are you sure you want to delete " + DGV_DisabledFiles.SelectedRows[0].Cells[1].Value.ToString(), Settings.Default.MyName, MessageBoxButtons.YesNo);

                    if (res == DialogResult.Yes)
                    {
                        for (int y = 0; y < FileList.FilesList.Count; y++)
                        {
                            if (FileList.FilesList[y].URL == DGV_DisabledFiles.SelectedRows[0].Cells[1].Value.ToString())
                            {
                                File.Delete(DGV_DisabledFiles.SelectedRows[0].Cells[1].Value.ToString());

                                FileList.FilesList.Remove(FileList.FilesList[y]);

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

                    foreach (FileListItem f in FileList.FilesList)
                    {
                        DGV_DisabledFiles.Rows.Add(new string[] { f.Title, f.URL, f.Extension, f.Enabled.ToString(), f.Calls.ToString(), f.Params });
                    }
                }
                else
                {
                    Form1.Say("I failed to find the file in my databases to " + e.ClickedItem.Text + " it");
                }
            }
            else { Form1.Say("Please select a file to " + e.ClickedItem.Text); }
        }

        private void TB_SleepTimeout_TextChanged(object sender, EventArgs e)
        {
            bool badinput = false;
            for (int x = 0; x < TB_SleepTimeout.Text.Length; x++)
            {
                if (!FileList.HasA(TB_SleepTimeout.Text.Substring(x, 1), NewFxCmdForm.Numbers))
                {
                    badinput = true;
                }
            }

            if (badinput) { TB_SleepTimeout.Text = ""; new NB(this.Icon.ToBitmap(), "Please only enter numbers in the sleep timeout text box", "Settings Input error", null); }
            else if (TB_SleepTimeout.Text!="")
            { Settings.Default.SleepTimeOut_Seconds = Convert.ToInt32(TB_SleepTimeout.Text); }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void SettingsForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            DGV_Doc_Folder_Set();
            Settings.Default.Save();

            if (NeedFileListUpdate)
            {
                new Thread(FileList.Update).Start();
                Form1.Say("I am rescanning the files with the changes and then updating my voice commands");
                Form1.UpdateVoiceCommands(false);
            }
            else if(NeedVoiceUpdate)
            {
                Form1.Say("Updating Commands");
                this.Hide();
                Form1.UpdateVoiceCommands(false);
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

            Form1.Cw(">>>DGV_Doc_Folder_Set");

            for (int y = 0; y < DGV_Doc_Folders.Rows.Count - 1; y++)
            {
                if (!DGV_Doc_Folders.Rows[y].IsNewRow)
                {
                    DGV_Doc_Folders.Rows[y].Cells[1].Value = "Delete";
                    if (DGV_Doc_Folders.Rows[y].Cells[0].Value == null)
                    {
                        DGV_Doc_Folders.Rows[y].Cells[0].Style.BackColor = Color.Red;
                        Form1.Cw("DGV_Doc_Folder_Set> Row[" + y + "].Cell[0].Value is null. Shouldn't happen");
                    }
                    else if (Directory.Exists(DGV_Doc_Folders.Rows[y].Cells[0].Value.ToString()))
                    {
                        Settings.Default.DocumentsLibrary.Add(DGV_Doc_Folders.Rows[y].Cells[0].Value.ToString());
                        Form1.Cw("Adding Directory: " + DGV_Doc_Folders.Rows[y].Cells[0].Value.ToString());
                        DGV_Doc_Folders.Rows[y].Cells[0].Style.BackColor = DGV_Doc_Folders.BackgroundColor;
                    }
                    else
                    {
                        DGV_Doc_Folders.Rows[y].Cells[0].Style.BackColor = Color.Red;
                    }
                }
            }
        }
    }
}
