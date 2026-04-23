using System;
using System.Collections.Generic;
using System.ComponentModel;
using Your_AI.Properties;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using System.Data;

namespace Your_AI
{
    public partial class DictationPadForm : Form
    {
        string SetTextTo = "";
        bool SetTB__Text = false;
        string OpenFilePath; 
        bool Loading = false;
        bool WasLoading = false;
        public static string FileName = "Replace words.txt";
        public static List<string[]> ReplaceStrings;
        public static bool IsLoadingStrings = false;
        public static bool ReplaceNewLines = false;
        static string wastext = "";
        public DictationPadForm()
        {
            InitializeComponent();
            BTN_Dictate.BackgroundImage = Form2.RenderAnySize(Resources.DictationPNG);
            timer1.Start();
            this.Show();

            new Thread(GetReplaceNames).Start();
        }

        private void BTN_Dictate_Click(object sender, EventArgs e)
        {
            string say = RTB_Dictate.Text.Replace("\r\n", " ").Replace(Convert.ToChar(10).ToString(), " ");
            var pars = say.ToCharArray();
            foreach(char c in pars)
            {
                Console.WriteLine($"Saying letter [{c}:{Convert.ToInt32(c)}");
            }

            Form2.Say(say);
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            Form2.Voice.SpeakAsyncCancelAll();
        }

        private void CB_FastReading_CheckedChanged(object sender, EventArgs e)
        {
            if (CB_FastReading.Checked==true)
            {
                Form2.Voice.Rate = 1;
            }
            else
            {
                Form2.Voice.Rate = 0;
            }
        }

        private void DictationPadForm_ResizeEnd(object sender, EventArgs e)
        {
            RTB_Dictate.Location = new Point(12, 70);
            RTB_Dictate.Size = new Size(this.Width - 47, this.Height - 120);

            button1.Location = new Point(this.Width - (button1.Width + 29), 27);
            BTN_Dictate.Location = new Point(this.Width - (button1.Width + 34 + BTN_Dictate.Width), 27);
        }

        public static string AutoCorrect(string Intext)
        {

            Form2.Cw("Auto correct starting");

            if (Intext.Length < 3)
            {
                return Intext;
            }
            string ret = Intext;

            ret = ret.Replace("•", "\r\n•");
            ret = ret.Replace("h is ", "his ");
            ret = ret.Replace("h e ", "he ");
            ret = ret.Replace("h as ", "has ");
            ret = ret.Replace("he re ", "here ");
            ret = ret.Replace("Th ere ", "There ");

            ret = ret.Replace("iff erences ", "ifferences ");
            ret = ret.Replace("diff erences ", "differences");
            ret = ret.Replace("a tisfaction ", "atisfaction ");
            ret = ret.Replace("sa tisfaction", "satisfaction");
            ret = ret.Replace("ff iciently ", "fficiently ");
            ret = ret.Replace("eff iciently", "efficiently");
            ret = ret.Replace("ppr oach ", "pproach ");
            ret = ret.Replace("appr oach", "approach");
            ret = ret.Replace("aul ts ", "aults ");
            ret = ret.Replace("i nished ", "inished ");
            ret = ret.Replace("fi nished ", "finished");
            ret = ret.Replace("i nish ", "inish ");
            ret = ret.Replace("fi nish", "finish");

            ret = ret.Replace("he se ", "hese ");
            ret = ret.Replace("he n ", "hen ");
            ret = ret.Replace("he ir ", "heir ");
            ret = ret.Replace("■", "\r\n■");
            ret = ret.Replace(":", ":\t");

            ret = ret.Replace("i rm ", "irm ");
            ret = ret.Replace("ff icent ", "fficient ");

            if (ReplaceNewLines)
                ret = ret.Replace("", "");

            if (ReplaceStrings == null)
            {
                if (!IsLoadingStrings)
                {
                    GetReplaceNames();
                }
                else
                {
                CheckPoint:
                    Thread.Sleep(100);
                    if (ReplaceStrings == null) { goto CheckPoint; }
                }
                
            }

            foreach (string[] str in ReplaceStrings)
            {
                if(str.Length == 2)
                {
                    ret = ret.Replace(str[0],str[1]);
                }
                else
                {
                    for(int g = 0; g < str.Length-1; g++)
                    {
                        ret = ret.Replace(str[g], str[str.Length-1]);
                    }
                }
            }
            
            char[] Capitols = {'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S', 'T', 'U', 'V', 'W', 'X', 'Y', 'Z'};
            char[] LettersSymbolsNumbers = { '1', '2', '3', '4', '5', '6', '7', '8', '9', '0', 'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n', 'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z', '.', ',', '!', '?', '\'', '@', '#', '$', '%', '*', '(', ')', '-', '_', '+', '=', '/', '<', '>', 'ç', ';', ':', '"', '~', '/' };
            char[] Numbers = { '1', '2', '3', '4', '5', '6', '7', '8', '9', '0' };

            char[] bytes = ret.ToArray();
            
            /*int addedweight = 0;
            for (int r = 2; r<bytes.Length; r++)
            {
                if(Capitols.Contains(bytes[r]) && bytes[r-1] != '■' && bytes[r-2] != '■')
                {
                    if(bytes[r-1] == ' ' && LettersSymbolsNumbers.Contains(bytes[r - 2]) == true)//Flawed check, cannot identify nouns
                    {
                        ret = ret.Insert(addedweight + (r-2), "\r\n");
                        addedweight = 2;
                    }
                }
            }*/
            return ret;
        }

