using System;
using System.Collections.Generic;
using System.IO;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using Your_AI.Properties;

namespace Your_AI
{
    public partial class MusicLibrary : Form
    {
        int SetPos;
        public static string Searched;
        public static string LastSearch;
        private List<FileListItem> SearchResults;
        bool SearchCleared;
        bool Searching;
        bool InterfaceCalmed;
        bool live;
        public static string[] WordSeperators { get { return new string[] { " ", "-", ".", "_", "|", "<", ">" }; } }
        public static bool MediaUpdated;
        public static bool MediaUpdating;

        public MusicLibrary()
        {
            Searched = "";
            LastSearch = "";
            SearchResults = new List<FileListItem>();
            live = true;

            InitializeComponent();
            BTN_Mute.BackgroundImage = Form2.MuteIcon;
            BTN_DecreaseVolume.BackgroundImage = Form2.Render(Resources.DeAlfa_LessVol_100);
            BTN_IncreaseVolume.BackgroundImage = Form2.Render(Resources.DeAlfa_MoreVol_100);
            BTN_Next.BackgroundImage = Form2.Render(Resources.DeAlfa_Next_100);
            BTN_PlayPause.BackgroundImage = Form2.PlayIcon;
            BTN_Previous.BackgroundImage = Form2.Render(Resources.DeAlfa_Previous_100);
            BTN_Shuffle.BackgroundImage = Form2.Render(Resources.icons8_shuffle_100);
            PB_CP_CurrentSongImage.BackgroundImage = Form2.CurrentAlbumArtIcon ;
            UpdateLists();

            DGV_AllSongs.Sort(DGV_AllSongs.Columns[0], System.ComponentModel.ListSortDirection.Ascending);
            DGV_DisabledSongs.Sort(DGV_DisabledSongs.Columns[0], System.ComponentModel.ListSortDirection.Ascending);

            TB_Volume.Value = Settings.Default.Volume;

            PI_RefreshingLibraries.Visible = false;
            
            this.Show();
            timer1.Start();

            new Thread(CreateSearchResults).Start();
        }
        
        public static string MakeLowerCase(string source)
        {
            string Ret = source;

            Ret = Ret.Replace("A", "a");
            Ret = Ret.Replace("B", "b");
            Ret = Ret.Replace("C", "c");
            Ret = Ret.Replace("D", "d");
            Ret = Ret.Replace("E", "e");
            Ret = Ret.Replace("F", "f");
            Ret = Ret.Replace("G", "g");
            Ret = Ret.Replace("H", "h");
            Ret = Ret.Replace("I", "i");
            Ret = Ret.Replace("J", "j");
            Ret = Ret.Replace("K", "k");
            Ret = Ret.Replace("L", "l");
            Ret = Ret.Replace("M", "m");
            Ret = Ret.Replace("N", "n");
            Ret = Ret.Replace("O", "o");
            Ret = Ret.Replace("P", "p");
            Ret = Ret.Replace("Q", "q");
            Ret = Ret.Replace("R", "r");
            Ret = Ret.Replace("S", "s");
            Ret = Ret.Replace("T", "t");
            Ret = Ret.Replace("U", "u");
            Ret = Ret.Replace("V", "v");
            Ret = Ret.Replace("W", "w");
            Ret = Ret.Replace("X", "x");
            Ret = Ret.Replace("Y", "y");
            Ret = Ret.Replace("Z", "z");

            return Ret;
        }

        public void CreateSearchResults()
        {
            while(!Form2.KillCalled&&live)
            {
                try
                {
                    if (TB_Search.Text != "" && LastSearch != TB_Search.Text)
                    {
                        string MySearch = TB_Search.Text;
                        Searching = true;

                        SearchResults = new List<FileListItem>();

                        int c = 0;

                        while (c < FL.FilesList.Count && live)
                        {
                            if (TB_Search.Text != MySearch)
                            {
                                if (TB_Search.Text == "")
                                {
                                    c = FL.FilesList.Count + 5;
                                    Searching = false;
                                    SearchResults = new List<FileListItem>();
                                    MySearch = "";
                                    Searching = false;
                                }
                                else
                                {
                                    SearchResults = new List<FileListItem>();
                                    c = 0;
                                    MySearch = TB_Search.Text;
                                }

                            }
                            else
                            {
                                Searching = true;
                                FileListItem fli = FL.FilesList[c];


                                string[] bails = new string[] { fli.Title, fli.Params, fli.URL };
                                int b = 0;
                                string needle = MakeLowerCase(MySearch);

                                bool MightAdd = true;
                                while (MightAdd && b < bails.Length)
                                {
                                    string haystack = MakeLowerCase(bails[b]);
                                    b++;
                                    if (haystack.Contains(needle) && fli.Enabled)
                                    {

                                        int f = 0;

                                        while (MightAdd && f < WordSeperators.Count() && live)
                                        {
                                            string bb = WordSeperators[f];

                                            string[] haywords = haystack.Split(new string[] { bb }, StringSplitOptions.RemoveEmptyEntries);
                                            string[] needlewords = needle.Split(new string[] { bb }, StringSplitOptions.RemoveEmptyEntries);

                                            int x = 0;
                                            int maches = 0;

                                            while (x < haywords.Count() && maches < needlewords.Count() && MightAdd && live)
                                            {
                                                string nw = needlewords[maches];
                                                string hw = haywords[x];

                                                if (hw.StartsWith(nw))
                                                { maches++; }

                                                x++;
                                            }

                                            if (maches == needlewords.Count())
                                            {
                                                if (FL.CaseCompare(fli.Extension, Settings.Default.MusicExtensions, true))
                                                {
                                                    SearchResults.Add(fli);
                                                }
                                                MightAdd = false;
                                            }
                                            f++;
                                        }
                                    }
                                }


                                c++;
                            }
                        }
                        Searching = false;
                        LastSearch = MySearch;
                    }
                    else { Searching = false; }
                }
                catch (Exception ex)
                {
                    new ExHandle(ex, "Failure returning search results, ", false, true);
                }

                Thread.Sleep(300);
            }
        }

