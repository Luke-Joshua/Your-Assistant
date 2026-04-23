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
                try
                {
                    if (TB_Search.Text != "" && LastSearch != TB_Search.Text)
                    {
                        string MySearch = TB_Search.Text;
                        Searching = true;

                        SearchResults = new List<FileListItem>();

                        int c = 0;

                        while (c < FileList.FilesList.Count && live)
                        {
                            if (TB_Search.Text != MySearch)
                            {
                                if (TB_Search.Text == "")
                                {
                                    c = FileList.FilesList.Count + 5;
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
                                FileListItem fli = FileList.FilesList[c];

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

        private void ToolStripTextBox1_Click(object sender, EventArgs e)
        {

        }
        
        private void FileListForm_SizeChanged(object sender, EventArgs e)
        {
            if (Size.Width < 400)
            {
                this.Width = 400;
            }
            if (Size.Height < 300)
            {
                this.Width = 300;
            }

            DGV_FilesList.Width = this.ClientSize.Width-17;
            DGV_FilesList.Height = this.Height-39;
        }

        private void ToolStripMenuItem3_TextChanged(object sender, EventArgs e)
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
            }
            else if (TB_Search.Text != "" && TB_Search.Text == Searched)
            { SearchCleared = false; }
            else
            {
                if (!SearchCleared)
                {
                    if (DGV_FilesList.Rows.Count != 0) { DGV_FilesList.Rows.Clear(); }

                    Wait:
                    if (FileList.Loaded)
                    {
                        foreach (FileListItem fli in FileList.FilesList)
                        {
                            DGV_FilesList.Rows.Add(new string[] { fli.Title, fli.URL, fli.Extension, fli.Enabled.ToString(), fli.Calls.ToString(), fli.Params });
                        }
                    }
                    else { Thread.Sleep(600); goto Wait; }
                    SearchCleared = true;
                }

            }
            #endregion
        }
    }
}
