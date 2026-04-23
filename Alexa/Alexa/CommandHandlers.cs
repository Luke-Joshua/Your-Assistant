using System;
using System.Linq;
using System.Threading;
using System.IO;
using System.Windows.Forms;
using System.Speech.Recognition;
using System.Diagnostics;
using Your_AI.Properties;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Your_AI
{
    partial class Form1 : Form
    {
        const int VK_F5 = 0x74;
        const UInt32 WM_KeyDown = 0x01000;
        [DllImport("user32.dll", SetLastError = true)]
        static extern IntPtr FindWindowEx(IntPtr hwndParent, IntPtr hwndChildAfter, string lpszClass, string lpszWindow);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        static extern IntPtr SendMessage(IntPtr hWnd, UInt32 Msg, IntPtr wParam, IntPtr lParam);


        [DllImport("user32.dll")]
        static extern bool PostMessage(IntPtr hWnd, UInt32 Msg, int wParam, int lParam);

        [DllImport("user32.dll")]
        static extern bool SetForeGroundWindow(IntPtr hWnd);


        [DllImport("user32.dll")]
        static extern IntPtr GetActiveWindow();

        #region Variables
        public static bool CloseThreads;
        public static Cmd DoingCmd;
        public static List<CalledCommand> LastCommand; //Set in Form1.Start()
        public static int CurrentCommandIndexer;
        public static string DoingString;
        #endregion

        #region Support functions
        string RemoveFirstTwoChars(string inpu)
        {
            string ret = inpu;

            ret = ret.Remove(0, 2);

            return ret;
        }
        
        string PickOne(string ops)
        {
            if(ops.Contains("|"))
            {
                string[] cas = ops.Split("|".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
                return cas[rand.Next(0, cas.Count())];
            }
            else
            {
                return ops;
            }
        }

        string PickOne(string[] vars)
        {
            if(vars.Count() > 1)
            {
                return vars[rand.Next(0, vars.Count())];
            }
            else if(vars.Count() == 1)
            {
                return vars[0];
            }
            else
            {
                return "";
            }
        }

        public static string PickFirst(string ops)
        {
            if (ops.Contains("|"))
            {
                string[] cas = ops.Split("|".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
                return cas[0];
            }
            else
            {
                return ops;
            }
        }

        void DecreaseCommandMinConfidence(string ID)
        {
            if(ID == null || ID == "") { Cw("DecreaseCommandMinConfidence> Blank or null id"); return; }
            bool Found = true;

            for(int o = 0; o < OperationalCommands.Count; o++)
            {
                if(ID == OperationalCommands[o].ID)
                {
                    OperationalCommands[o].MinimumConfidence -= 0.1;
                    SaveOnShutDown = true;
                    Found = true;
                    Cw("Decreased minimum confidence for command " + OperationalCommands[o].ID + ": " + OperationalCommands[o].CommandPhrase);
                }
            }

            if(!Found)
            { new NB("Could not find the command " + ID + " to decrease its minimum confdence", "Voice Recogniser AI");
                Say("Could not find the command " + ID + " to decrease its minimum confdence"); }
        }

        public static void IncreaseCommandMinConfidence(string ID)
        {
            if (ID == null || ID == "") { Cw("IncreaseCommandMinConfidence> Blank or null ID"); return; }
            bool Found = true;

            for (int o = 0; o < OperationalCommands.Count; o++)
            {
                if (ID == OperationalCommands[o].ID)
                {
                    OperationalCommands[o].MinimumConfidence += 0.1;
                    SaveOnShutDown = true;
                    Found = true;
                    Cw("Increased minimum confidence for command " + OperationalCommands[o].ID + ": " + OperationalCommands[o].CommandPhrase);
                }
            }

            if (!Found)
            {
                new NB("Could not find the command " + ID + " to increase its minimum confdence", "Voice Recogniser AI");
                Say("Could not find the command " + ID + " to increase its minimum confdence");
            }
        }

        public static void VirtualKey(int VK)
        {
            PostMessage(GetActiveWindow(), WM_KeyDown, VK, 0);
        }

        #region Old confidence editors
        /*
        void DecreaseLastCommandOccuranceConfidence(int LastCommandindexer)
        {
            int wa = LastCommandindexer;
            bool Found = true;

            V1:
            if (LastCommand[wa].Post_Understood&& LastCommand[wa].Post_CommandID!= "")
            {
                int Pos = 0;
                foreach (Cmd Find in OperationalCommands)
                {
                    if (Find.ID == LastCommand[wa].Post_CommandID)
                    {
                        OperationalCommands[Pos].MinimumConfidence -= 0.1;
                        SaveOnShutDown = true;
                        Found = true;
                        Cw("Decreased minimum confidence for command " + Find.ID + ": " + Find.CommandPhrase);
                    }
                    Pos++;
                }
            }
            else if(wa-1 > 0)
            {
                wa -= 1;
                goto V1;
            }

            if (!Found)
            {
                Say("I could not find and increase the minimum confidence on the previous command");
            }
        }

        void IncreaseLastCommandConfidence(int LastCommandindexer)
        {
            int wa = 0;
            wa = LastCommandindexer - 1;
            if (LastCommandindexer == 0)
            {
                Cw("IncreaseLastCommandConfidence> This is the first command, Cannot adjust a command previous to the first one");
            }
            else if (LastCommand[wa].Post_Understood && LastCommand[wa].Post_CommandID == LastCommand[LastCommandindexer].Post_CommandID)
            {
                int Pos = 0;
                foreach (Cmd Find in OperationalCommands)
                {
                    if (Find.ID == LastCommand[wa].Post_CommandID)
                    {
                        OperationalCommands[wa].MinimumConfidence += 0.1;
                        SaveOnShutDown = true;
                        Cw("Increased minimum confidence for command " + OperationalCommands[wa].ID + ": " + OperationalCommands[wa].CommandPhrase);
                    }
                    Pos++;
                }
            }
            else
            {
                Cw("IncreaseLastCommandConfidence> The Last Command is not the same as the current one or was not understood");
            }
        }
        //*/
        #endregion
        public static void ShowOperationalCommands()
        {
            new CommandsListForm();
        }

        public static void ShowMusicLibrary()
        {
            new MusicLibrary();
        }

        public static void Test()
        {
            Say("The test function is blank");
        }
        #endregion

        #region Recognisers
        private void MainVc_SpeechRecognized(object sender, SpeechRecognizedEventArgs e)
        {
            Cw("MainVc> " + e.Result.Text + " [" + e.Result.Confidence + "]");

            int wait = 0;
            while (!LastCommand[CurrentCommandIndexer].Called)
            {
                if (wait == 30)
                {
                    Say("This Computer appears to be running slowly");
                    CommandDealer(e.Result.Text, e.Result.Confidence, 1, CurrentCommandIndexer);
                }
                Thread.Sleep(50);
                wait++;
            }

            LastCommand.Add(new CalledCommand(e.Result.Text, e.Result.Confidence));
            CurrentCommandIndexer++;

            //Thread CmdHandler = new Thread(CommandReciever);
            LastCommand[CurrentCommandIndexer].Thrd = new Thread(CommandReciever);
            LastCommand[CurrentCommandIndexer].Thrd.Start();
        }

        private void MainVc_SpeechRecognitionRejected(object sender, SpeechRecognitionRejectedEventArgs e)
        {
            Cw("Rejected recognition> " + e.Result.Text + " [" + e.Result.Confidence + "]");

            if (e.Result.Text == "" || e.Result.Confidence < 0.01 || !Settings.Default.UseRejectedWords)
            { FailedRecognition += 1; }
            else
            {
                while (!LastCommand[CurrentCommandIndexer].Called)
                { Thread.Sleep(50); }

                LastCommand.Add(new CalledCommand(e.Result.Text, e.Result.Confidence));
                CurrentCommandIndexer++;

                //Thread CmdHandler = new Thread(CommandReciever);
                LastCommand[CurrentCommandIndexer].Thrd = new Thread(CommandReciever);
                LastCommand[CurrentCommandIndexer].Thrd.Start();
            }
        }
        #endregion

        #region Command Reciever and Dealer
        public static void CommandReciever()
        {
            string Aud = LastCommand[CurrentCommandIndexer].AudioInput;
            double Conf = LastCommand[CurrentCommandIndexer].AudioConfidence;

            LastCommand[CurrentCommandIndexer].Called = true;

            CommandDealer(Aud, Conf, 1, CurrentCommandIndexer);
        }

        void RejectCommandReciever()
        {
            string Aud = LastCommand[CurrentCommandIndexer].AudioInput;
            double Conf = LastCommand[CurrentCommandIndexer].AudioConfidence;

            LastCommand[CurrentCommandIndexer].Called = true;

            CommandDealer(Aud, Conf, 10, CurrentCommandIndexer);
        }

        public static void CommandDealer(string AudioInput, double AudioConfidence, int MultiplyConfidence, int LastCommandindexer)
        {
            Threads += 1;
            bool CommandSuccessful = false;
            bool CommandFailed = false;
            bool CommandConfidenceLow = false;
            Cmd Now = null;

            SecondLastAudioInput = LastAudioInput;
            LastAudioInput = AudioInput;

            int CommandNo = 0;
            while (CommandNo < OperationalCommands.Count() && !CommandSuccessful && !CommandFailed)
            {
                Cmd CCmd = OperationalCommands[CommandNo];
                CCmd.RemoveVars();

                if (CCmd.CommandPhrase.Contains("|") && CCmd.CommandPhrase.Contains(AudioInput))
                {
                    string[] vars = CCmd.CommandPhrase.Split("|".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
                    foreach (string nvar in vars)
                    {
                        if (Cmd.RemoveVars(nvar) == AudioInput)
                        {
                            if (Settings.Default.UseConfidenceCheck)
                            {
                                if (CCmd.MinimumConfidence < AudioConfidence * MultiplyConfidence)
                                {
                                    if (CCmd.Tags.Contains(Cmd.Tag.PromptAutherisation))
                                    {
                                        SayAx("Are you sure you want to " + AudioInput);
                                        DoingCmd = CCmd;
                                        Now = CCmd;
                                        CommandSuccessful = true;
                                        break;
                                    }
                                    else
                                    {
                                        try
                                        {
                                            CommandSuccessful = CommandHandler(CCmd, AudioInput, AudioConfidence, LastCommandindexer);

                                            if (CommandSuccessful) { Say(CCmd.SuccessResponce); }
                                            else if (!CommandSuccessful) { CommandFailed = true; }
                                        }
                                        catch (Exception ex) { new ExHandle(ex, "Failure executing the command " + AudioInput + ", ID: " + CCmd.ID + ", ", true, false); }
                                        Now = CCmd; break;
                                    }
                                }
                                else { CommandConfidenceLow = true; Cw("!Confidence"); }
                                Now = CCmd;
                            }
                            else
                            {
                                if (CCmd.Tags.Contains(Cmd.Tag.PromptAutherisation))
                                {
                                    SayAx("Are you sure you want to " + AudioInput);
                                    DoingCmd = CCmd;
                                    Now = CCmd;
                                    CommandSuccessful = true;
                                    break;
                                }
                                else
                                {
                                    try
                                    {
                                        CommandSuccessful = CommandHandler(CCmd, AudioInput, AudioConfidence, LastCommandindexer);

                                        if (CommandSuccessful) { Say(CCmd.SuccessResponce); }
                                        else if (!CommandSuccessful) { CommandFailed = true; }
                                    }
                                    catch (Exception ex) { new ExHandle(ex); SayAx("Failure executing the command " + AudioInput + ", ID: " + CCmd.ID + ", " + ex.Message); }
                                    Now = CCmd; break;
                                }

                            }
                        }
                    }
                }
                else if (Cmd.RemoveVars(CCmd.CommandPhrase) == AudioInput)
                {
                    CommandSuccessful = CommandHandler(CCmd, AudioInput, AudioConfidence, LastCommandindexer); Now = CCmd;

                    if (CommandSuccessful) { Say(CCmd.SuccessResponce); }
                    else if (!CommandSuccessful) { CommandFailed = true; }
                    break;
                }
                CommandNo += 1;
            }

            if (CommandSuccessful)
            {
                SuccessfullRecognition += 1;
                LastCommand[LastCommandindexer].AudioInput = AudioInput;
                LastCommand[LastCommandindexer].AudioConfidence = AudioConfidence;
                LastCommand[LastCommandindexer].Post_CommandID = Now.ID;
                LastCommand[LastCommandindexer].Post_Successed = true;
                LastCommand[LastCommandindexer].Post_CommandCalled = true;
                LastCommand[LastCommandindexer].Post_Understood = true;

                if (LastCommand[LastCommandindexer].Post_CommandID == LastCommand[LastCommandindexer - 1].Post_CommandID && !LastCommand[LastCommandindexer - 1].Post_CommandCalled)
                {
                    IncreaseCommandMinConfidence(LastCommand[LastCommandindexer].Post_CommandID);
                }
            }
            else if (CommandConfidenceLow)
            {
                FailedRecognition += 1;
                LastCommand[LastCommandindexer].AudioInput = AudioInput;
                LastCommand[LastCommandindexer].AudioConfidence = AudioConfidence;
                LastCommand[LastCommandindexer].Post_CommandID = Now.ID;
                LastCommand[LastCommandindexer].Post_Successed = false;
                LastCommand[LastCommandindexer].Post_CommandCalled = false;
                LastCommand[LastCommandindexer].Post_Understood = true;
            }
            else if (CommandFailed)
            {
                FailedRecognition += 1;
                LastCommand[LastCommandindexer].AudioInput = AudioInput;
                LastCommand[LastCommandindexer].AudioConfidence = AudioConfidence;
                LastCommand[LastCommandindexer].Post_CommandID = Now.ID;
                LastCommand[LastCommandindexer].Post_Successed = false;
                LastCommand[LastCommandindexer].Post_CommandCalled = false;
                LastCommand[LastCommandindexer].Post_Understood = true;
            }
            else
            {
                FailedRecognition += 1;
                LastCommand[LastCommandindexer].AudioInput = AudioInput;
                LastCommand[LastCommandindexer].AudioConfidence = AudioConfidence;
                LastCommand[LastCommandindexer].Post_CommandID = "";
                LastCommand[LastCommandindexer].Post_Successed = false;
                LastCommand[LastCommandindexer].Post_CommandCalled = false;
                LastCommand[LastCommandindexer].Post_Understood = false;

                Say("I have an unrecognised recogniser input: " + AudioInput + ". May I update my commands?");
                DoingCmd = new Cmd("Doing-1", "Update Commands", Cmd.Actions.UpdateCommands, 0.5, "", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "Action after confirmation too update commands");
            }

            LastCommand[LastCommandindexer].Thrd = null;
            Threads -= 1;
        }
        #endregion

        #region Command Handler
        public static bool CommandHandler(Cmd CCmd, string AudioIn, double Confidence, int LatestCommandIndexer)
        {
            bool Ret = true;
            FolderBrowserDialog FDialog;
            SleepCountUp = 0;
            Cw("\n>CommandHandler>" + CCmd.ID + "> " + CCmd.Action + "\n>");
            try
            {
                switch (CCmd.Action)
                {
                    case Cmd.Actions.OpenFolder:
                        try
                        {
                            Process.Start(CCmd.URL);
                        }
                        catch (Exception ex)
                        {
                            Say("While attempting to execute the shell command " + PickFirst(CCmd.CommandPhrase) + ". I encountered a problem, " + ex.Message);
                            Ret = false;
                        }
                        break;;
                    case Cmd.Actions.ListAllSongs:
                        List<string[]> Items = new List<string[]>();
                        for (int f = 0; f < FileList.FilesList.Count; f++)
                        {
                            if (FileList.FilesList[f].Enabled && FileList.IsA(FileList.FilesList[f].Extension, Settings.Default.MusicExtensions))
                            {
                                Items.Add(new string[] { FileList.FilesList[f].Title, FileList.FilesList[f].GetParam(FileListItem.Param.Artist)});
                            }
                        }
                        new ListForm("Songs List", ShowMusicLibrary, new string[] { "Title", "Artist" }, Items);
                        break;
                    case Cmd.Actions.ListAllCommands:
                        List<string[]> Itmes = new List<string[]>();
                        for(int f = 0; f < OperationalCommands.Count; f++)
                        {
                            if (OperationalCommands[f].CommandEnabled)
                            {
                                foreach(string cmdp in OperationalCommands[f].CommandPhrase.Split(new string[] { "|" }, StringSplitOptions.RemoveEmptyEntries))
                                {
                                    Itmes.Add(new string[] { OperationalCommands[f].ID });
                                }                                
                            }
                        }
                        new ListForm("All Operational Commands", ShowOperationalCommands, new string[] { "Command ID", "Command Phrase" }, Itmes);
                        break;
                    case Cmd.Actions.VirtualKey:
                        VirtualKey(Convert.ToInt32(CCmd.Param1));
                        break;
                    case Cmd.Actions.DictateFromClipboard:
                        ReadFromClipBoard();
                        break;
                    case Cmd.Actions.StartWindowsCommandPrompt:
                        ProcessStartInfo psi = new ProcessStartInfo();
                        psi.WorkingDirectory = "C:\\";
                        if(CCmd.URL != "") { psi.WorkingDirectory = CCmd.URL; }
                        psi.FileName = "cmd.exe";
                        psi.UseShellExecute = true;
                        psi.CreateNoWindow = false;

                        Process.Start(psi);
                        break;
                    case Cmd.Actions.FullAudioInputDisable:
                        Form1.StopAllAudioInput();
                        break;
                    case Cmd.Actions.AddVideoDirectory:
                        FDialog = new FolderBrowserDialog();
                        FDialog.RootFolder = System.Environment.SpecialFolder.MyComputer;
                        if (FDialog.ShowDialog() == DialogResult.OK)
                        {
                            Settings.Default.VideoLibrary.Add(FDialog.SelectedPath);
                        }
                        FDialog.SelectedPath = "";
                        break;
                    case Cmd.Actions.AddMusicDirectory:
                        FDialog = new FolderBrowserDialog();
                        FDialog.RootFolder = System.Environment.SpecialFolder.MyComputer;
                        if (FDialog.ShowDialog() == DialogResult.OK)
                        {
                            Settings.Default.MusicLibrary.Add(FDialog.SelectedPath);
                        }
                        FDialog.SelectedPath = "";
                        break;
                    case Cmd.Actions.DeleteDirectory:
                        string[] files = Directory.GetFiles(CCmd.URL, "*");
                        string[] dirs = Directory.GetDirectories(CCmd.URL);

                        foreach (string file in files)
                        {
                            File.Delete(file);
                        }
                        foreach(string dir in dirs)
                        {
                            Directory.Delete(dir);
                        }
                        Directory.Delete(CCmd.URL, true);
                        break;
                    case Cmd.Actions.CreateDirectory:
                        Directory.CreateDirectory(CCmd.URL);
                        break;
                    case Cmd.Actions.CopyFile:
                        File.Copy(CCmd.URL, CCmd.Param1);
                        break;
                    case Cmd.Actions.DeleteFile:
                        File.Delete(CCmd.URL);
                        break;
                    case Cmd.Actions.MoveFile:
                        File.Move(CCmd.URL, CCmd.Param1);
                        break;
                    case Cmd.Actions.CreateFile:
                        StreamWriter fl = File.CreateText(CCmd.URL);
                        if(CCmd.Param1 != "")
                        {
                            fl.Write(CCmd.Param1);
                        }
                        fl.Close();
                        fl.Dispose();
                        break;
                    case Cmd.Actions.MinimizeMe:
                        FX_Minimize = true;
                        break;
                    case Cmd.Actions.Wait:
                        Thread.Sleep(Convert.ToInt32(CCmd.Param1));
                        break;
                    case Cmd.Actions.UpdateCommands:
                        FileList.UpdateAll();
                        Form1.UpdateVoiceCommands(false);
                        break;
                    case Cmd.Actions.AddCustomCommand:
                        FX_ShowAddCommand = true;
                        break;
                    case Cmd.Actions.ShowAllCommands:
                        FX_ShowAllCommands = true;
                        break;
                    case Cmd.Actions.ShowEventViewer:
                        FX_ShowEventViewer = true;
                        break;
                    case Cmd.Actions.WhatDidYouHear:
                        Say(SecondLastAudioInput);
                        break;
                    case Cmd.Actions.INeverSaidThat:
                        IncreaseCommandMinConfidence(LastCommand[LatestCommandIndexer-1].Post_CommandID);
                        break;
                    case Cmd.Actions.Stop:
                        //CloseThreads = true;
                        DoingCmd = null;
                        DoingString = "";

                        for (int t = 0; t < LastCommand.Count-1; t++)
                        {
                            if (LastCommand[t].Thrd != null)
                            {
                                LastCommand[t].Thrd.Abort();
                                Thread.Sleep(50);
                                if (LastCommand[t].Thrd.IsAlive)
                                {
                                    LastCommand[t].Thrd.Abort();
                                    if (!LastCommand[t].Thrd.IsAlive) { Threads--; }
                                }
                            }
                        }
                        break;
                    case Cmd.Actions.No:
                        DoingCmd = null;
                        DoingString = "";
                        break;
                    case Cmd.Actions.Yes:
                        Cmd x = DoingCmd;
                        DoingCmd = null;
                        if (x != null)
                        {
                            Ret = CommandHandler(DoingCmd, DoingCmd.CommandPhrase, 0.5, LatestCommandIndexer - 1);
                        }
                        else if (DoingString != "")
                        {
                            Ret = false;
                        }
                        else { Ret = false; }

                        DoingCmd = null;
                        DoingString = "";
                        break;
                    case Cmd.Actions.ResetAllLibraries:
                        Settings.Default.DocumentsLibrary = new System.Collections.Specialized.StringCollection
                        {
                            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                            Environment.GetFolderPath(Environment.SpecialFolder.CommonDocuments),
                            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + "\\OneDrive",
                            Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory)
                        };
                        Settings.Default.MusicLibrary = new System.Collections.Specialized.StringCollection
                        {
                            Environment.GetFolderPath(Environment.SpecialFolder.MyMusic),
                            Environment.GetFolderPath(Environment.SpecialFolder.CommonMusic)
                        };
                        Settings.Default.VideoLibrary = new System.Collections.Specialized.StringCollection
                        {
                            Environment.GetFolderPath(Environment.SpecialFolder.MyVideos),
                            Environment.GetFolderPath(Environment.SpecialFolder.CommonVideos)
                        };
                        FileList.UpdateAll();
                        Settings.Default.Save();
                        FileList.Save();
                        break;
                    case Cmd.Actions.UpdateLibaries:
                        FileList.UpdateAll();
                        break;
                    case Cmd.Actions.ResetDocumentsLibrary:
                        Settings.Default.DocumentsLibrary = new System.Collections.Specialized.StringCollection
                        {
                            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                            Environment.GetFolderPath(Environment.SpecialFolder.CommonDocuments),
                            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + "\\OneDrive",
                            Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory)
                        };
                        FileList.UpdateAll();
                        break;
                    case Cmd.Actions.ResetMusicLibrary:
                        Settings.Default.MusicLibrary = new System.Collections.Specialized.StringCollection
                        {
                            Environment.GetFolderPath(Environment.SpecialFolder.MyMusic),
                            Environment.GetFolderPath(Environment.SpecialFolder.CommonMusic)
                        };
                        FileList.UpdateAll();
                        break;
                    case Cmd.Actions.ResetVideosLibrary:
                        Settings.Default.VideoLibrary = new System.Collections.Specialized.StringCollection
                        {
                            Environment.GetFolderPath(Environment.SpecialFolder.MyVideos),
                            Environment.GetFolderPath(Environment.SpecialFolder.CommonVideos)
                        };
                        FileList.UpdateAll();
                        break;
                    case Cmd.Actions.ShowMusicLibrary:
                        FX_ShowMusicLibrary = true;
                        break;
                    case Cmd.Actions.WhatsPlaying:
                        if (MediaControl.CurrentSongTitle == "")
                        {
                            if (Path.GetFileNameWithoutExtension(MediaControl.Player.URL) != "")
                            { Say(Path.GetFileNameWithoutExtension(MediaControl.Player.URL) + " however the song title is blank because of the library preferences"); }
                            else
                            {
                                Say("This song has no title, would you like me to tell you the songs file location");
                                DoingCmd = new Cmd("yesNo-Whats the current song file location", "", Cmd.Actions.JustTalk, 0.7, MediaControl.Player.URL, "", Cmd.CommandAuthers.Default, "", "", "", "", true, "");
                            }
                        }
                        else
                        {
                            if (MediaControl.CurrentSongArtist != "")
                            {
                                Say(MediaControl.CurrentSongTitle + " by " + MediaControl.CurrentSongArtist);
                            }
                            else
                            {
                                Say(MediaControl.CurrentSongTitle);
                            }                            
                        }
                        
                        break;
                    case Cmd.Actions.Play:
                        if (CCmd.Param1 != "")
                        {
                            MediaControl.Play(CCmd.Param1);
                        }
                        else if (CCmd.URL != "")
                        {
                            MediaControl.Play(CCmd.URL);
                        }
                        else
                        {
                            MediaControl.Play();
                        }
                        break;
                    case Cmd.Actions.PlayMusic:
                        if (CCmd.Param1 != "")
                        {
                            MediaControl.Play(CCmd.Param1);
                        }
                        else
                        {
                            MediaControl.PlayMusic();
                        }
                        break;
                    case Cmd.Actions.PlayMusicSuggestion:
                        MediaControl.PlaySuggestedMusic();
                        break;
                    case Cmd.Actions.ShowSettings:
                        FX_ShowSettings = true;
                        break;
                    case Cmd.Actions.ComeBack:
                        FX_ComeForward = true;
                        break;
                    case Cmd.Actions.SendToBack:
                        FX_SendToBack = true;
                        break;
                    case Cmd.Actions.HideMe:
                        FX_Hide = true;
                        break;
                    case Cmd.Actions.SendKey:
                        if(CCmd.Param1 != "")
                        {
                            SendKeys.SendWait(CCmd.Param1);
                        }
                        else
                        { Say("Please fill in the parameters as for which keys to press in command " + CCmd.ID); }
                        
                        break;
                    case Cmd.Actions.SayTemperature:
                        Weather.SayTemperature();
                        break;
                    case Cmd.Actions.CheckTomorrowsWeather:
                        Weather.UpdateWeather(false);
                        Weather.SayTomorrowsWeather();
                        break;
                    case Cmd.Actions.CheckWeather:
                        Weather.UpdateWeather(false);
                        Weather.SayWeather();
                        break;
                    case Cmd.Actions.TellDate:
                        if (CCmd.Param1!= "")
                        {
                            Say(DateTime.Today.ToString(CCmd.Param1));
                        }
                        else
                        {
                            Say(DateTime.Today.ToString("dddd-dd-MMMM-yyyy"));
                        }
                        break;
                    case Cmd.Actions.TellTime:
                        Say(DateTime.Now.GetDateTimeFormats('t')[0]);
                        break;
                    case Cmd.Actions.Shell:
                        try
                        {                            
                            if(CCmd.Param1 != "")
                            {
                                Process.Start(CCmd.URL, CCmd.Param1);
                            }
                            else
                            {
                                Process.Start(CCmd.URL);
                            }
                        }
                        catch(Exception ex)
                        {
                            Say("While attempting to execute the shell command "+PickFirst(CCmd.CommandPhrase)+". I encountered a problem, " + ex.Message);
                            Ret = false;
                        }
                        break;
                    case Cmd.Actions.Pause:
                        MediaControl.Pause();
                        break;
                    case Cmd.Actions.NextTrack:
                        MediaControl.NextTrack();
                        break;
                    case Cmd.Actions.PreviousTrack:
                        MediaControl.PreviousTrack();
                        break;
                    case Cmd.Actions.JustTalk:
                    case "":
                        break;
                    case Cmd.Actions.KillApp:
                        Killapp();
                        break;
                    case Cmd.Actions.StopListening:
                        StopListening();
                        Say("||Just say my name and i will come back|Call me if you need me");
                        break;
                    case Cmd.Actions.StopTalking:
                        Voice.SpeakAsyncCancelAll();
                        break;
                    case Cmd.Actions.Mute:
                        MediaControl.Mute();
                        break;
                    case Cmd.Actions.RepeatLast:
                        Say(LastSaid);
                        break;
                    case Cmd.Actions.NewThread:
                        CloseThreads = false;
                        Thread.Sleep(100);
                        int y = 0;
                        MusicLibrary.MediaUpdating = true;
                        LastCommand[LatestCommandIndexer].Thrd.SetApartmentState(ApartmentState.STA);
                        while (!CloseThreads&& y < FileList.FilesList.Count)
                        {
                            if (FileList.FilesList[y].Params == "")
                            {
                                FileList.FilesList[y].Params = FileList.MusicParams(FileList.FilesList[y].URL, FileList.FilesList[y].Title, FileList.FilesList[y].Params);
                            }

                            Thread.Sleep(100);
                            y++;
                        }
                        MusicLibrary.MediaUpdating = false;
                        MusicLibrary.MediaUpdated = true;
                        break;
                    case Cmd.Actions.CloseThreads:
                        CloseThreads = true;
                        break;
                    case Cmd.Actions.Test:
                        Test();
                        break;
                    default:
                        Say("Unrecognised command action " + CCmd.Action);
                        break;
                }
            }
            catch (Exception ex) 
            {
                Ret = false;
                new ExHandle(ex, "There was a failure exeucuting the command, " +AudioIn+". " + ex.Message + ", the Command ID is " + CCmd.ID);
            }


            return Ret;
        }
        #endregion
    }
}