        public void UpdateLists()
        {
            Form2.Cw("Updating Music Library Lists");

            if (DGV_AllSongs.Rows.Count != 0) { DGV_AllSongs.Rows.Clear(); }
            if (DGV_DisabledSongs.Rows.Count != 0) { DGV_DisabledSongs.Rows.Clear(); }
            if (DGV_LibFolders.Rows.Count != 0) { DGV_LibFolders.Rows.Clear(); }
            if (DGV_Exts.Rows.Count != 0) { DGV_Exts.Rows.Clear(); }

            Wait:
            if(FL.Loaded)
            {
                for (int e = 0; e < Settings.Default.MusicExtensions.Count; e++)
                {
                    for (int f = 0; f < FL.FilesList.Count; f++)
                    {
                        if (FL.CaseCompare(FL.FilesList[f].Extension, Settings.Default.MusicExtensions[e], true))
                        {
                            FileListItem fli = FL.FilesList[f];
                            List<string> SongInfo = new List<string>();

                            if (fli.Params.Contains(FileListItem.Param.OverRideTitle))
                            { SongInfo.Add(fli.GetParam(FileListItem.Param.OverRideTitle)); }
                            else if (fli.Params.Contains(FileListItem.Param.Title))
                            { SongInfo.Add(fli.GetParam(FileListItem.Param.Title)); }
                            else { SongInfo.Add(fli.Title); }

                            SongInfo.Add(fli.URL);

                            if (fli.Params.Contains(FileListItem.Param.OverRideArtist))
                            { SongInfo.Add(fli.GetParam(FileListItem.Param.OverRideArtist)); }
                            else
                            { SongInfo.Add(fli.GetParam(FileListItem.Param.Artist)); }

                            SongInfo.Add(fli.GetParam(FileListItem.Param.BPM));
                            SongInfo.Add(fli.GetParam(FileListItem.Param.Length));
                            SongInfo.Add(fli.GetParam(FileListItem.Param.Image));

                            if (fli.Enabled)
                            {
                                DGV_AllSongs.Rows.Add(SongInfo.ToArray());
                            }
                            else
                            {
                                DGV_DisabledSongs.Rows.Add(SongInfo.ToArray());
                            }
                        }
                    }
                }
                
            }
            else { MediaUpdating = true; goto Wait; }
            
            foreach(string s in Settings.Default.MusicExtensions)
            {
                DGV_Exts.Rows.Add(new string[] { s, "Delete" });
            }

            foreach (string s in Settings.Default.MusicLibrary)
            {
                DGV_LibFolders.Rows.Add(new string[] { s, "Delete" });
            }

            foreach (string s in Settings.Default.PiecesToRemoveFromTitles)
            {
                DGV_RemoveFromSongTitle.Rows.Add(new string[] { s, "Delete" });
            }

            foreach (string s in Settings.Default.RemoveFromBeginningOfMedia)
            {
                DGV_RemoveFromBeginging.Rows.Add(new string[] { s, "Delete" });
            }

            Form2.Cw("Lists Updated");
        }
        private void MusicLibrary_FormClosing(object sender, FormClosingEventArgs e)
        {
            Form2.Cw("Closing Music Form");
        }
                  
        private void BTN_PlayPause_MouseEnter(object sender, EventArgs e)
        {
            BTN_PlayPause.BackColor = Color.FromArgb(81, 142, 206);
        }

        private void BTN_PlayPause_MouseLeave(object sender, EventArgs e)
        {
            BTN_PlayPause.BackColor = Color.Transparent;
        }