        private void RTB_Dictate_TextChanged(object sender, EventArgs e)
        {
            if (RTB_Dictate.Text.Length - wastext.Length > 5 && automaticallyAsTextIsPastedToolStripMenuItem.Checked)
            {
                string novic = RTB_Dictate.Text;
                if (CB_Delayer.Checked)
                {
                    novic = novic.Replace("\r\n", " ").Replace(Convert.ToChar(10).ToString(), " ");
                    if (novic.Contains("\r\n"))
                        Console.WriteLine("Failed to replace new lines");
                }
                novic = AutoCorrect(novic);
                if (novic.Contains("\r\n"))
                    Console.WriteLine("Post check indicates New lines are in the string");

                wastext = novic;
                RTB_Dictate.Text = novic;
            }
            else
            {
                wastext = RTB_Dictate.Text;
            }


            if (RTB_Dictate.Text.Contains("\r\n"))
                Console.WriteLine("RTB_Dictate.Text still has new lines");

            /*
            if (!SetTB__Text && !Loading)
            {
                if (RTB_Dictate.Text.Length - SetTextTo.Length > 5 && automaticallyAsTextIsPastedToolStripMenuItem.Checked)
                {
                    if (!this.Text.EndsWith(" - Auto Correcting"))
                    { this.Text = this.Text + " - Auto Correcting"; }

                    Loading = true;

                    string novic = RTB_Dictate.Text;
                    if (CB_Delayer.Checked)
                    {
                        novic = novic.Replace("\r\n", " ");
                        CB_Delayer.ForeColor = Color.Green;
                        if(novic.Contains("\r\n"))
                            Console.WriteLine("Failed to replace new lines");
                    }
                    else
                    {
                        CB_Delayer.ForeColor = Color.Red;
                    }
                    SetTextTo = AutoCorrect(novic);
                    if (SetTextTo.Contains("\r\n"))
                        Console.WriteLine("Post check indicates New lines are in the string");

                    //RTB_Dictate.Text = SetTextTo;
                    SetTB__Text = true;
                    Loading = false;

                    if (!this.Text.EndsWith(" - Auto Correcting"))
                    { this.Text = this.Text.Remove(" - Auto Correcting".Length, " - Auto Correcting".Length); }
                }
                SetTextTo = RTB_Dictate.Text;
            }*/
        }
        
