using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Your_AI
{
    public partial class FileListForm : Form
    {
        public static string Searched = "";
        public static string LastSearch = "";
        List<FileListItem> SearchResults = new List<FileListItem>();
        public static bool SearchCleared = false;
        bool Searching = false;
        public static string[] WordSeperators = new string[] { " ", "-", ".", "_", "|", "/", "\\" };
        bool live = true;

        public FileListForm()
        {
            InitializeComponent();

            this.Show();
            timer1.Start();
            new Thread(CreateSearchResults).Start();
        }

        public static string MakeLowerCase(string source)
        {
            string Ret = source.ToLower();
            return Ret;
        }

        public void CreateSearchResults()
        {
            while (!Form2.KillCalled && live)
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

                                string haystack = MakeLowerCase(fli.Title);
                                string needle = MakeLowerCase(MySearch);

                                if (haystack.Contains(needle))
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
                }
                catch(Exception ex)
                {
                    new ExHandle(ex, false, true);
                }

                Thread.Sleep(300);
            }
        }

        private void FileListForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            live = false;
        }

        private void FileListForm_Load(object sender, EventArgs e)
        {
            
        }

        private void Timer1_Tick(object sender, EventArgs e)
        {
            #region Search Results
            if ((TB_Search.Text != "" && LastSearch != Searched) || Searching || (TB_Search.Text != "" && SearchResults.Count() != DGV_FilesList.Rows.Count))
            {
                if (DGV_FilesList.Rows.Count != 0)
                { DGV_FilesList.Rows.Clear(); }
                int nu = 0;

                List<FileListItem> SNow = SearchResults;

                Searched = TB_Search.Text;

                foreach (FileListItem fli in SNow)
                {
                    DGV_FilesList.Rows.Add(new string[] { fli.Title, fli.URL, fli.Extension, fli.Enabled.ToString(), fli.Calls.ToString(), fli.Params }); nu++;
                }

                SearchCleared = false;
                this.Text = "File List Database (Searching...)";
            }
            else if (TB_Search.Text != "" && TB_Search.Text == Searched)
            { SearchCleared = false; this.Text = "File List Database (" + DGV_FilesList.Rows.Count + " result(s))"; }
            else
            {
                if (!SearchCleared)
                {
                    if (DGV_FilesList.Rows.Count != 0) { DGV_FilesList.Rows.Clear(); }

                    Wait:
                    if (FL.Loaded)
                    {
                        for (int f = 0; f < FL.FilesList.Count; f++)
                        {
                            FileListItem fli = FL.FilesList[f];
                            DGV_FilesList.Rows.Add(new string[] { fli.Title, fli.URL, fli.Extension, fli.Enabled.ToString(), fli.Calls.ToString(), fli.Params });
                        }
                    }
                    else { this.Text = "Waiting for files list to load..."; Thread.Sleep(600); goto Wait; }
                    SearchCleared = true;

                }

            }
            #endregion
        }
    }
}