        private void Timer1_Tick(object sender, EventArgs e)
        {
            #region Playing controls/Text boxes
            if (this.BTN_PlayPause.BackgroundImage != Form2.PlayIcon)
            { this.BTN_PlayPause.BackgroundImage = Form2.PlayIcon; }

            if (this.PB_CP_CurrentSongImage.Image != Form2.CurrentAlbumArtIcon)
            { this.PB_CP_CurrentSongImage.Image = Form2.CurrentAlbumArtIcon; }

            if (MediaControl.IsPlaying)
            {
                string sTotal = "";
                string sPos = "";

                if ((int)MediaControl.Player.Ctlcontrols.currentItem.duration / 60>60)
                {
                    sPos = FL.TimeFormat((int)MediaControl.Player.Ctlcontrols.currentPosition / 3600) + 
                        ":" + FL.TimeFormat((int)MediaControl.Player.Ctlcontrols.currentPosition / 60 - (int)(MediaControl.Player.Ctlcontrols.currentPosition / 3600) * 60) + 
                        ":" + FL.TimeFormat((int)MediaControl.Player.Ctlcontrols.currentPosition - ((int)MediaControl.Player.Ctlcontrols.currentPosition / 60) * 60);

                    //currentItem.duration
                    sTotal = FL.TimeFormat((int)MediaControl.Player.Ctlcontrols.currentItem.duration / 3600) +
                        ":" + FL.TimeFormat((int)MediaControl.Player.Ctlcontrols.currentItem.duration / 60 - (int)(MediaControl.Player.Ctlcontrols.currentItem.duration / 3600) * 60) +
                        ":" + FL.TimeFormat((int)MediaControl.Player.Ctlcontrols.currentItem.duration - ((int)MediaControl.Player.Ctlcontrols.currentItem.duration / 60) * 60);
                }
                else
                {
                    sPos = FL.TimeFormat((int)MediaControl.Player.Ctlcontrols.currentPosition / 60) + 
                        ":" + FL.TimeFormat((int)MediaControl.Player.Ctlcontrols.currentPosition - ((int)MediaControl.Player.Ctlcontrols.currentPosition / 60) * 60);
                    sTotal = FL.TimeFormat((int)MediaControl.Player.Ctlcontrols.currentItem.duration / 60) + 
                        ":" + FL.TimeFormat((int)MediaControl.Player.Ctlcontrols.currentItem.duration - ((int)MediaControl.Player.Ctlcontrols.currentItem.duration / 60) * 60);
                }

                L_CurrentTime.Text = sPos;
                L_TotalTime.Text = sTotal;
                
                if(TB_SongPosition.Maximum != (int)MediaControl.Player.Ctlcontrols.currentItem.duration)
                { TB_SongPosition.Maximum = (int)MediaControl.Player.Ctlcontrols.currentItem.duration; }                
                
                SetPos = (int)MediaControl.Player.Ctlcontrols.currentPosition;
                if (TB_SongPosition.Value != SetPos)
                { TB_SongPosition.Value = SetPos; }
                InterfaceCalmed = false;
            }
            else
            {
                if(!InterfaceCalmed)
                {

                    L_CurrentTime.Text = "";
                    L_TotalTime.Text = "";
                    TB_SongPosition.Value = 0;
                    TB_SongPosition.Maximum = 100;
                    InterfaceCalmed = true;
                }                
            }
            if(TB_Volume.Value != Settings.Default.Volume)
            { TB_Volume.Value = Settings.Default.Volume; }
            
            if(TB_SongTitle.Text != MediaControl.CurrentSongTitle)
            { TB_SongTitle.Text = MediaControl.CurrentSongTitle; }

            if (TB_CP_CurrentSongArtist.Text != MediaControl.CurrentSongArtist)
            { TB_CP_CurrentSongArtist.Text = MediaControl.CurrentSongArtist; }

            if (TB_SongUrl.Text != MediaControl.Player.URL)
            { TB_SongUrl.Text = MediaControl.Player.URL; }
            
            #endregion

            #region Mute Icon
            if(BTN_Mute.BackgroundImage != Form2.MuteIcon)
            { BTN_Mute.BackgroundImage = Form2.MuteIcon; }
            #endregion

            #region Animations
            if (Searching)
            { if (PI_SearchIndicated.Location.Y != 8) { PI_SearchIndicated.Location = new Point(608, 3); PI_SearchIndicated.Size = new Size(50, 50); } }
            else
            { if (PI_SearchIndicated.Location.Y != 800) { PI_SearchIndicated.Location = new Point(800, 800); PI_SearchIndicated.Size = new Size(49, 49); } }

            if(MediaControl.Loading || MediaUpdating)
            {
                PI_RefreshingLibraries.Visible = true;
                PI_RefreshingLibraries.Size = new Size(PI_RefreshingLibraries.Width + 1, PI_RefreshingLibraries.Height + 1);
            }
            else
            {
                PI_RefreshingLibraries.Visible = false;
                PI_RefreshingLibraries.Size = new Size(PI_RefreshingLibraries.Width - 1, PI_RefreshingLibraries.Height - 1);
            }
            #endregion

            #region Search Results
            if ((TB_Search.Text != "" && LastSearch != Searched)||Searching||(TB_Search.Text != "" && SearchResults.Count() != DGV_Search.Rows.Count))
            {
                if (DGV_Search.Rows.Count != 0)
                { DGV_Search.Rows.Clear(); }
                int nu = 0;

                redo:
                List<FileListItem> SNow = SearchResults;

                Searched = TB_Search.Text;

                try
                {
                    foreach (FileListItem fli in SNow)
                    {
                        List<string> SongInfo = new List<string>();

                        if (fli.Params.Contains(FileListItem.Param.OverRideTitle))
                        { SongInfo.Add(fli.GetParam(FileListItem.Param.OverRideTitle)); }
                        else if (fli.Params.Contains(FileListItem.Param.Title))
                        { SongInfo.Add(fli.GetParam(FileListItem.Param.Title)); }
                        else { SongInfo.Add(fli.Title); }

                        SongInfo.Add(fli.URL);

                        if (fli.Params.Contains(FileListItem.Param.OverRideArtist))
                        { SongInfo.Add(fli.GetParam(FileListItem.Param.OverRideArtist)); }
                        else
                        { SongInfo.Add(fli.GetParam(FileListItem.Param.Artist)); }

                        SongInfo.Add(fli.GetParam(FileListItem.Param.BPM));
                        SongInfo.Add(fli.GetParam(FileListItem.Param.Length));
                        SongInfo.Add(fli.GetParam(FileListItem.Param.Image));

                        DGV_Search.Rows.Add(SongInfo.ToArray()); nu++;

                        for (int c = 1; c < DGV_Search.Rows.Count; c++)
                        {
                            if (DGV_Search.Rows[c].Cells[1].ToString() == DGV_Search.Rows[0].Cells[1].ToString()) { FL.SuspectedDuplication = true; }
                        }
                    }
                }
                catch (Exception ex) { new ExHandle(ex, true); goto redo; }
                
                SearchCleared = false;
            }
            else if(TB_Search.Text != "" && TB_Search.Text == Searched)
            { SearchCleared = false; }
            else
            {
                if (!SearchCleared)
                {
                    if (DGV_Search.Rows.Count != 0)
                    { DGV_Search.Rows.Clear(); }
                    DGV_Search.Rows.Add("Just type in the search bar");
                    PI_SearchIndicated.Location = new Point(800, 800);
                    SearchCleared = true;
                }                
            }
            #endregion

            if(MediaUpdated) { UpdateLists(); MediaUpdated = false; MediaUpdating = false; }
            
            if (!live) { timer1.Stop(); }
        } 

        private void CMenu_DGV_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

            CMenu_DGV.Hide();

            string Title = "";
                string URL = "";

            if (DGV_AllSongs.SelectedRows.Count != 0)
            {
                Title = DGV_AllSongs.SelectedRows[0].Cells[0].Value.ToString();
                URL = DGV_AllSongs.SelectedRows[0].Cells[1].Value.ToString();
            }
            else if (DGV_Search.SelectedRows.Count != 0)
            {
                if (DGV_Search.SelectedRows[0].Cells[0].Value.ToString() != "Just type in the search bar")
                {
                    Title = DGV_Search.SelectedRows[0].Cells[0].Value.ToString();
                    URL = DGV_Search.SelectedRows[0].Cells[1].Value.ToString();
                }
                else
                { return; }
            }
            else if (DGV_DisabledSongs.SelectedRows.Count != 0)
            {
                Title = DGV_DisabledSongs.SelectedRows[0].Cells[0].Value.ToString();
                URL = DGV_DisabledSongs.SelectedRows[0].Cells[1].Value.ToString();
            }
            else
            {
                Form2.Say("Please select a song for me to " + e.ClickedItem.Text);
                return;
            }

            Form2.Cw("You clicked : " + e.ClickedItem.Text);