        public static void GetReplaceNames()
        {
            try
            {
                string[] Lines = File.ReadAllLines(Settings.Default.SettingsFolder + FileName);

                List<string[]> ret = new List<string[]>();
                foreach(string line in Lines)
                {
                    string[] parts = line.Split(new string[] { Settings.Default.CommandNodeSeperator }, StringSplitOptions.RemoveEmptyEntries);

                    if(parts.Length > 1)
                    {
                        ret.Add(parts);
                    }
                    else
                    {
                        new LogEvent(LogEventTypes.DatabaseConvertionFailure, "DictationPad>GetReplaceNames()> parts[] contained only " + parts.Length);
                    }
                }

                if(Lines.Length == 0)
                {
                    new LogEvent(LogEventTypes.DatabaseConvertionFailure, "DictationPad>GetReplaceNames()> " + FileName + " does not contain any lines");
                }
                ReplaceStrings = ret;
            }
            catch(Exception ex)
            {
                new ExHandle(ex, "Failure loading auto correct's Replace words text file, ", false, true);
                ReplaceStrings = new List<string[]>();
            }
        }

        public static void SaveReplaceNames()
        {
            try
            {
                string save = "";
                bool firstrecord = true;
                foreach (string[] line in ReplaceStrings)
                {
                    if (!firstrecord)
                    { save += "\n"; }
                    firstrecord = false;

                    bool fe = true;
                    foreach (string field in line)
                    {
                        string f = field.Replace("\n", " ");
                        f = f.Replace(Settings.Default.CommandNodeSeperator, Settings.Default.CommandNodeSeperator.ToLower());

                        if (fe)
                        {
                            save += f;
                            fe = false;
                        }
                        else
                        {
                            save += Settings.Default.CommandNodeSeperator + f;
                        }
                    }

                }
                Form2.Cw("Saving correction strings:\n" + save);
                File.WriteAllText(Settings.Default.SettingsFolder + FileName, save);
            }
            catch(Exception ex)
            {
                new ExHandle(ex, "Exception while saving replace words file, ",  false, true);
            }            
        }

        void OpenDocument()
        {
            try
            {
                if (OpenFilePath != null && OpenFilePath != "")
                {
                    if (Path.GetExtension(OpenFilePath).ToLower() == ".pdf")
                    {
                        new NB("PDF document support is still under development");
                    }
                    else
                    {
                        Loading = true;
                        SetTextTo = File.ReadAllText(OpenFilePath);
                        SetTB__Text = true;
                        
                    }
                }
            }
            catch(Exception ex)
            {
                new ExHandle(ex, "Failure opening file, , ", true, true);
            }
            Loading = false;
        }

        private void OpenFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            if(openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                if (File.Exists(openFileDialog1.FileName))
                {
                    OpenFilePath = openFileDialog1.FileName;
                    Thread loader = new Thread(OpenDocument);
                    loader.SetApartmentState(ApartmentState.STA);
                    CheckForIllegalCrossThreadCalls = false;
                    loader.Start();
                }
            }
        }

        private void Timer1_Tick(object sender, EventArgs e)
        {
            if(OpenFilePath != "")
            {
                this.Text = Path.GetFileNameWithoutExtension(OpenFilePath);
            }
            else
            {
                this.Text = "Dictation Pad";
            }

            if (SetTB__Text)
            {
                RTB_Dictate.Text = SetTextTo;
                Console.WriteLine("test changed");
                SetTB__Text = false;
            }

            if (CB_Page.Items.Count == 0)
            {
                CB_Page.Enabled = false;
            }
            else
            {
                CB_Page.Enabled = true;
            }

            if (Loading != WasLoading)
            {
                if (Loading)
                {
                    RTB_Dictate.Enabled = false;
                    menuStrip1.Enabled = false;
                    BTN_Dictate.Enabled = false;
                    button1.Enabled = false;
                    CB_Page.Enabled = false;
                }
                else
                {
                    RTB_Dictate.Enabled = true;
                    menuStrip1.Enabled = true;
                    BTN_Dictate.Enabled = true;
                    button1.Enabled = true;
                }
                WasLoading = Loading;
            }
            if (SetTB__Text)
            {
                Console.WriteLine("Text changed with looper");
                RTB_Dictate.Text = SetTextTo;
            }

        }

