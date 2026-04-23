using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using Your_AI.Windows.Forms;

namespace Your_AI
{
    public partial class CommandsListForm : Form
    {
        string Searched = "";
        string LastSearch = "";
        List<Cmd> SearchResults = new List<Cmd>();
        public static bool SearchCleared = false;
        bool Searching = false;
        bool live = true;
        public static string[] WordSeperators = new string[] { " ", "-", ".", "_", "|", "/", "\\" };
        string SearchField = "";
        string CommandAuther = "";
        
        public CommandsListForm()
        {
            if (Form1.OperationalCommands == null||Form1.OperationalCommands.Count == 0)
            {
                new LogEvent(LogEventTypes.BigProblem, "CommandsListForm>CommanndsListForm()> Form1.OperationalCommands was blank");
                new NB("Operational Commands list was blank, it may be updating", "Cannot load Commmands list database");
                return;
            }
            InitializeComponent();

            foreach(string Au in Cmd.CommandAuthers.All)
            { CB_CommandAuthers.Items.Add(Au); }

            CB_CommandAuthers.Text = "All";
            CB_SearchField.Text = "Command Phrase";

            SearchField = CB_SearchField.Text;
            CommandAuther = CB_CommandAuthers.Text;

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
            while (!Form1.KillCalled && live)
            { 
                if (!this.IsDisposed&&TB_Search.Text != "" && LastSearch != TB_Search.Text)
                {
                    string MySearch = TB_Search.Text;
                    Searching = true;

                    SearchResults = new List<Cmd>();

                    int c = 0;

                    while (c < Form1.OperationalCommands.Count && live)
                    {
                        if (live && TB_Search.Text != MySearch)
                        {
                            if (TB_Search.Text == "")
                            {
                                c = FileList.FilesList.Count + 5;
                                Searching = false;
                                SearchResults = new List<Cmd>();
                                MySearch = "";
                                Searching = false;
                            }
                            else
                            {
                                SearchResults = new List<Cmd>();
                                c = 0;
                                MySearch = TB_Search.Text;
                            }

                        }
                        else
                        {
                            Searching = true;
                            Cmd fli = Form1.OperationalCommands[c];

                            string haystack = "";
                            string needle = MakeLowerCase(MySearch);

                            switch(SearchField)
                            {
                                default:
                                case "Command Phrase":
                                    haystack = MakeLowerCase(fli.CommandPhrase);
                                    break;
                                case "Description":
                                    haystack = MakeLowerCase(fli.Desciption);
                                    break;
                                case "Successful Responces":
                                    haystack = MakeLowerCase(fli.SuccessResponce);
                                    break;
                                case "Command ID":
                                    haystack = MakeLowerCase(fli.ID);
                                    break;
                                case "Command Actions":
                                    haystack = MakeLowerCase(fli.Action);
                                    break;
                                case "File Location":
                                    haystack = MakeLowerCase(fli.URL);
                                    break;
                                case "Parameters":
                                    haystack = MakeLowerCase(fli.Param1);
                                    break;
                            }

                            if (SearchField == "File Location"&& haystack.Contains(needle)&&(fli.CommandAuther == CommandAuther || "All" == CommandAuther))
                            {
                                SearchResults.Add(fli);
                            }
                            else if (haystack.Contains(needle) && (fli.CommandAuther == CommandAuther || "All" == CommandAuther))
                            {
                                bool MightAdd = true;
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
                                        SearchResults.Add(fli);
                                        MightAdd = false;
                                    }

                                    f++;
                                }
                            }
                            c++;
                        }
                    }
                    Searching = false;
                    LastSearch = MySearch;
                }
                else { Searching = false; }