            if (e.ClickedItem.Text == "Play")
            {
                MediaControl.Play(URL);
            }
            else if (e.ClickedItem.Text == "Play Next")
            {
                MediaControl.PlayNext.Add(URL);
            }
            else if (e.ClickedItem.Text == "I Like This")
            {
                bool found = false;
                for(int b =0; b < FL.FilesList.Count; b++)
                {
                    if(FL.FilesList[b].URL == URL)
                    {
                        FL.FilesList[b].SetParam(FileListItem.Param.ILikeThis, "True");
                        found = true;
                    }
                }
                if(!found)
                {
                    Form2.Say("I could not find the file in my file list database to mark that you like it");
                }
            }
            else if (e.ClickedItem.Text == "1 star")
            {
                bool found = false;
                for (int b = 0; b < FL.FilesList.Count; b++)
                {
                    if (FL.FilesList[b].URL == URL)
                    {
                        FL.FilesList[b].SetParam(FileListItem.Param.Rating, "1");
                        found = true;
                    }
                }
                if (!found)
                {
                    Form2.Say("I could not find the file in my file list database to edit its rating");
                }
            }
            else if (e.ClickedItem.Text == "2 star")
            {
                bool found = false;
                for (int b = 0; b < FL.FilesList.Count; b++)
                {
                    if (FL.FilesList[b].URL == URL)
                    {
                        FL.FilesList[b].SetParam(FileListItem.Param.Rating, "2");
                        found = true;
                    }
                }
                if (!found)
                {
                    Form2.Say("I could not find the file in my file list database to edit its rating");
                }
            }
            else if (e.ClickedItem.Text == "3 star")
            {
                bool found = false;
                for (int b = 0; b < FL.FilesList.Count; b++)
                {
                    if (FL.FilesList[b].URL == URL)
                    {
                        FL.FilesList[b].SetParam(FileListItem.Param.Rating, "3");
                        found = true;
                    }
                }
                if (!found)
                {
                    Form2.Say("I could not find the file in my file list database to edit its rating");
                }
            }
            else if (e.ClickedItem.Text == "4 star")
            {
                bool found = false;
                for (int b = 0; b < FL.FilesList.Count; b++)
                {
                    if (FL.FilesList[b].URL == URL)
                    {
                        FL.FilesList[b].SetParam(FileListItem.Param.Rating, "4");
                        found = true;
                    }
                }
                if (!found)
                {
                    Form2.Say("I could not find the file in my file list database to edit its rating");
                }
            }
            else if (e.ClickedItem.Text == "5 star")
            {
                bool found = false;
                for (int b = 0; b < FL.FilesList.Count; b++)
                {
                    if (FL.FilesList[b].URL == URL)
                    {
                        FL.FilesList[b].SetParam(FileListItem.Param.Rating, "5");
                        found = true;
                    }
                }
                if (!found)
                {
                    Form2.Say("I could not find the file in my file list database to edit its rating");
                }
            }
            else if (e.ClickedItem.Text == "Copy")
            {
                FolderBrowserDialog folda = new FolderBrowserDialog
                {
                    Description = "Where would you like to copy the file(s) to?",
                    ShowNewFolderButton = true,
                    SelectedPath = ""
                };

                DialogResult res = folda.ShowDialog();

                if (res == DialogResult.OK&&folda.SelectedPath!="")
                {
                    string outfolda = folda.SelectedPath;
                    try { Directory.CreateDirectory(outfolda); } catch (Exception ex) { new ExHandle(ex, "Error creating folder for copy, "); }
                    File.Copy(URL, outfolda + Path.GetFileName(URL));
 
                    for (int x = 0; x < FL.FilesList.Count; x++)
                    {
                        if (FL.FilesList[x].URL == URL) { FL.FilesList[x].URL = outfolda + Path.GetFileName(URL); MediaControl.LibLoaded = false; }
                    }
                }

            }
            else if (e.ClickedItem.Text == "Disable")
            {
                for (int y = 0; y < FL.FilesList.Count(); y++)
                {
                    if (FL.FilesList[y].URL == URL)
                    {
                        FL.FilesList[y].Enabled = false; MediaControl.LibLoaded = false;
                    }
                    Application.DoEvents();
                }
                UpdateLists();
            }
            else if (e.ClickedItem.Text == "Enable")
            {
                for (int y = 0; y < FL.FilesList.Count(); y++)
                {
                    if (FL.FilesList[y].URL == URL)
                    {
                        FL.FilesList[y].Enabled = true; MediaControl.LibLoaded = false;
                    }
                }
                UpdateLists();

                
            }
            else if (e.ClickedItem.Text == "Delete")
            {
                if (File.Exists(URL))
                {
                    DialogResult res = MessageBox.Show("Are you sure you want to delete " + Title, URL, MessageBoxButtons.YesNo);
                    if (res == DialogResult.Yes)
                    {
                        File.Delete(URL); MediaControl.LibLoaded = false;
                    }
                }
                else
                {
                    Form2.Say("The file you want to delete is already gone.");
                    new Thread(FL.Update).Start();
                }

            }
            else if (e.ClickedItem.Text == "Properties")
            {

            }
            else if (e.ClickedItem.Text == "Rename")
            {
                GetTextForm NameForm = new GetTextForm(this)
                {
                    Result = Title
                };

                if (NameForm.ShowDialog() == DialogResult.OK)
                {
                    bool found = false;
                    for (int b = 0; b < FL.FilesList.Count; b++)
                    {
                        if (FL.FilesList[b].URL == URL)
                        {
                            FL.FilesList[b].SetParam(FileListItem.Param.OverRideTitle, NameForm.Result);
                            FL.FilesList[b].Title = NameForm.Result;
                            found = true;
                        }
                    }
                    if (!found)
                    {
                        Form2.Say("I could not find the file in my file list database to edit its rating");
                    }
                }
            }
            else if (e.ClickedItem.Text == "Open File Folder")
            {
                if (FL.CountOccurences(URL, Path.GetFileName(URL)) == 1)
                {
                    Process.Start(URL.Replace(Path.GetFileName(URL), ""));
                }
                else
                {
                    Process.Start(URL.Substring(0, URL.Length - Path.GetFileName(URL).Length));
                }
            }
            else
            {
                Form2.Say("I have an unexpected menu insert, " + e.ClickedItem.Text + ". I do not know how to react to it.");
            }