        private void RunToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SetTextTo = AutoCorrect(RTB_Dictate.Text);
            RTB_Dictate.Text = SetTextTo;
        }

        private void CB_Page_TextChanged(object sender, EventArgs e)
        {
            if (!Loading &&  CB_Page.Text.Length > 6 && CB_Page.Text.StartsWith("Page"))
            {
                int PageNum = Convert.ToInt32(CB_Page.Text.Remove(0, 5));

                if (PageNum > 0 && PageNum < 1)
                {
                    //Needs coding


                    //Dont forget to code the else
                }
                else
                {
                    new NB("Please select a page number between 1 and ", "Page does not exist");
                }
            }
        }

        private void DictationPadForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            timer1.Stop();
        }

        private void FindToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GetTextForm TexTGet = new GetTextForm(this);

            if (TexTGet.ShowDialog() == DialogResult.OK)
            {
                RTB_Dictate.SelectedText = TexTGet.Result;

                if (RTB_Dictate.Text.ToLower().Contains(TexTGet.Result.ToLower()))
                {
                    List<int> Indexes = new List<int>();
                    string subset = RTB_Dictate.Text;
                    int accountfor = 0;

                    bool Try = true;
                    while (Try)
                    {
                        int ind = subset.ToLower().IndexOf(TexTGet.Result.ToLower());
                        Indexes.Add(accountfor + ind);

                        subset = subset.Remove(0, ind + TexTGet.Result.Length);
                        if (subset.ToLower().Contains(TexTGet.Result.ToLower()))
                        {
                            accountfor = accountfor + ind + TexTGet.Result.Length;
                            Try = true;
                        }
                        else
                        {
                            Try = false;
                        }
                    }

                    foreach(int inx in Indexes)
                    {
                        RTB_Dictate.Select(inx, TexTGet.Result.Length);
                        RTB_Dictate.SelectionBackColor = Color.Aqua;
                    }
                }
            }
        }

        private void ReplaceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GetTextForm SerF = new GetTextForm(this);

            if (SerF.ShowDialog() == DialogResult.OK)
            {
                GetTextForm RepF = new GetTextForm(this);

                if (RepF.ShowDialog() == DialogResult.OK)
                {
                    if (SerF.Result != "" && RTB_Dictate.Text.Contains(SerF.Result))
                    {
                        RTB_Dictate.Text = RTB_Dictate.Text.Replace(SerF.Result, RepF.Result);
                        SetTextTo = RTB_Dictate.Text;
                    }
                }
            }
        }

        private void ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if(ReplaceStrings == null) { GetReplaceNames(); }

            ListForm settings = new ListForm(false, "Auto Replace Strings", null, new string[] { "Typo", "Replace With" }, ReplaceStrings);
            settings.L_Caption.Text = "Blank typo entries will not be saved";

            if (settings.ShowDialog() == DialogResult.OK)
            {
                ReplaceStrings = settings.Result;
                int itemscount = 0, remed = 0;

                for(int m = 0; m < ReplaceStrings.Count; m++)
                {
                    if (ReplaceStrings[m][0] == "")
                    {
                        remed++;
                        ReplaceStrings.Remove(ReplaceStrings[m]);
                    }
                    itemscount++;
                }
                new Thread(SaveReplaceNames).Start();
                new NB("Auto correct words saved", "Dictation Pad settings");
            }
        }
    }
}