                Thread.Sleep(300);
            }
        }

        public void ShowSearchResults()
        {
            if ((TB_Search.Text != "" && LastSearch != Searched) || Searching || (TB_Search.Text != "" && SearchResults.Count() != DGV.Rows.Count))
            {
                if (DGV.Rows.Count != 0)
                { DGV.Rows.Clear(); }
                int nu = 0;

                List<Cmd> SNow = SearchResults;

                Searched = TB_Search.Text;

                foreach (Cmd C in SNow)
                {
                    DGV.Rows.Add(new string[] { C.ID, C.CommandPhrase.Split("|".ToCharArray(), StringSplitOptions.None)[0], C.Action, C.MinimumConfidence.ToString(), C.CommandEnabled.ToString(), C.SuccessResponce}); nu++;
                }

                SearchCleared = false;
            }
            else if (TB_Search.Text != "" && TB_Search.Text == Searched)
            { SearchCleared = false; }
            else
            {
                if (!SearchCleared)
                {
                    if (DGV.Rows.Count != 0) { DGV.Rows.Clear(); }

                    Wait:
                    if (FileList.Loaded)
                    {
                        foreach (Cmd C in Form1.OperationalCommands)
                        {
                            if (CB_CommandAuthers.Text == "All" || CB_CommandAuthers.Text == C.CommandAuther)
                            {
                                DGV.Rows.Add(new string[] { C.ID, C.CommandPhrase.Split("|".ToCharArray(), StringSplitOptions.None)[0], C.Action, C.MinimumConfidence.ToString(), C.CommandEnabled.ToString(), C.SuccessResponce });
                            }
                        }
                    }
                    else { Thread.Sleep(600); goto Wait; }
                    SearchCleared = true;
                }

            }
        }

        void UpdateLists()
        {
            SearchCleared = false;

            P_SelectedInfo.Visible = false;
            TB_SelectionID.Text = "Info : ";
            if (LV_AlternateCommands.Items.Count != 0) { LV_AlternateCommands.Items.Clear(); }
            TB_Description.Text = "";
        }

        private void CommandsListForm_ResizeEnd(object sender, EventArgs e)
        {
            this.DGV.Size = new System.Drawing.Size(this.Width - P_SelectedInfo.Width-15, this.Height - 45);
        }

        private void CMenu_1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            if (DGV.SelectedRows.Count!=0)
            {
                string ID = DGV.SelectedRows[0].Cells[0].Value.ToString();
                string CommandPhrase = DGV.SelectedRows[0].Cells[1].Value.ToString();

                if (e.ClickedItem.Text == "New")
                {
                    new NewFxCmdForm();
                }
                else if (e.ClickedItem.Text == "Edit")
                {
                    Cmd want = new Cmd();

                    foreach (Cmd op in Form1.OperationalCommands)
                    { if (ID == op.ID) { want = op; } }

                    if (want.CommandPhrase != "" && want.ID != "") { new NewFxCmdForm(want); }
                    else { Form1.Say("When i searched the commands database, i could not locate the command to edit. " + ID); }
                    
                }
                else if (e.ClickedItem.Text == "Disable")
                {
                    for (int y = 0; y < FileList.FilesList.Count(); y++)
                    {
                        if (FileList.FilesList[y].URL == ID)
                        {
                            FileList.FilesList[y].Enabled = false; MediaControl.LibLoaded = false;
                        }
                    }
                    UpdateLists();
                }
                else if (e.ClickedItem.Text == "Enable")
                {
                    for (int y = 0; y < FileList.FilesList.Count(); y++)
                    {
                        if (FileList.FilesList[y].URL == ID)
                        {
                            FileList.FilesList[y].Enabled = true; MediaControl.LibLoaded = false;
                        }
                    }
                    UpdateLists();
                }
                else if (e.ClickedItem.Text == "Delete")
                {
                    if (File.Exists(ID))
                    {
                        DialogResult res = MessageBox.Show("Are you sure you want to delete " + CommandPhrase, ID, MessageBoxButtons.YesNo);
                        if (res == DialogResult.Yes)
                        {
                            File.Delete(ID); MediaControl.LibLoaded = false;
                        }
                    }
                    else
                    {
                        Form1.Say("The file you want to delete is already gone.");
                        new Thread(FileList.Update).Start();
                    }

                }
                else if (e.ClickedItem.Text == "Open File Folder")
                {
                    if (FileList.CountOccurences(ID, Path.GetFileName(ID)) == 1)
                    {
                        Process.Start(ID.Replace(Path.GetFileName(ID), ""));
                    }
                    else
                    {
                        Process.Start(ID.Substring(0, ID.Length - Path.GetFileName(ID).Length));
                    }
                }
                else
                {
                    Form1.Say("I have an unexpected menu insert, " + e.ClickedItem.Text + ". I do not know how to react to it.");
                }
            }
            else
            {
                Form1.Say("Please select a command for me to " + e.ClickedItem.Text);
            }
            
        }

        private void Timer1_Tick(object sender, EventArgs e)
        {
            ShowSearchResults();

            if(!live) { timer1.Stop(); }
        }

        private void DGV_SelectionChanged(object sender, EventArgs e)
        {
            if (DGV.SelectedRows.Count!=0)
            {
                P_SelectedInfo.Visible = true;
                TB_SelectionID.Text = "Info : " + DGV.SelectedRows[0].Cells[0].Value.ToString();
                foreach(Cmd cs in Form1.OperationalCommands)
                {
                    if(cs.ID == DGV.SelectedRows[0].Cells[0].Value.ToString())
                    {
                        if (LV_AlternateCommands.Items.Count != 0) { LV_AlternateCommands.Items.Clear(); }
                        
                        string[] atl = cs.CommandPhrase.Split("|".ToCharArray());
                        for(int al = 1; al<atl.Count(); al++)
                        {
                            LV_AlternateCommands.Items.Add(atl[al]);
                        }

                        TB_Description.Text = cs.Desciption;
                    }
                }
            }
            else
            {
                P_SelectedInfo.Visible = false;
                TB_SelectionID.Text = "Info : ";
                if (LV_AlternateCommands.Items.Count != 0) { LV_AlternateCommands.Items.Clear(); }
                TB_Description.Text = "";
            }
        }

        private void DGV_DoubleClick(object sender, EventArgs e)
        {
            if(DGV.SelectedRows.Count!=0)
            {
                string ID = DGV.SelectedRows[0].Cells[0].Value.ToString();

                Cmd want = new Cmd();

                foreach (Cmd op in Form1.OperationalCommands)
                { if (ID == op.ID) { want = op; } }

                if (want.CommandPhrase != "" && want.ID != "") { new NewFxCmdForm(want); }
                else { Form1.Say("When i searched the commands database, i could not locate the command to edit. " + ID); }
            }
        }

        private void BTN_AddCommand_Click(object sender, EventArgs e)
        {
            new NewFxCmdForm();
        }

        private void CB_CommandAuthers_SelectedIndexChanged(object sender, EventArgs e)
        {
            CommandAuther = CB_CommandAuthers.Text;
            Searched = "";
            SearchCleared = false;
            LastSearch = "";
        }

        private void CB_SearchField_SelectedIndexChanged(object sender, EventArgs e)
        {
            SearchField = CB_SearchField.Text;
            Searched = "";
            SearchCleared = false;
            LastSearch = "";
        }
    }
}