            if (DGV_AllSongs.SelectedRows.Count != 0)
            {
                for (int va = 0; va < DGV_AllSongs.SelectedRows.Count; va++)
                {
                    DGV_AllSongs.SelectedRows[va].Selected = false;
                }
            }

            if (DGV_Search.SelectedRows.Count != 0)
            {
                for (int va = 0; va < DGV_Search.SelectedRows.Count; va++)
                {
                    DGV_Search.SelectedRows[va].Selected = false;
                }
            }

            if (DGV_DisabledSongs.SelectedRows.Count != 0)
            {
                for (int va = 0; va < DGV_DisabledSongs.SelectedRows.Count; va++)
                {
                    DGV_DisabledSongs.SelectedRows[va].Selected = false;
                }
            }
        }

        private void BTN_Previous_Click(object sender, EventArgs e)
        {
            MediaControl.PreviousTrack();
        }

        private void BTN_PlayPause_Click(object sender, EventArgs e)
        {
            if (MediaControl.IsPlaying)
            {
                MediaControl.Pause();
                BTN_PlayPause.BackgroundImage = Your_AI.Properties.Resources.icons8_play_100;
            }
            else
            {
                MediaControl.Play();
                BTN_PlayPause.BackgroundImage = Your_AI.Properties.Resources.icons8_pause_100;
            }
        }

        private void BTN_Next_Click(object sender, EventArgs e)
        {
            MediaControl.NextTrack();
        }
         
        private void BTN_Shuffle_Click(object sender, EventArgs e)
        {
            MediaControl.PlayMusic();
        }

        private void BTN_IncreaseVolume_Click(object sender, EventArgs e)
        {
            MediaControl.IncreaseVolume();
        }  

        private void BTN_DecreaseVolume_Click(object sender, EventArgs e)
        {
            MediaControl.DecreaseVolume();
        }

        private void BTN_Mute_Click(object sender, EventArgs e)
        {
            if (!MediaControl.Muted)
            {
                MediaControl.Mute();
            }
            else
            {
                MediaControl.UnMute();
            }
        }

        private void TB_Volume_Scroll(object sender, EventArgs e)
        {
            MediaControl.SetVolume(TB_Volume.Value);
        }

        private void TB_SongPosition_ValueChanged()
        {

        }
        
        private void TB_SongPosition_Click(object sender, EventArgs e)
        {
            if (MediaControl.IsPlaying)
            {
                int xpos = Cursor.Position.X - this.Location.X - TB_SongPosition.Location.X - 5;
                
                double val = (double)((double)xpos / (double)TB_SongPosition.Width) * (double)TB_SongPosition.Maximum;

                MediaControl.Player.Ctlcontrols.currentPosition = (int)val;

                SetPos = (int)val;
                TB_SongPosition.Value = (int)val;
            }
        }
        
        private void DGV_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                string Title = "";
                string URL = "";

                if (DGV_AllSongs.SelectedRows.Count != 0)
                {
                    Title = DGV_AllSongs.SelectedRows[0].Cells[0].Value.ToString();
                    URL = DGV_AllSongs.SelectedRows[0].Cells[1].Value.ToString();
                }
                else if (DGV_Search.SelectedRows.Count != 0)
                {
                    Title = DGV_Search.SelectedRows[0].Cells[0].Value.ToString();
                    URL = DGV_Search.SelectedRows[0].Cells[1].Value.ToString();
                }
                else if (DGV_DisabledSongs.SelectedRows.Count != 0)
                {
                    Title = DGV_DisabledSongs.SelectedRows[0].Cells[0].Value.ToString();
                    URL = DGV_DisabledSongs.SelectedRows[0].Cells[1].Value.ToString();
                }
                else
                {
                    Form2.Say("Please select a song for me to play");
                    return;
                }

                MediaControl.Play(URL);
            }
            catch (Exception ex) 
            {
                new ExHandle(ex, "Failure while attempting to play media");
            }
        }

        private void TabControl1_Click(object sender, EventArgs e)
        {
            if (DGV_AllSongs.SelectedRows.Count!=0)
            {
                for (int va = 0; va < DGV_AllSongs.SelectedRows.Count; va++)
                {
                    DGV_AllSongs.SelectedRows[va].Selected = false;
                }
            }
            
            if (DGV_Search.SelectedRows.Count != 0)
            {
                for (int va = 0; va < DGV_Search.SelectedRows.Count; va++)
                {
                    DGV_Search.SelectedRows[va].Selected = false;
                }
            }
            
            if (DGV_DisabledSongs.SelectedRows.Count != 0)
            {
                for (int va = 0; va < DGV_DisabledSongs.SelectedRows.Count; va++)
                {
                    DGV_DisabledSongs.SelectedRows[va].Selected = false;
                }
            }
        }

        private void MusicLibrary_DragDrop(object sender, DragEventArgs e)
        {
            Form2.Cw("Object dragged in: " + e.Data.GetData("string") + "\n\nAllowedEffects: " + e.AllowedEffect.ToString() + "\n\nEffect: " + e.Effect.ToString() + "\n\nKeyState:" + e.KeyState.ToString());
        }

        private void DGV_AllSongs_GiveFeedback(object sender, GiveFeedbackEventArgs e)
        {
            
        }

        private void CMenu_Playing_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            if (e.ClickedItem.Text == "Copy")
            {
                FolderBrowserDialog folda = new FolderBrowserDialog
                {
                    Description = "Where would you like to copy the file(s) to?",
                    ShowNewFolderButton = true,
                    SelectedPath = ""
                };

                CMenu_DGV.Hide();

                DialogResult res = folda.ShowDialog();

                if (res == DialogResult.OK && folda.SelectedPath != "")
                {
                    MediaControl.NextTrack();
                    string outfolda = folda.SelectedPath;
                    try { Directory.CreateDirectory(outfolda); } catch (Exception ex) { new ExHandle(ex, "Error creating folder for copy, "); }
                    File.Copy(MediaControl.Player.URL, outfolda + Path.GetFileName(MediaControl.Player.URL));

                    for (int x = 0; x < FL.FilesList.Count; x++)
                    {
                        if (FL.FilesList[x].URL == MediaControl.Player.URL) { FL.FilesList[x].URL = outfolda + Path.GetFileName(MediaControl.Player.URL); MediaControl.LibLoaded = false; }
                    }
                }

            }
            else if (e.ClickedItem.Text == "I Like This")
            {
                bool found = false;
                for (int b = 0; b < FL.FilesList.Count; b++)
                {
                    if (FL.FilesList[b].URL == TB_SongUrl.Text)
                    {
                        FL.FilesList[b].SetParam(FileListItem.Param.ILikeThis, "True");
                        found = true;
                    }
                }
                if (!found)
                {
                    Form2.Say("I could not find the file in my file list database to mark that you like it");
                }
            }
            else if (e.ClickedItem.Text == "1 star")
            {
                bool found = false;
                for (int b = 0; b < FL.FilesList.Count; b++)
                {
                    if (FL.FilesList[b].URL == TB_SongUrl.Text)
                    {
                        FL.FilesList[b].SetParam(FileListItem.Param.Rating, "1");
                        found = true;
                    }
                }
                if (!found)
                {
                    Form2.Say("I could not find the file in my file list database to edit its rating");
                }
            }
            else if (e.ClickedItem.Text == "2 star")
            {
                bool found = false;
                for (int b = 0; b < FL.FilesList.Count; b++)
                {
                    if (FL.FilesList[b].URL == TB_SongUrl.Text)
                    {
                        FL.FilesList[b].SetParam(FileListItem.Param.Rating, "2");
                        found = true;
                    }
                }
                if (!found)
                {
                    Form2.Say("I could not find the file in my file list database to edit its rating");
                }
            }
            else if (e.ClickedItem.Text == "3 star")
            {
                bool found = false;
                for (int b = 0; b < FL.FilesList.Count; b++)
                {
                    if (FL.FilesList[b].URL == TB_SongUrl.Text)
                    {
                        FL.FilesList[b].SetParam(FileListItem.Param.Rating, "3");
                        found = true;
                    }
                }
                if (!found)
                {
                    Form2.Say("I could not find the file in my file list database to edit its rating");
                }
            }
            else if (e.ClickedItem.Text == "4 star")
            {
                bool found = false;
                for (int b = 0; b < FL.FilesList.Count; b++)
                {
                    if (FL.FilesList[b].URL == TB_SongUrl.Text)
                    {
                        FL.FilesList[b].SetParam(FileListItem.Param.Rating, "4");
                        found = true;
                    }
                }
                if (!found)
                {
                    Form2.Say("I could not find the file in my file list database to edit its rating");
                }
            }
            else if (e.ClickedItem.Text == "5 star")
            {
                bool found = false;
                for (int b = 0; b < FL.FilesList.Count; b++)
                {
                    if (FL.FilesList[b].URL == TB_SongUrl.Text)
                    {
                        FL.FilesList[b].SetParam(FileListItem.Param.Rating, "5");
                        found = true;
                    }
                }
                if (!found)
                {
                    Form2.Say("I could not find the file in my file list database to edit its rating");
                }
            }
            else if (e.ClickedItem.Text == "Rename")
            {
                GetTextForm NameForm = new GetTextForm(this)
                {
                    Result = TB_SongTitle.Text
                };

                if (NameForm.ShowDialog() == DialogResult.OK)
                {
                    bool found = false;
                    for (int b = 0; b < FL.FilesList.Count; b++)
                    {
                        if (FL.FilesList[b].URL == TB_SongUrl.Text)
                        {
                            FL.FilesList[b].SetParam(FileListItem.Param.OverRideTitle, NameForm.Result);
                            FL.FilesList[b].Title = NameForm.Result;
                            found = true;
                        }
                    }
                    if (!found)
                    {
                        Form2.Say("I could not find the file in my file list database to edit its rating");
                    }
                }
            }
            else if (e.ClickedItem.Text == "Disable")
            {
                for (int y = 0; y < FL.FilesList.Count(); y++)
                {
                    if (FL.FilesList[y].URL == MediaControl.Player.URL)
                    {
                        FL.FilesList[y].Enabled = false; MediaControl.LibLoaded = false;
                    }
                }
                UpdateLists();
            }
            else if (e.ClickedItem.Text == "Enable")
            {
                for (int y = 0; y < FL.FilesList.Count(); y++)
                {
                    if (FL.FilesList[y].URL == MediaControl.Player.URL)
                    {
                        FL.FilesList[y].Enabled = true; MediaControl.LibLoaded = false;
                    }
                }
                UpdateLists();
            }
            else if (e.ClickedItem.Text == "Delete")
            {
                if (File.Exists(MediaControl.Player.URL))
                {
                    DialogResult res = MessageBox.Show("Are you sure you want to delete " + TB_SongTitle.Text, MediaControl.Player.URL, MessageBoxButtons.YesNo);
                    if (res == DialogResult.Yes)
                    {
                        MediaControl.NextTrack();
                        File.Delete(MediaControl.Player.URL); MediaControl.LibLoaded = false;
                    }
                }
                else
                {
                    Form2.Say("The file you want to delete is already gone.");
                    new Thread(FL.Update).Start();
                }

            }
            else if (e.ClickedItem.Text == "Properties")
            {

            }
            else if (e.ClickedItem.Text == "Open File Folder")
            {
                if (FL.CountOccurences(MediaControl.Player.URL, Path.GetFileName(MediaControl.Player.URL)) == 1)
                {
                    Process.Start(MediaControl.Player.URL.Replace(Path.GetFileName(MediaControl.Player.URL), ""));
                }
                else
                {
                    Process.Start(MediaControl.Player.URL.Substring(0, MediaControl.Player.URL.Length - Path.GetFileName(MediaControl.Player.URL).Length));
                }
            }
            else
            {
                Form2.Say("I have an unexpected menu insert, " + e.ClickedItem.Text + ". I do not know how to react to it.");
            }

            if (DGV_AllSongs.SelectedRows.Count != 0)
            {
                for (int va = 0; va < DGV_AllSongs.SelectedRows.Count; va++)
                {
                    DGV_AllSongs.SelectedRows[va].Selected = false;
                }
            }

            if (DGV_Search.SelectedRows.Count != 0)
            {
                for (int va = 0; va < DGV_Search.SelectedRows.Count; va++)
                {
                    DGV_Search.SelectedRows[va].Selected = false;
                }
            }

            if (DGV_DisabledSongs.SelectedRows.Count != 0)
            {
                for (int va = 0; va < DGV_DisabledSongs.SelectedRows.Count; va++)
                {
                    DGV_DisabledSongs.SelectedRows[va].Selected = false;
                }
            }
        }

        private void CMenu_Playing_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            bool notfound = true;
            for (int f = 0; f < FL.FilesList.Count; f++)
            {
                if (FL.FilesList[f].URL == MediaControl.Player.URL)
                {
                    if (FL.FilesList[f].Enabled)
                    { toolStripMenuItem8.Text = "Disable"; }
                    else
                    { toolStripMenuItem8.Text = "Enable"; }
                    notfound = false;
                }
            }

            if(notfound)
            { toolStripMenuItem8.Enabled = false; }
        }

        private void DGV_DisabledSongs_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (DGV_DisabledSongs.SelectedRows.Count != 0)
            {
                MediaControl.Play(DGV_DisabledSongs.SelectedRows[0].Cells[1].Value.ToString());
            }
        }

        private void DGV_Search_DoubleClick(object sender, EventArgs e)
        {
            if (DGV_Search.SelectedRows.Count != 0)
            {
                MediaControl.Play(DGV_Search.SelectedRows[0].Cells[1].Value.ToString());
            }
        }

        private void BTN_RescanLibaries_Click(object sender, EventArgs e)
        {
            FL.UpdateAllAsync();
        }
        
        private void DGV_Exts_UserAddedRow(object sender, DataGridViewRowEventArgs e)
        {
            for (int i = 0; i < DGV_Exts.Rows.Count - 1; i++)
            { DGV_Exts.Rows[i].Cells[1].Value = "Delete"; }
        }

        private void DGV_Exts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.ColumnIndex == 1 && e.RowIndex != DGV_Exts.Rows.Count-1)
            { DGV_Exts.Rows.RemoveAt(e.RowIndex); }
            DGV_Exts_Set();
        }

        private void DGV_Exts_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            DGV_Exts_Set();
        }

        void DGV_Exts_Set()
        {
            Settings.Default.MusicExtensions = new System.Collections.Specialized.StringCollection();
            for (int vy = 0; vy < DGV_Exts.Rows.Count - 1; vy++)
            {
                if (!DGV_Exts.Rows[vy].IsNewRow)
                {
                    DGV_Exts.Rows[vy].Cells[1].Value = "Delete";
                    if (DGV_Exts.Rows[vy].Cells[0].Value.ToString() != "" && DGV_Exts.Rows[vy].Cells[0].Value.ToString().StartsWith("."))
                    {
                        if (!FL.IsA(DGV_Exts.Rows[vy].Cells[0].Value.ToString(), Settings.Default.MusicExtensions))
                        {
                            Settings.Default.MusicExtensions.Add(DGV_Exts.Rows[vy].Cells[0].Value.ToString());
                            DGV_Exts.Rows[vy].Cells[0].Style.BackColor = DGV_Exts.BackgroundColor;
                        }
                        else
                        {
                            DGV_Exts.Rows[vy].Cells[0].Style.BackColor = Color.Red;
                        }
                    }
                    else
                    {
                        DGV_Exts.Rows[vy].Cells[0].Style.BackColor = Color.Red;
                    }
                }

            }
        }
        
        private void DGV_LibFolders_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 1 && e.RowIndex != DGV_LibFolders.Rows.Count - 1)
            { DGV_LibFolders.Rows.RemoveAt(e.RowIndex); }
            DGV_LibFolders_Set();
        }

        private void BTN_Add_MusicFolder_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                DGV_LibFolders.Rows.Add(new string[] { folderBrowserDialog1.SelectedPath, "Delete" });
            }
            folderBrowserDialog1.SelectedPath = "";
            DGV_LibFolders_Set();
        }

        private void DGV_LibFolders_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            DGV_LibFolders_Set();
        }

        private void DGV_LibFolders_UserAddedRow(object sender, DataGridViewRowEventArgs e)
        {
            DGV_LibFolders_Set();
        }

        void DGV_LibFolders_Set()
        {
            Settings.Default.MusicLibrary = new System.Collections.Specialized.StringCollection();

            for (int y = 0; y < DGV_LibFolders.Rows.Count - 1; y++)
            {
                if (!DGV_LibFolders.Rows[y].IsNewRow)
                {
                    DGV_LibFolders.Rows[y].Cells[1].Value = "Delete";
                    if (DGV_LibFolders.Rows[y].Cells[0].Value == null)
                    {
                        Form2.Cw("DGV_LibFolders_Set> Row[" + y + "].Cell[0].Value is null. Shouldn't happen");
                        DGV_LibFolders.Rows[y].Cells[0].Style.BackColor = Color.Red;
                    }
                    else if (Directory.Exists(DGV_LibFolders.Rows[y].Cells[0].Value.ToString()))
                    {
                        if (!FL.IsA(DGV_LibFolders.Rows[y].Cells[0].Value.ToString(), Settings.Default.MusicLibrary))
                        {
                            Settings.Default.MusicLibrary.Add(DGV_LibFolders.Rows[y].Cells[0].Value.ToString());
                            DGV_LibFolders.Rows[y].Cells[0].Style.BackColor = DGV_LibFolders.BackgroundColor;
                        }
                        else
                        {
                            DGV_LibFolders.Rows[y].Cells[0].Style.BackColor = Color.Red;
                        }                        
                    }
                    else
                    {
                        DGV_LibFolders.Rows[y].Cells[0].Style.BackColor = Color.Red;
                    }
                }

            }
        }

        private void DGV_RemoveFromSongTitle_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 1 && e.RowIndex != DGV_RemoveFromSongTitle.Rows.Count - 1)
            { DGV_RemoveFromSongTitle.Rows.RemoveAt(e.RowIndex); }
            DGV_RemoveFromSonTitle_Set();
        }

        private void DGV_RemoveFromSongTitle_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            DGV_RemoveFromSonTitle_Set();
        }
        
        private void DGV_RemoveFromSongTitle_UserAddedRow(object sender, DataGridViewRowEventArgs e)
        {
            for (int i = 0; i < DGV_RemoveFromSongTitle.Rows.Count - 1; i++)
            { DGV_RemoveFromSongTitle.Rows[i].Cells[1].Value = "Delete"; }
            DGV_RemoveFromSonTitle_Set();
        }

        void DGV_RemoveFromSonTitle_Set()
        {
            Settings.Default.PiecesToRemoveFromTitles = new System.Collections.Specialized.StringCollection();

            for (int y = 0; y < DGV_RemoveFromSongTitle.Rows.Count - 1; y++)
            {
                if (!DGV_RemoveFromSongTitle.Rows[y].IsNewRow)
                {
                    DGV_RemoveFromSongTitle.Rows[y].Cells[1].Value = "Delete";
                    if (DGV_RemoveFromSongTitle.Rows[y].Cells[0].Value == null)
                    {
                        Form2.Cw("DGV_RemoveFromSonTitle_Set> Row[" + y + "].Cell[0].Value is null. Shouldn't happen");
                        DGV_RemoveFromSongTitle.Rows[y].Cells[0].Style.BackColor = Color.Red;
                    }
                    else if (DGV_RemoveFromSongTitle.Rows[y].Cells[0].Value.ToString() != "")
                    {
                        if (!FL.IsA(DGV_RemoveFromSongTitle.Rows[y].Cells[0].Value.ToString(), Settings.Default.PiecesToRemoveFromTitles))
                        {
                            Settings.Default.PiecesToRemoveFromTitles.Add(DGV_RemoveFromSongTitle.Rows[y].Cells[0].Value.ToString());
                            DGV_RemoveFromSongTitle.Rows[y].Cells[0].Style.BackColor = DGV_RemoveFromSongTitle.BackgroundColor;
                        }
                        else
                        {
                            DGV_RemoveFromSongTitle.Rows[y].Cells[0].Style.BackColor = Color.Red;
                        }                        
                    }
                    else
                    {
                        DGV_RemoveFromSongTitle.Rows[y].Cells[0].Style.BackColor = Color.Red;
                    }
                }

            }
        }

        private void DGV_RemoveFromBeginging_UserAddedRow(object sender, DataGridViewRowEventArgs e)
        {
            DGV_RemoveFromBeginging_Set();
        }

        private void DGV_RemoveFromBeginging_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 1 && e.RowIndex != DGV_RemoveFromBeginging.Rows.Count - 1)
            { DGV_RemoveFromBeginging.Rows.RemoveAt(e.RowIndex); }
            DGV_RemoveFromBeginging_Set();
        }

        private void DGV_RemoveFromBeginging_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            DGV_RemoveFromBeginging_Set();
        }

        void DGV_RemoveFromBeginging_Set()
        {
            Settings.Default.RemoveFromBeginningOfMedia = new System.Collections.Specialized.StringCollection();

            for (int y = 0; y < DGV_RemoveFromBeginging.Rows.Count - 1; y++)
            {
                if (!DGV_RemoveFromBeginging.Rows[y].IsNewRow)
                {
                    DGV_RemoveFromBeginging.Rows[y].Cells[1].Value = "Delete";
                    if (DGV_RemoveFromBeginging.Rows[y].Cells[0].Value == null)
                    {
                        Form2.Cw("DGV_RemoveFromSonTitle_Set> Row[" + y + "].Cell[0].Value is null. Shouldn't happen");
                        DGV_RemoveFromBeginging.Rows[y].Cells[0].Style.BackColor = Color.Red;
                    }
                    else if (DGV_RemoveFromBeginging.Rows[y].Cells[0].Value.ToString() != "")
                    {
                        if(!FL.IsA(DGV_RemoveFromBeginging.Rows[y].Cells[0].Value.ToString(), Settings.Default.RemoveFromBeginningOfMedia))
                        {
                            Settings.Default.PiecesToRemoveFromTitles.Add(DGV_RemoveFromBeginging.Rows[y].Cells[0].Value.ToString());
                            DGV_RemoveFromBeginging.Rows[y].Cells[0].Style.BackColor = DGV_RemoveFromBeginging.BackgroundColor;
                        }
                        else
                        {
                            DGV_RemoveFromBeginging.Rows[y].Cells[0].Style.BackColor = Color.Red;
                        }
                    }
                    else
                    {
                        DGV_RemoveFromBeginging.Rows[y].Cells[0].Style.BackColor = Color.Red;
                    }
                }

            }
        }

        private void PB_CP_CurrentSongImage_DoubleClick(object sender, EventArgs e)
        {
            new AlbumArtForm(MediaControl.CurrentSongArt);
        }

        private void BTN_AddRemoveBits_Click(object sender, EventArgs e)
        {
            GetTextForm NameForm = new GetTextForm(this)
            {
                Result = ""
            };

            if (NameForm.ShowDialog() == DialogResult.OK)
            {
                DGV_RemoveFromSongTitle.Rows.Add(new string[] { NameForm.Result, "Delete" });
                DGV_RemoveFromSonTitle_Set();
            }
        }

        private void BTN_AddRemoveBegginigs_Click(object sender, EventArgs e)
        {
            GetTextForm NameForm = new GetTextForm(this)
            {
                Result = ""
            };

            if (NameForm.ShowDialog() == DialogResult.OK)
            {
                DGV_RemoveFromBeginging.Rows.Add(new string[] { NameForm.Result, "Delete" });
                DGV_RemoveFromBeginging_Set();
            }
        }

        private void BTN_AddAssociatedFileExtentions_Click(object sender, EventArgs e)
        {
            GetTextForm NameForm = new GetTextForm(this)
            {
                Result = ""
            };

            if (NameForm.ShowDialog() == DialogResult.OK)
            {
                DGV_Exts.Rows.Add(new string[] { NameForm.Result, "Delete" });
                DGV_Exts_Set();
            }
        }
    }
}
