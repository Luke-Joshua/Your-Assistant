using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Threading;
using System.Speech.Recognition;
using System.Speech.Synthesis;
using Your_AI.Properties;
using System.Windows.Input;
using System.Runtime.InteropServices;

namespace Your_AI
{
    public partial class Form2 : Form
    {
        #region Speech + Input
        public static SpeechSynthesizer Voice;

        private static SpeechRecognitionEngine MainVc;
        private static SpeechRecognitionEngine BackGroundVc;

        public static List<Cmd> OperationalCommands;
        static Choices MainChoices;

        public static bool Listening;
        public static bool GramarLoaded;
        public static bool AudioInDisabled;
        public static int VoiceVolume
        {
            get { return Settings.Default.VoiceVolume; }
            set { Voice.Volume = value; Settings.Default.Volume = value; Settings.Default.Save(); }
        }

        public static double UpdatePercentage;
        public static int UpdateRate;
        #endregion

        #region timer1 vars
        public static int Threads;
        public static int SuccessfullRecognition;
        public static int FailedRecognition;
        public static int AudioLevel;
        public static int FadeOut;
        public static int Title_pos;
        public static int SleepCountUp;
        public static bool CurrentlyTalking;
        public static bool UpdatingCommands;
        public static bool PromptUpdateCommands;
        public static bool KillCalled;
        public static bool ImLoaded;
        static bool MouseHoveringOverToggle;
        public static string LastAudioInput;
        string SetLastAudioInput;
        string SetCurrentSongTitleURL;
        static int LastHeu;

        public static bool GiveTimeToProcess;
        public static bool FX_Hide;
        public static bool FX_ComeForward;
        public static bool FX_Minimize;
        public static bool FX_SendToBack;
        public static bool FX_ShowSettings;
        public static bool FX_ShowMusicLibrary;
        public static bool FX_NextTrack;
        public static bool FX_ShowEventViewer;
        public static bool FX_ShowAddCommand;
        public static bool FX_ShowTypeInCommands;
        public static bool FX_ShowAllCommands;
        public static string FX_PlayVideo;
        /*public static bool FX_Hide;
        public static bool FX_Hide;
        public static bool FX_Hide;*/

        public static List<Form> ShowForms;
        #endregion

        AudioSignalProblem LastAudioSignalProblem;
        int ASPCount;
        public static bool SaveOnShutDown;
        public static bool SaveFileListOnShutDown;
        public static string LastSaid;
        public static string SecondLastAudioInput;
        public static bool TooQuietAsked;
        static int WasVolume;

        static MediaControl Media;
        public static FL FL;
        public static Random rand;
        public static List<NBI> Notifications = new List<NBI>();
        public static string ToD { get { if (DateTime.Now.Hour < 12) { return "morning"; } else if (DateTime.Now.Hour < 18) { return "afternoon"; } else if (DateTime.Now.Hour > 18) { return "evening"; } else { return "hello"; } } }
        public static string UsersGender { get { if (Settings.Default.UserIsMale) { return "Male"; } else { return "Female"; } } }
        public static string SoM { get { if (Settings.Default.UserIsMale) { return "Sir"; } else { return "Ma'am"; } } }
        public static Color ToggleBackColor { get { if (MouseHoveringOverToggle) { return Color.FromArgb(80, 80, 80); } else { return Color.FromArgb(64, 64, 64); } } }
        public static Image PlayIcon { get { if (MediaControl.IsPlaying) { return Render(Resources.icons8_pause_100); } else { return Render(Resources.icons8_play_100); } } }
        public static Image MuteIcon { get { if (MediaControl.Muted) { return Render(Resources.icons8_mute_100); } else { return Render(Resources.icons8_audio_100); } } }
        public static Image CurrentAlbumArtIcon { get { if (MediaControl.CurrentSongArt != null) { return MediaControl.CurrentSongArt; } else { return RenderAnySize(Resources.Play_List); } } }
        public static Color RandomColor { get { return Color.FromArgb(rand.Next(20, 240), rand.Next(20, 240), rand.Next(20, 240)); } }

        public Form2()
        {
            try
            {
                KillCalled = false;
                LastSaid = "";
                ShowForms = new List<Form>();
                rand = new Random();
                if (Settings.Default.MyName == "") { Settings.Default.MyName = "AI"; }
                new Thread(Start).Start();
                new Thread(LoadClassesAndUpdateThread).Start();

                try
                {
                    if (!Directory.Exists(Settings.Default.SettingsFolder) || !Settings.Default.SettingsFolder.EndsWith("\\"))
                    {
                        Settings.Default.SettingsFolder = Path.GetDirectoryName(Application.ExecutablePath) + "\\";
                        Cw("Settings folder reset");
                    }
                }
                catch (Exception ex)
                {
                    Settings.Default.SettingsFolder = "";
                    new ExHandle(ex);
                }

                switch (rand.Next(1, 5))
                {
                    case 1:
                        new NB("Comming Online now", Settings.Default.MyName, 100);
                        break;
                    case 2:
                        new NB("Hello " + Settings.Default.UsersName + ", allow me to load my databases", Settings.Default.MyName, 100);
                        break;
                    case 3:
                        new NB("Hello, loading databases quickly", Settings.Default.MyName, 100);
                        break;
                    default:
                        new NB(ToD + ", starting up now", Settings.Default.MyName, 100);
                        break;
                }

                InitializeComponent();
                this.PB_1.CoreClickHandler += new System.EventHandler(this.PB_1_Click);
                PB_1.ForeColor = Color.Turquoise;
                PB_1.CoreBrushAngle = 270;

                Media = new MediaControl();

                ImLoaded = true;
                this.Show();
            }
            catch (Exception ex)
            {
                new ExHandle(ex, "An exception occurred when I tried to load. ", false, true);
            }
        }

        #region Core
        void Start()
        {
            Voice = new SpeechSynthesizer();
            MainVc = new SpeechRecognitionEngine();
            BackGroundVc = new SpeechRecognitionEngine();

            MainChoices = new Choices();
            Listening = false;
            GramarLoaded = false;
            AudioInDisabled = false;

            UpdatingCommands = true;

            LastCommand = new List<CalledCommand>();
            //This loads and sets the command logger in the commands handler file
            //CommandHandlers.cs usues the same class
            LastCommand.Add(new CalledCommand("", 0));
            LastCommand[0].Called = true;
            try
            {
                try
                {
                    Voice.Volume = VoiceVolume;
                    Voice.SpeakCompleted += Voice_SpeakCompleted;
                    Voice.SpeakStarted += Voice_SpeakStarted;

                    foreach (System.Speech.Synthesis.InstalledVoice v in Form2.Voice.GetInstalledVoices())
                    {
                        if (Settings.Default.VoiceName == v.VoiceInfo.Name)
                        {
                            try { Voice.SelectVoice(Settings.Default.VoiceName); }
                            catch (Exception ex) { new ExHandle(ex, "I failed to set the voice synthesizer " + Settings.Default.VoiceName); }
                        }
                    }
                }
                catch (Exception ex) { new ExHandle(ex, "Failure while setting up voice synthesizer, ", false, true); }
                try
                {
                    try
                    {
                        BackGroundVc.SetInputToDefaultAudioDevice();
                    }
                    catch (Exception ex) { new ExHandle(false, ex); Say("I have failed to set the default input device as the ears for my speech recogniser, please check that I have a microphone installed, working and not disabled, I may not be able to hear until I am relaunched and the problem is fixed."); }

                    BackGroundVc.LoadGrammarAsync(new Grammar(new GrammarBuilder(new Choices(
                        Settings.Default.MyName, "Come back online", "Im back", "Wake up",
                        "Mute", "Unmute",
                        "Play Music", "Play Audio", "Play Track", "Resume Music", "Resume Audio", "Resume Track", "Play Video", "Play Clip", "Resume Video", "Resume Clip", "Play Movie", "Resume Movie",
                        "Pause Music", "Pause Audio", "Pause Track", "Pause Video", "Pause Clip", "Pause Movie",
                        "Next song", "Next track",
                        "Previous song", "Previous track"))));
                    BackGroundVc.SpeechRecognized += new EventHandler<SpeechRecognizedEventArgs>(BackGroundVc_SpeechRecognized);
                }
                catch (Exception ex) { new ExHandle(ex, "I failed to load my background voice commands, " + ex.Message, false, false); Sayr("I failed to load my background voice commands, " + ex.Message); }

                try
                {
                    //Wait For FileList
                    Wait:

                    if (!FL.Loaded)
                    { Thread.Sleep(50); goto Wait; }

                    UpdateVoiceCommands(true);

                    try
                    {
                        MainVc.SetInputToDefaultAudioDevice();
                    }
                    catch (Exception ex)
                    {
                        new ExHandle(false, ex);
                    }
                    MainVc.SpeechRecognized += new EventHandler<SpeechRecognizedEventArgs>(MainVc_SpeechRecognized);
                    MainVc.AudioSignalProblemOccurred += new EventHandler<AudioSignalProblemOccurredEventArgs>(MainVc_AudioSignalProblem);
                    MainVc.AudioLevelUpdated += new EventHandler<AudioLevelUpdatedEventArgs>(MainVc_AudioLevelUpdate);
                    MainVc.SpeechRecognitionRejected += new EventHandler<SpeechRecognitionRejectedEventArgs>(MainVc_SpeechRecognitionRejected);

                }
                catch (Exception ex) { new ExHandle(ex); Sayr("I failed to load my main voice commands, " + ex.Message); }
            }
            catch (Exception ex)
            { new ExHandle(ex); Sayr("I had an unexpected error when I was loading my voice recogniseres, I am unable to understand anything you say, " + ex.Message); }

            #region Set settings if null or defaults
            if (Settings.Default.UsersName == "____!____") { Settings.Default.UsersName = Environment.UserName; }

            if (Settings.Default.MusicLibrary == null)
            {
                Settings.Default.MusicLibrary = new System.Collections.Specialized.StringCollection
                {
                    Environment.GetFolderPath(Environment.SpecialFolder.MyMusic),
                    @"C:\Users\Public\Public Music"
                };
                SaveOnShutDown = true;
            }

            if (Settings.Default.VideoLibrary == null)
            {
                Settings.Default.VideoLibrary = new System.Collections.Specialized.StringCollection
                {
                    Environment.GetFolderPath(Environment.SpecialFolder.Personal) + @"\Videos",
                    @"C:\Users\Public\Public Videos"
                };
                SaveOnShutDown = true;
            }

            if (Settings.Default.DocumentsLibrary == null)
            {
                Settings.Default.DocumentsLibrary = new System.Collections.Specialized.StringCollection
                {
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    @"C:\Users\Public\Public Documents",
                    Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\OneDrive\\",
                    Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory)
                };
                SaveOnShutDown = true;
            }
            #endregion

            Welcome();
        }

        public static void CreateOperationalCommandsList()
        {
            //First save the current commands list
            if (OperationalCommands != null && OperationalCommands.Count > 0) { Cmd.SaveDatabase(); }
            UpdatePercentage = 1;

            //Then begin a refresh
            List<Cmd> CombinationList = new List<Cmd>();

            #region Starts the list with the default commands that are built in
            try
            {
                foreach (Cmd n in Cmd.DefInternalCommands)
                {
                    CombinationList.Add(n);
                }
            }
            catch (Exception ex)
            {
                new ExHandle(ex, "Failure loading built in default commands database", true, true);
                new LogEvent(LogEventTypes.BigProblem, "Failed to load the default commands built in database. Exception has already been logged.");
            }
            UpdatePercentage = 5;
            #endregion

            #region Creates a list of Auto Command Builder commmands and adds them
            List<Cmd> ACB = Cmd.AutoCommandBuilder();
            int cnt = ACB.Count;
            int k = 0;

            foreach (Cmd a in ACB)
            {
                CombinationList.Add(a);
                k++;
                UpdatePercentage = 15 + (5 * (k / cnt));
            }

            #endregion

            #region Loads all the old commands from the database and adds them
            List<Cmd> PreviouslySavedCommmands = Cmd.LoadCommands(Settings.Default.SettingsFolder + Cmd.FileName);

            if (PreviouslySavedCommmands != null)
            {
                cnt = PreviouslySavedCommmands.Count;
                for (int f = 0; f < cnt; f++)
                {
                    if (PreviouslySavedCommmands[f].CommandAuther != Cmd.CommandAuthers.AutoCommandBuilder && PreviouslySavedCommmands[f].CommandAuther != Cmd.CommandAuthers.Default)
                    {
                        CombinationList.Add(PreviouslySavedCommmands[f]);
                        Cw("Command loaded from db and continued into new commands list : [" + PreviouslySavedCommmands[f].ID + "]" + PreviouslySavedCommmands[f].CommandPhrase);
                    }
                    UpdatePercentage = 20 + (10 * (f / cnt));
                }
            }
            else
            {
                Say("I could not load my saved commands, all operational commands are default built in commands and from the automated command builder.");
            }

            #endregion

            #region Checks all commands in the entire list
            cnt = CombinationList.Count();
            Cmd.AllIDs = new List<string>();

            for (int x = 0; x < cnt; x++)
            {
                CombinationList[x].Check();
                Cmd.AllIDs.Add(CombinationList[x].ID);
                UpdatePercentage = 30 + (15 * (x / cnt));
                UpdateRate++;
            }
            #endregion

            OperationalCommands = CombinationList;
        }

        public static void UpdateVoiceCommands(bool ForStartUp)
        {
            if (!ForStartUp)
            {
                Cw("Creating new commands list");
                CreateOperationalCommandsList();
                Cw("OperationalCommands list updated");
            }
            else
            {
                OperationalCommands = Cmd.LoadCommands(Settings.Default.SettingsFolder + Cmd.FileName);
                Cw("Commands loaded quickly");
            }

            if (OperationalCommands == null || OperationalCommands.Count == 0)
            {
                new LogEvent(LogEventTypes.UnexpectedProblem, "After loading the the commands database, Operational commands was blank");
                CreateOperationalCommandsList();
            }

            UpdatePercentage = 45;

            bool WasListening = false;
            if (Listening) { StopListening(); WasListening = true; }
            UpdatingCommands = true;

            MainChoices = Cmd.LoadListToChoices(OperationalCommands);

            Cw(OperationalCommands.Count + " Commands loaded to voice recogniser choices");

            UpdatePercentage = 90;

            if (GramarLoaded) { MainVc.UnloadAllGrammars(); Cw("Unloading Gramar"); }
            MainVc.LoadGrammar(new Grammar(new GrammarBuilder(MainChoices)));
            GramarLoaded = true;
            UpdatePercentage = 96;

            if (WasListening) { Listen(); }

            UpdatingCommands = false;
            UpdatePercentage = 100;
        }

        public static void UpdateVoiceCommandsFromAThread()
        {
            UpdateVoiceCommands(false);
        }

        public static void Killapp()
        {
            KillCalled = true;
            StopListening();
            BackGroundVc.RecognizeAsyncStop();

            Settings.Default.Save();

            SaveAll();

            Environment.ExitCode = 0;
            Environment.Exit(0);
            Application.Exit();
        }

        public static void SaveAll()
        {
            if (!Directory.Exists(Settings.Default.SettingsFolder))
            {
                Settings.Default.SettingsFolder = Path.GetDirectoryName(Application.ExecutablePath) + "\\";
            }
            if (!Settings.Default.SettingsFolder.EndsWith("\\"))
            {
                Settings.Default.SettingsFolder += "\\";
            }
            Cmd.SaveDatabase();
            if (SaveOnShutDown || SaveFileListOnShutDown)
            {
                FL.Save();
            }
            SaveOnShutDown = false;
            Vars.Save();

            if (DictationPadForm.ReplaceStrings != null)
            {
                DictationPadForm.SaveReplaceNames();
            }
        }

        void Welcome()
        {
            if (Settings.Default.StartListeningOnStartup)
            {
                try
                {
                    MainVc.RecognizeAsync(RecognizeMode.Multiple);
                    Listening = true;
                }
                catch (Exception ex)
                {
                    new ExHandle(ex, "I cannot understand what you say.", false, true);
                    AudioInDisabled = true;
                }
            }

            if (Settings.Default.GiveUpdateOnStartup)
            {
                Say(Settings.Default.Startup_Voice);
            }

            UpdatingCommands = false;
        }
        #endregion

        #region Threads
        void CheckSleepTimer()
        {
            while (!KillCalled)
            {
                if ((int)((double)Settings.Default.SleepTimeOut_Seconds) == SleepCountUp)
                {
                    Cw("Sleep time reached");
                    StopListening();
                }
                SleepCountUp++;
                Thread.Sleep(1000);
            }
        }
        void CheckKeyboardKeys()
        {
            new Thread(CheckSleepTimer).Start();
            while (!KillCalled)
            {
                if (MediaControl.IsPlaying || MediaControl.PlayCalled)
                {
                    Thread.Sleep(20);
                }
                else
                {
                    Thread.Sleep(700);
                }

                try
                {

                    if ((Keyboard.GetKeyStates(Key.MediaNextTrack) & KeyStates.Down) > 0)
                    {
                        if (MediaControl.IsPlaying)
                        {
                            MediaControl.NextTrack();
                            Thread.Sleep(700);
                        }
                    }
                    else if ((Keyboard.GetKeyStates(Key.MediaPlayPause) & KeyStates.Down) > 0)
                    {
                        if (MediaControl.PlayCalled && !MediaControl.IsPlaying)
                        {
                            MediaControl.Play();
                            Thread.Sleep(700);
                        }
                        else if (MediaControl.PlayCalled && MediaControl.IsPlaying)
                        {
                            MediaControl.Pause();
                            Thread.Sleep(700);
                        }
                    }
                    else if ((Keyboard.GetKeyStates(Key.MediaPreviousTrack) & KeyStates.Down) > 0)
                    {
                        if (MediaControl.IsPlaying)
                        {
                            MediaControl.PreviousTrack();
                            Thread.Sleep(700);
                        }
                    }
                    else if ((Keyboard.GetKeyStates(Key.LeftCtrl) & KeyStates.Down) > 0 && (Keyboard.GetKeyStates(Key.LeftAlt) & KeyStates.Down) > 0 && (Keyboard.GetKeyStates(Key.RightShift) & KeyStates.Down) > 0)
                    {
                        Cw("Showing Type In Commands");
                        FX_ComeForward = true;
                        FX_ShowTypeInCommands = true;
                        Thread.Sleep(700);
                    }
                    else if (((Keyboard.GetKeyStates(Key.LeftCtrl) & KeyStates.Down) > 0 || (Keyboard.GetKeyStates(Key.RightCtrl) & KeyStates.Down) > 0) && ((Keyboard.GetKeyStates(Key.LeftShift) & KeyStates.Down) > 0 || (Keyboard.GetKeyStates(Key.RightShift) & KeyStates.Down) > 0) && (Keyboard.GetKeyStates(Key.C) & KeyStates.Down) > 0)
                    {
                        Cw("Reading From Clock Board");
                        ReadFromClipBoard();
                    }
                    else if (((Keyboard.GetKeyStates(Key.LeftCtrl) & KeyStates.Down) > 0 || (Keyboard.GetKeyStates(Key.RightCtrl) & KeyStates.Down) > 0) && ((Keyboard.GetKeyStates(Key.LeftShift) & KeyStates.Down) > 0 || (Keyboard.GetKeyStates(Key.RightShift) & KeyStates.Down) > 0) && ((Keyboard.GetKeyStates(Key.LeftAlt) & KeyStates.Down) > 0 || (Keyboard.GetKeyStates(Key.RightShift) & KeyStates.Down) > 0))
                    {
                        Voice.SpeakAsyncCancelAll();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Cannot read keyboard data");
                    new ExHandle(true, ex);
                }
            }
            Form2.Cw("Keyboard thread has ended");
        }

        void LoadClassesAndUpdateThread()
        {
            /***Set classes here***/
            Form2.Cw("Loading classes");
            Vars.Load();
            FL = new FL();

            Thread k1 = new Thread(CheckKeyboardKeys);
            CheckForIllegalCrossThreadCalls = false;
            k1.SetApartmentState(ApartmentState.STA);
            k1.Start();

            //Updating commands is in Form2
            PromptUpdateCommands = true;
            //KillCalled is in Form2
            WasVolume = 100;

            FormCheck:
            if (!ImLoaded) { Thread.Sleep(50); goto FormCheck; }
            Form2.Cw("Loading timer1");
            timer1.Start();
            Form2.Cw("timer1 loaded");


            Thread.Sleep(20000);
            int reca = 3;

            int x = 0;

            while (!KillCalled)
            {
                if (x >= 8000)
                { x = 0; }
                else
                { x++; }

                if (x == 4000 || FL.SuspectedDuplication)
                {
                    Form2.Cw("Checking FileList for duplicates");
                    FL.FilesList = FL.CheckForFileDuplications(FL.FilesList);
                    Form2.Cw("Done checking FileList for duplicates");
                }

                if (reca > 5)
                {
                    reca = 0;
                    Form2.Cw("Updating FileListAsync");
                    FL.UpdateAllAsync();
                }
                else if (x == 0) { reca++; }

                if ((x == 30000 || x == 60000) && SaveOnShutDown)
                { Form2.Cw("Autosaving FileList"); new Thread(SaveAll).Start(); }

                if (x == 50000 && SaveFileListOnShutDown)
                { Form2.Cw("Autosaving FileList"); new Thread(FL.Save).Start(); }

                Thread.Sleep(100);
            }
        }
        private void Timer_Forms_Tick(object sender, EventArgs e)
        {
            GiveTimeToProcess = false;


            for (int c = 0; c < ShowForms.Count; c++)
            {
                ShowForms[c].Show();
                ShowForms.RemoveAt(c);
            }

            #region Functions
            if (FX_PlayVideo != "")
            {
                new VideoPlayer(FX_PlayVideo);
                FX_PlayVideo = "";
            }
            if (FX_Hide)
            {
                try
                {
                    FX_Hide = false;
                    this.Hide();

                }
                catch (Exception ex) { new ExHandle(ex, "I failed to hide my window, "); }
            }
            if (FX_ComeForward)
            {
                try
                {
                    FX_ComeForward = false;
                    if (this.WindowState != FormWindowState.Normal) { this.WindowState = FormWindowState.Normal; }
                    this.Show();
                    this.BringToFront();
                }
                catch (Exception ex) { new ExHandle(ex, "I failed to bring the window forward, "); }
            }
            if (FX_SendToBack)
            {
                try
                {
                    FX_SendToBack = false;
                    this.SendToBack();
                }
                catch (Exception ex) { new ExHandle(ex, "I failed to send my window to the back, "); }
            }
            if (FX_Minimize)
            {
                try
                {
                    FX_Minimize = false;
                    if (this.WindowState != FormWindowState.Minimized)
                    { this.WindowState = FormWindowState.Minimized; }
                }
                catch (Exception ex) { new ExHandle(ex, "I failed to minimize my main interface window, "); }
            }
            if (FX_ShowSettings)
            {
                try
                {
                    FX_ShowSettings = false;
                    new SettingsForm();
                }
                catch (Exception ex) { new ExHandle(ex, "I failed to show my settings form, "); }
            }
            if (FX_ShowMusicLibrary)
            {
                try
                {
                    FX_ShowMusicLibrary = false;
                    new MusicLibrary();
                }
                catch (Exception ex) { new ExHandle(ex, "I failed to display my music library, "); }
            }
            if (FX_NextTrack)
            {
                FX_NextTrack = false;
                MediaControl.NextTrack();
            }
            if (FX_ShowEventViewer)
            {
                try
                {
                    FX_ShowEventViewer = false;
                    new EventsViewer();
                }
                catch (Exception ex) { new ExHandle(ex, "I failed to load my Events Viewer form. This event will still be logged, "); }
            }
            if (FX_ShowAddCommand)
            {
                try
                {
                    FX_ShowAddCommand = false;
                    new NewFxCmdForm();
                }
                catch (Exception ex) { new ExHandle(ex, "I failed to load my add commands dialog, "); }
            }
            if (FX_ShowAllCommands)
            {
                try
                {
                    FX_ShowAllCommands = false;
                    new CommandsListForm();
                }
                catch (Exception ex) { new ExHandle(ex, "I failed to display my commands list form, "); }
            }
            if (FX_ShowTypeInCommands)
            {
                try
                {
                    FX_ShowTypeInCommands = false;
                    new TypeInCommand();
                }
                catch (Exception ex) { new ExHandle(ex, "I failed to display my commands list form, "); }
            }
            #endregion
        }
        private void Timer1_tick(object sender, EventArgs e)
        {
            if (PB_1.Text != Settings.Default.MyName)
            { PB_1.Text = Settings.Default.MyName; }

            string dis;

            #region Notifications
            if (Notifications.Count != 0)
            {
                int pos = 5;

                while (Notifications.Count != 0)
                {
                    new Form_Notification(Notifications[0].Title, Notifications[0].Message, Notifications[0].Action, Notifications[0].Path, Notifications[0].Icon, pos).Update();
                    pos += 5 + 130;
                    Notifications.RemoveAt(0);
                }
            }
            #endregion

            #region Status's
            if (CurrentlyTalking)
            {
                if (PB_1.Font != new Font("Segoe UI", 17))
                { PB_1.Font = new Font("Segoe UI", 17); }
            }
            else
            {
                if (PB_1.Font != new Font("Segoe UI", 15))
                { PB_1.Font = new Font("Segoe UI", 15); }
            }

            if (Listening)
            {
                if (PB_1.TextBottom != "Listening")
                { PB_1.TextBottom = "Listening"; }

                if (PB_1.ProgressColor1 != Color.LightGreen)
                {
                    PB_1.ProgressColor1 = Color.LimeGreen;
                    PB_1.ProgressColor2 = Color.LimeGreen;
                }

                if (PB_1.StartAngle != (int)(270 + ((100 - AudioLevel) * 1.8)))
                {
                    PB_1.StartAngle = (int)(270 + ((100 - AudioLevel) * 1.8));
                    PB_1.Value = AudioLevel;
                }
            }
            else if (UpdatingCommands)
            {
                if (PB_1.Text != UpdatePercentage.ToString() + "% Complete")
                {
                    PB_1.TextBottom = "Updating Commands";
                    PB_1.ProgressColor1 = Color.OrangeRed;
                    PB_1.ProgressColor2 = Color.OrangeRed;
                    PB_1.Value = Convert.ToInt32(UpdatePercentage);
                    PB_1.Text = UpdatePercentage.ToString() + "% Complete";

                }
                if (UpdateRate != 0 && PB_1.Text != UpdatePercentage.ToString() + "% (" + UpdateRate + "/.01s)")
                {
                    PB_1.Text = UpdatePercentage.ToString() + "% (" + UpdateRate + "/.01s)";
                    UpdateRate = 0;
                }
            }
            else if (MediaControl.Muted)
            {
                if (PB_1.TextBottom != "Muted")
                {
                    PB_1.TextBottom = "Muted";
                    PB_1.ProgressColor1 = Color.Red;
                    PB_1.ProgressColor2 = Color.Red;
                    PB_1.Value = 100;
                }
            }
            else
            {
                if (MouseHoveringOverToggle)
                {
                    if (Listening)
                    {
                        if (PB_1.TextBottom != "Stop Listening?")
                        { PB_1.TextBottom = "Stop Listening?"; }
                    }
                    else
                    {
                        if (PB_1.TextBottom != "Start Listening?")
                        { PB_1.TextBottom = "Start Listening?"; }
                    }
                }
                else if (AudioInDisabled)
                {
                    if (PB_1.TextBottom != "Recogniser Off")
                    { PB_1.TextBottom = "Recogniser Off"; }
                }
                else
                {
                    PB_1.TextBottom = "Sleeping";
                }

                if (PB_1.ProgressColor1 != Color.Red)
                {
                    PB_1.ProgressColor1 = Color.Red;
                    PB_1.ProgressColor2 = Color.Red;
                    PB_1.Value = 100;
                }
            }
            #endregion

            #region Current song title and  Last Audio Input
            if (SetCurrentSongTitleURL != MediaControl.Player.URL)
            {

                SetCurrentSongTitleURL = MediaControl.Player.URL;

                Title_pos = 0;
            }

            if (MediaControl.CurrentSongTitle.Length > 19)
            {
                dis = MediaControl.CurrentSongTitle.Substring(Title_pos, 18);

                if (Title_pos + 18 >= MediaControl.CurrentSongTitle.Length)
                { Title_pos = 0; }
                else
                { Title_pos++; }
            }
            else { dis = MediaControl.CurrentSongTitle; }

            if (LastAudioInput != SetLastAudioInput && FadeOut == 15)
            {
                PB_1.TextTop = LastAudioInput;
                SetLastAudioInput = LastAudioInput;
                FadeOut = 0;
            }
            else if (FadeOut >= 3)
            {
                PB_1.TextTop = dis;
                FadeOut = 15;
            }
            else { FadeOut++; }
            #endregion

            #region Colours
            Color C1;
            Color C2;

            if (SuccessfullRecognition != 0)
            { SuccessfullRecognition -= 1; C2 = Color.Green; }
            else if (FailedRecognition != 0)
            { FailedRecognition -= 1; C2 = Color.DarkRed; }
            else
            { C2 = ToggleBackColor; }

            if (PB_1.CoreColor2 != C2) { PB_1.CoreColor2 = C2; }

            if (Threads != 0)
            { LastHeu += 20; if (LastHeu >= 360) { LastHeu = 0; } C1 = HlsToRgb(LastHeu, 0.5, 0.8); }
            else
            { C1 = ToggleBackColor; }

            if (PB_1.CoreColor1 != C1) { PB_1.CoreColor1 = C1; }
            #endregion

            #region Skip at marker && Continue Playing
            if (MediaControl.IsPlaying && MediaControl.Player.Ctlcontrols.currentPosition >= MediaControl.SkipAtMarker && MediaControl.SkipAtMarker != 0)
            {
                FX_NextTrack = true;
            }
            if (MediaControl.IsPlaying)
            {
                if (MediaControl.Player.Ctlcontrols.currentPosition - 1 == MediaControl.Player.currentMedia.duration)
                {
                    Cw("Skipping one second ahead");
                    MediaControl.NextTrack();
                }
            }
            #endregion


            if (KillCalled) { this.Hide(); this.Close(); }
        }

        public static Color[] ThinkColours =
        { Color.PeachPuff, Color.OrangeRed, Color.Magenta, Color.Purple, Color.PaleTurquoise, Color.DarkTurquoise, Color.Lime, Color.Gold,
            Color.GreenYellow, Color.Honeydew, Color.RoyalBlue, Color.MistyRose, Color.Moccasin, Color.Navy, Color.NavajoWhite, Color.Teal,
        Color.MediumSeaGreen, Color.MediumVioletRed};
        #endregion

        #region ColourMethods
        private static double QqhToRgb(double q1, double q2, double hue)
        {
            if (hue > 360) hue -= 360;
            else if (hue < 0) hue += 360;

            if (hue < 60) return q1 + (q2 - q1) * hue / 60;
            if (hue < 180) return q2;
            if (hue < 240) return q1 + (q2 - q1) * (240 - hue) / 60;
            return q1;
        }

        public static Color HlsToRgb(double h, double l, double s)
        {
            int r, g, b;

            double p2;
            if (l <= 0.5) p2 = l * (1 + s);
            else p2 = l + s - l * s;

            double p1 = 2 * l - p2;
            double double_r, double_g, double_b;
            if (s == 0)
            {
                double_r = l;
                double_g = l;
                double_b = l;
            }
            else
            {
                double_r = QqhToRgb(p1, p2, h + 120);
                double_g = QqhToRgb(p1, p2, h);
                double_b = QqhToRgb(p1, p2, h - 120);
            }

            // Convert RGB to the 0 to 255 range.
            r = (int)(double_r * 255.0);
            g = (int)(double_g * 255.0);
            b = (int)(double_b * 255.0);

            return Color.FromArgb(r, g, b);
        }
        #endregion

        #region Audio Inputs
        public static void Listen()
        {
            if (Listening)
            {
                Cw("Listen() called twice");
            }
            else
            {
                try
                {
                    MainVc.SetInputToDefaultAudioDevice();
                    MainVc.RecognizeAsync(RecognizeMode.Multiple);
                    BackGroundVc.RecognizeAsyncStop();
                    Listening = true;
                    AudioInDisabled = false;
                    if (MediaControl.Muted) { MediaControl.UnMute(); }
                }
                catch (Exception ex) { new ExHandle(ex, "Failed to engage main voice recogniser, "); }
            }
        }

        public static void StopListening()
        {
            if (!Listening)
            {
                Cw("StopListening() called twice");
            }
            else
            {
                try
                {
                    BackGroundVc.RecognizeAsync(RecognizeMode.Multiple);
                    MainVc.RecognizeAsyncStop();
                    Listening = false;
                    AudioInDisabled = false;
                }
                catch (Exception ex) { new ExHandle(ex, "Failed to pause main voice recogniser, "); }

            }
        }

        private void MainVc_AudioSignalProblem(object sender, AudioSignalProblemOccurredEventArgs e)
        {
            if (e.AudioSignalProblem == AudioSignalProblem.NoSignal || e.AudioSignalProblem == AudioSignalProblem.None)
            {

            }
            else
            {
                if (e.AudioSignalProblem == LastAudioSignalProblem)
                {
                    if (ASPCount == 5)
                    {
                        if (e.AudioSignalProblem == AudioSignalProblem.TooSoft)
                        {
                            if (!TooQuietAsked) { Say(Settings.Default.UsersStatus + " please speak up|I am afraid I cannot quite hear you|" + Settings.Default.UsersStatus + " i cannot quite hear you"); TooQuietAsked = true; }
                        }
                        else if (e.AudioSignalProblem == AudioSignalProblem.TooNoisy)
                        {
                            Say(Settings.Default.UsersStatus + " please speak more clearly|I am afraid I cannot understand you|" + Settings.Default.UsersStatus + " i cannot quite understamd what you are saying|Its a little too Noicy for me to understand you");
                        }
                        else if (e.AudioSignalProblem == AudioSignalProblem.TooFast)
                        {
                            Say(Settings.Default.UsersStatus + " please speak slower|Please speak more slowly|" + Settings.Default.UsersStatus + " i cannot quite understamd what you are saying, please speak slower|You are speaking too fast for me to understand you");
                        }
                        else
                        {
                            Say("Sorry " + Settings.Default.UsersStatus + " however i am struggling to understand you, " + e.AudioSignalProblem);
                            Cw("MainVc>Audio Signal Problem:\t" + e.AudioSignalProblem + "\r\nAudio Level:\t" + e.AudioLevel + "\r\nAudio Position:\t" + e.AudioPosition);

                            LastAudioSignalProblem = e.AudioSignalProblem;
                        }
                        ASPCount += 1;
                    }
                    else { ASPCount += 1; }
                }
                else
                {
                    LastAudioSignalProblem = e.AudioSignalProblem;
                    ASPCount = 1;
                }

            }


        }

        public static void StopAllAudioInput()
        {
            try
            {
                if (BackGroundVc.AudioState != AudioState.Stopped)
                {
                    BackGroundVc.RecognizeAsyncCancel();
                }
                if (MainVc.AudioState != AudioState.Stopped)
                {
                    MainVc.RecognizeAsyncCancel();
                }
                Listening = false;
                AudioInDisabled = true;
            }
            catch (Exception ex) { new ExHandle(ex, "Failed to stop all audio inputs, "); }
        }
        #endregion

        #region Audio Output
        public static void SayAx(string Words)
        {
            Cw(">\n>SayAx> " + Words + "\n>");

            if (Words != "")
            {


                Words = Cmd.RemoveVars(Words);

                Voice.SpeakAsync(Words);
                LastSaid = Words;
            }
        }

        public static void Sayr(string words)
        {
            bool retried = false;
            start:

            try
            {
                Cw("\nSayr> " + words + "\n");
                Voice.Speak(words);
            }
            catch (Exception ex)
            {
                try
                {
                    if (!retried)
                    {
                        retried = true;
                        Voice = new SpeechSynthesizer();
                        goto start;
                    }
                }
                catch { }

                try { new ExHandle(true, ex); } catch { }
            }

        }

        public static void Say(string Input)
        {
            if (Input == "")
            {

            }
            else if (Input.Contains("|"))
            {
                string[] vars = Input.Split("|".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
                SayAx(vars[rand.Next(0, vars.Count())]);
            }
            else
            {
                SayAx(Input);
            }
        }

        public static void ReadFromClipBoard()
        {
            IDataObject iData = Clipboard.GetDataObject();

            if (iData.GetDataPresent(DataFormats.UnicodeText))
            {
                Form2.Say(DictationPadForm.AutoCorrect(Convert.ToString(iData.GetData(DataFormats.UnicodeText))));
                new NB("Reading out text from the clip board. Press Ctrl + Alt + Shift to stop talking.", "Reading out text");
                Thread.Sleep(700);
            }
            else if (iData.GetDataPresent(DataFormats.Text))
            {
                Form2.Say(DictationPadForm.AutoCorrect(Convert.ToString(iData.GetData(DataFormats.Text))));
                new NB("Reading out text from the clip board. Press Ctrl + Alt + Shift to stop talking.", "Reading out text");
                Thread.Sleep(700);
            }
            else
            {
                string data = Convert.ToString(iData.GetData(iData.GetType()));
                Form2.Cw("Clipboard type is : " + Convert.ToString(iData.GetType()) + ". \nThe converted data: " + data);
            }
        }
        #endregion

        #region Debugging Methods
        public static void Cw(string tezt)
        {
            //DevForm.OutPut += "\r\n\r\n" + tezt;
            Console.WriteLine("\n>" + tezt);
        }
        #endregion

        #region Form Animation
        private void Voice_SpeakStarted(object sender, SpeakStartedEventArgs e)
        {
            WasVolume = Settings.Default.Volume;
            if (Settings.Default.Volume >= Settings.Default.VC_DuckVolumeIf && MediaControl.Loaded)
            {
                MediaControl.SetVolume((int)((double)VoiceVolume * 0.4));
            }
            CurrentlyTalking = true;
        }

        private void Voice_SpeakCompleted(object sender, SpeakCompletedEventArgs e)
        {
            CurrentlyTalking = false;

            if (WasVolume != Settings.Default.Volume && MediaControl.Loaded)
            {
                MediaControl.SetVolume(WasVolume);
            }
        }

        private void MainVc_AudioLevelUpdate(object sender, AudioLevelUpdatedEventArgs e)
        {
            AudioLevel = e.AudioLevel;

            if (Listening)
            {
                PB_1.Value = AudioLevel;
                PB_1.StartAngle = (int)(270 + ((100 - AudioLevel) * 1.8));
            }
            Application.DoEvents();
        }

        private void PB_1_Click(object sender, EventArgs e)
        {
            if (!GiveTimeToProcess)
            {
                GiveTimeToProcess = true;
                if (PB_1.Sections.Count == 0)
                {
                    ShowAllButtonsAndHidePanels();
                }
                else
                {
                    HideAllButtonsAndPanels();
                }
            }
        }

        private void PB_1_MouseEnter(object sender, EventArgs e)
        {
            MouseHoveringOverToggle = true;
        }

        private void PB_1_MouseLeave(object sender, EventArgs e)
        {
            MouseHoveringOverToggle = false;
        }

        void HideAllButtonsAndPanels()
        {
            ClearSectors();
        }

        void PortionSectorsAndInvalidate()
        {
            double factor = (360 / (double)PB_1.Sections.Count);
            int ColourVal = 36;
            bool reverse = false;
            Color NowColor;

            PB_1.Sections.Insert(0, new CircleSections() { StartAngle = 0, BrushAngle = 180, SweepAngle = 360, Color1 = Settings.Default.CircleBackColor1, Color2 = Settings.Default.CircleBackColor2, IgnoreClick = true, Text = "", SweepThickness = Settings.Default.SectorThickness });

            for (int i = 1; i < (double)PB_1.Sections.Count; i++)
            {
                if (Settings.Default.ColorMode == 0)
                {
                    if (ColourVal >= 350)
                    {
                        reverse = true;
                    }
                    else if (ColourVal <= 40)
                    {
                        reverse = false;
                    }

                    if (reverse)
                    {
                        ColourVal -= 40;
                    }
                    else
                    {
                        ColourVal += 40;
                    }

                    NowColor = HlsToRgb(ColourVal, 0.4, 0.5);
                }
                else
                {
                    NowColor = Color.FromArgb((int)(i * factor) / 360, (int)(i * factor) / 360, (int)(i * factor) / 360);
                }

                PB_1.Sections[i].StartAngle = (factor * (double)(i - 1));
                PB_1.Sections[i].SweepAngle = factor;
                PB_1.Sections[i].BrushAngle = (float)PB_1.Sections[i].StartAngle - 90;
                PB_1.Sections[i].Color1 = NowColor;
                PB_1.Sections[i].Color2 = NowColor;
                PB_1.Sections[i].TextColor = Settings.Default.TextColor;
                PB_1.Sections[i].TextFont = new Font(FontFamily.GenericSansSerif, 7, FontStyle.Regular);
                PB_1.Sections[i].SweepThickness = Settings.Default.SectorThickness;
            }
            PB_1.Invalidate();
        }

        public static Bitmap Render(Image img)
        {
            Bitmap ret = new Bitmap(img, 32, 32);

            for (int y = 0; y < ret.Height; y++)
            {
                for (int x = 0; x < ret.Width; x++)
                {
                    Color cur = ret.GetPixel(x, y);
                    if (cur.R == 0 && cur.G == 0 && cur.B == 0 && cur.A > 0)
                    {
                        Color s = Settings.Default.SpecialColor;
                        ret.SetPixel(x, y, Color.FromArgb(cur.A, s.R, s.G, s.B));
                    }
                }
            }

            return ret;
        }

        public static Bitmap RenderAnySize(Image img)
        {
            Bitmap ret = new Bitmap(img);

            for (int y = 0; y < ret.Height; y++)
            {
                for (int x = 0; x < ret.Width; x++)
                {
                    Color cur = ret.GetPixel(x, y);
                    if (cur.R == 0 && cur.G == 0 && cur.B == 0 && cur.A > 0)
                    {
                        Color s = Settings.Default.SpecialColor;
                        ret.SetPixel(x, y, Color.FromArgb(cur.A, s.R, s.G, s.B));
                    }
                }
            }

            return ret;
        }

        void ClearSectors()
        {
            if (PB_1.Sections.Count > 0)
            { PB_1.Sections.Clear(); }
            PB_1.Invalidate();
        }

        private void BTN_ReturnToMainMenu_Click(object sender, EventArgs e)
        {
            ShowMainSectors();
        }

        void ShowMainSectors()
        {
            ClearSectors();

            CircleSections s = new CircleSections()
            {
                Text = "Settings",
                TextColor = Color.Black,
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(Resources.Settings.ToBitmap()),
                ClickHandler = new EventHandler(PB_Sector_SettingsClick)
            };
            PB_1.Sections.Add(s);

            s = new CircleSections()
            {
                Text = "Add Cmd",
                TextColor = Color.Black,
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(Resources.icons8_add_to_database_48),
                ClickHandler = new EventHandler(BTN_AddCommand_Click)
            };
            PB_1.Sections.Add(s);

            s = new CircleSections()
            {
                Text = "Cmd Setts",
                TextColor = Color.Black,
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(Resources.icons8_database_administrator_48),
                ClickHandler = new EventHandler(BTN_CmdSettings_Click)
            };
            PB_1.Sections.Add(s);

            s = new CircleSections()
            {
                Text = "Music",
                TextColor = Color.Black,
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(global::Your_AI.Properties.Resources.icons8_audio_100),
                ClickHandler = new EventHandler(PB_Sector_Music)
            };
            PB_1.Sections.Add(s);

            s = new CircleSections()
            {
                Text = "Dictation",
                TextColor = Color.Black,
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(Resources.Dictation.ToBitmap()),
                ClickHandler = new EventHandler(BTN_Dictate_Click)
            };
            PB_1.Sections.Add(s);

            s = new CircleSections()
            {
                Text = "Mic Setts",
                TextColor = Color.Black,
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(Resources.icons8_voice_96),
                ClickHandler = new EventHandler(BTN_MicSetts_Click)
            };
            PB_1.Sections.Add(s);

            s = new CircleSections()
            {
                Text = "Toggle Mic",
                TextColor = Color.Black,
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(Resources.icons8_toggle_indeterminate_96),
                ClickHandler = new EventHandler(BTN_ComeBackOnline_Click)
            };
            PB_1.Sections.Add(s);

            s = new CircleSections()
            {
                Text = "Mic Off",
                TextColor = Color.Black,
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(Resources.icons8_offline_96),
                ClickHandler = new EventHandler(BTN_DisableAllAudioInput_Click)
            };
            PB_1.Sections.Add(s);

            s = new CircleSections()
            {
                Text = "Code",
                TextColor = Color.Black,
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(Resources.icons8_code_file_96),
                ClickHandler = new EventHandler(BTN_Debugger_Click)
            };
            PB_1.Sections.Add(s);

            s = new CircleSections()
            {
                Text = "Minimize",
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(Resources.icons8_minimize_window_48),
                ClickHandler = new EventHandler(PB_Button_Minimize_Click)
            };
            PB_1.Sections.Add(s);

            s = new CircleSections()
            {
                Text = "Close",
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(Resources.icons8_close_window_48),
                ClickHandler = new EventHandler(PB_Button_Close_Click)
            };
            PB_1.Sections.Add(s);

            PortionSectorsAndInvalidate();
        }

        private void PB_Sector_SettingsClick(object sender, EventArgs e)
        {
            Cw("Settings Sector clicked");
            ClearSectors();

            CircleSections s = new CircleSections()
            {
                Text = "Show Setts",
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(Resources.Settings.ToBitmap()),
                ClickHandler = new EventHandler(BTN_Settings_Click)
            };
            PB_1.Sections.Add(s);

            s = new CircleSections()
            {
                Text = "Cmd Database",
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(Resources.icons8_database_administrator_48),
                ClickHandler = new EventHandler(BTN_CmdSettings_Click)
            };
            PB_1.Sections.Add(s);

            s = new CircleSections()
            {
                Text = "Add Cmd",
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(Resources.icons8_add_to_database_48),
                ClickHandler = new EventHandler(BTN_AddCommand_Click)
            };
            PB_1.Sections.Add(s);

            s = new CircleSections()
            {
                Text = "New EIS App",
                TextColor = Color.Black,
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(Resources.icons8_code_file_96),
                ClickHandler = new EventHandler(BTN_DebuggerNewApp_Click)
            };
            PB_1.Sections.Add(s);

            s = new CircleSections()
            {
                Text = "Return",
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(Resources.icons8_long_arrow_left_96),
                ClickHandler = new EventHandler(BTN_ReturnToMainMenu_Click)
            };
            PB_1.Sections.Add(s);

            PortionSectorsAndInvalidate();
        }

        private void PB_Sector_Music(object sender, EventArgs e)
        {
            ClearSectors();

            CircleSections s = new CircleSections()
            {
                Text = "+ Vol",
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(Resources.DeAlfa_MoreVol_100),
                ClickHandler = new EventHandler(BTN_IncreaseVolume_Click)
            };
            PB_1.Sections.Add(s);

            s = new CircleSections()
            {
                Text = "- Vol",
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(Resources.DeAlfa_LessVol_100),
                ClickHandler = new EventHandler(BTN_DecreaseVolume_Click)
            };
            PB_1.Sections.Add(s);

            s = new CircleSections()
            {
                Text = "Mute",
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(Resources.icons8_mute_100),
                ClickHandler = new EventHandler(Mute_Click)
            };
            PB_1.Sections.Add(s);

            s = new CircleSections()
            {
                Text = "Library",
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(Resources.Play_List),
                ClickHandler = new EventHandler(BTN_MusicLibrary_Click)
            };
            PB_1.Sections.Add(s);

            s = new CircleSections()
            {
                Text = "Last",
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(Resources.DeAlfa_Previous_100),
                ClickHandler = new EventHandler(BTN_Previous_Click)
            };
            PB_1.Sections.Add(s);

            s = new CircleSections()
            {
                Text = "Play/Pause",
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(Resources.icons8_play_100),
                ClickHandler = new EventHandler(BTN_PlayPause_Click)
            };
            PB_1.Sections.Add(s);

            s = new CircleSections()
            {
                Text = "Next",
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(Resources.DeAlfa_Next_100),
                ClickHandler = new EventHandler(BTN_Next_Click)
            };
            PB_1.Sections.Add(s);

            s = new CircleSections()
            {
                Text = "Shuffle",
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(Resources.icons8_shuffle_100),
                ClickHandler = new EventHandler(BTN_Shuffle_Click)
            };
            PB_1.Sections.Add(s);

            s = new CircleSections()
            {
                Text = "Return",
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(Resources.icons8_long_arrow_left_96),
                ClickHandler = new EventHandler(BTN_ReturnToMainMenu_Click)
            };
            PB_1.Sections.Add(s);



            PortionSectorsAndInvalidate();
        }

        void ShowAllButtonsAndHidePanels()
        {
            ShowMainSectors();
        }

        private void BTN_MicSetts_Click(object sender, EventArgs e)
        {
            ClearSectors();

            CircleSections s = new CircleSections()
            {
                Text = "Mic Off",
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(Resources.icons8_offline_96),
                ClickHandler = new EventHandler(BTN_DisableAllAudioInput_Click)
            };
            PB_1.Sections.Add(s);

            s = new CircleSections()
            {
                Text = "Mic Setts",
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(Resources.icons8_settings_96),
                ClickHandler = new EventHandler(BTN_AudioSettings_Click)
            };
            PB_1.Sections.Add(s);

            s = new CircleSections()
            {
                Text = "Type Cmd",
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(Resources.icons8_rename_96),
                ClickHandler = new EventHandler(BTN_TypeInCommands_Click)
            };
            PB_1.Sections.Add(s);

            s = new CircleSections()
            {
                Text = "Return",
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(Resources.icons8_long_arrow_left_96),
                ClickHandler = new EventHandler(BTN_ReturnToMainMenu_Click)
            };
            PB_1.Sections.Add(s);


            PortionSectorsAndInvalidate();
        }

        private void PB_Button_Minimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
            HideAllButtonsAndPanels();
        }

        private void PB_Button_Close_Click(object sender, EventArgs e)
        {
            HideAllButtonsAndPanels();
            this.Hide();
            Killapp();
        }

        private void PB_1_MouseHover(object sender, EventArgs e)
        {
            MouseHoveringOverToggle = true;
        }

        #endregion

        #region Button Clicks
        private void BTN_Debugger_Click(object sender, EventArgs e)
        {
            _ = new EIS_Editor();
        }

        private void BTN_DebuggerNewApp_Click(object sender, EventArgs e)
        {
            Process.Start(Application.ExecutablePath, "-eiseditor");
        }

        private void Mute_Click(object sender, EventArgs e)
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

        private void BTN_TypeInCommands_Click(object sender, EventArgs e)
        {
            new TypeInCommand();
        }

        private void BTN_DisableAllAudioInput_Click(object sender, EventArgs e)
        {
            StopAllAudioInput();
        }

        private void BTN_ComeBackOnline_Click(object sender, EventArgs e)
        {
            try
            {
                if (UpdatingCommands)
                { Say("Please be patient while I update my commands"); }
                else if (MediaControl.Muted)
                { new NB("I am currently muted, please unmute me first"); }
                else if (Listening)
                { StopListening(); }
                else
                {
                    Listen();
                    if (rand.Next(0, 6) < 3)
                    { Say("Hello|How may I be of assistance|" + SoM); }
                }
            }
            catch (Exception ex) { new ExHandle(ex, "I failed to change my listening-sleep status as I had the exception, "); }
        }

        private void BTN_AudioSettings_Click(object sender, EventArgs e)
        {
            FX_ShowSettings = true;
        }

        private void BTN_IncreaseVolume_Click(object sender, EventArgs e)
        {
            MediaControl.IncreaseVolume();
        }

        private void BTN_DecreaseVolume_Click(object sender, EventArgs e)
        {
            MediaControl.DecreaseVolume();
        }

        private void BTN_Previous_Click(object sender, EventArgs e)
        {
            MediaControl.PreviousTrack();
        }

        private void BTN_Next_Click(object sender, EventArgs e)
        {
            MediaControl.NextTrack();
        }

        private void BTN_PlayPause_Click(object sender, EventArgs e)
        {
            if (MediaControl.IsPlaying)
            { MediaControl.Pause(); }
            else
            { MediaControl.Play(); }
        }

        private void BTN_Settings_Click(object sender, EventArgs e)
        {
            new SettingsForm();
        }

        private void BTN_Shuffle_Click(object sender, EventArgs e)
        {
            MediaControl.PlayMusic();
        }

        private void BTN_MusicLibrary_Click(object sender, EventArgs e)
        {
            new MusicLibrary();
        }

        private void BTN_AddCommand_Click(object sender, EventArgs e)
        {
            new NewFxCmdForm();
        }

        private void BTN_CmdSettings_Click(object sender, EventArgs e)
        {
            new CommandsListForm();
        }

        private void BTN_Dictate_Click(object sender, EventArgs e)
        {
            new DictationPadForm();
        }

        private void PB_1_DoubleClick(object sender, EventArgs e)
        {
            new TypeInCommand();
        }

        private void CTM_F1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            switch (e.ClickedItem.Text)
            {
                case "Disable All Audio Input":
                    StopAllAudioInput();
                    break;
                case "Type In Commands (Double Click)":
                    new TypeInCommand();
                    break;
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            HideAllButtonsAndPanels();
            if (!KillCalled) { Killapp(); }
        }
        #endregion

        #region Command Handlers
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
        public static List<CalledCommand> LastCommand; //Set in Form2.Start()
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
            if (ops.Contains("|"))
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
            if (vars.Count() > 1)
            {
                return vars[rand.Next(0, vars.Count())];
            }
            else if (vars.Count() == 1)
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
            if (ID == null || ID == "") { Cw("DecreaseCommandMinConfidence> Blank or null id"); return; }
            bool Found = true;

            for (int o = 0; o < OperationalCommands.Count; o++)
            {
                if (ID == OperationalCommands[o].ID)
                {
                    OperationalCommands[o].MinimumConfidence -= 0.1;
                    SaveOnShutDown = true;
                    Found = true;
                    Cw("Decreased minimum confidence for command " + OperationalCommands[o].ID + ": " + OperationalCommands[o].CommandPhrase);
                }
            }

            if (!Found)
            {
                new NB("Could not find the command " + ID + " to decrease its minimum confdence", "Voice Recogniser AI");
                Say("Could not find the command " + ID + " to decrease its minimum confdence");
            }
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
                            Process.Start("explorer.exe", CCmd.URL);
                        }
                        catch (Exception ex)
                        {
                            Say("While attempting to execute the shell command " + PickFirst(CCmd.CommandPhrase) + ". I encountered a problem, " + ex.Message);
                            Ret = false;
                        }
                        break; ;
                    case Cmd.Actions.ListAllSongs:
                        List<string[]> Items = new List<string[]>();
                        for (int f = 0; f < FL.FilesList.Count; f++)
                        {
                            if (FL.FilesList[f].Enabled && FL.IsA(FL.FilesList[f].Extension, Settings.Default.MusicExtensions))
                            {
                                Items.Add(new string[] { FL.FilesList[f].Title, FL.FilesList[f].GetParam(FileListItem.Param.Artist) });
                            }
                        }
                        new ListForm("Songs List", ShowMusicLibrary, new string[] { "Title", "Artist" }, Items);
                        break;
                    case Cmd.Actions.ListAllCommands:
                        List<string[]> Itmes = new List<string[]>();
                        for (int f = 0; f < OperationalCommands.Count; f++)
                        {
                            if (OperationalCommands[f].CommandEnabled)
                            {
                                foreach (string cmdp in OperationalCommands[f].CommandPhrase.Split(new string[] { "|" }, StringSplitOptions.RemoveEmptyEntries))
                                {
                                    Itmes.Add(new string[] { cmdp, OperationalCommands[f].ID });
                                }
                            }
                        }
                        new ListForm("All Operational Commands", ShowOperationalCommands, new string[] { "Command Phrase", "Command ID" }, Itmes);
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
                        if (CCmd.URL != "") { psi.WorkingDirectory = CCmd.URL; }
                        psi.FileName = "cmd.exe";
                        psi.UseShellExecute = true;
                        psi.CreateNoWindow = false;

                        Process.Start(psi);
                        break;
                    case Cmd.Actions.FullAudioInputDisable:
                        Form2.StopAllAudioInput();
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
                        foreach (string dir in dirs)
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
                        if (CCmd.Param1 != "")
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
                        FL.UpdateAll();
                        Form2.UpdateVoiceCommands(false);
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
                        IncreaseCommandMinConfidence(LastCommand[LatestCommandIndexer - 1].Post_CommandID);
                        break;
                    case Cmd.Actions.Stop:
                        //CloseThreads = true;
                        DoingCmd = null;
                        DoingString = "";

                        for (int t = 0; t < LastCommand.Count - 1; t++)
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
                            @"C:\Users\Public\Public Documents",
                            Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\OneDrive",
                            Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory)
                        };
                        Settings.Default.MusicLibrary = new System.Collections.Specialized.StringCollection
                        {
                            Environment.GetFolderPath(Environment.SpecialFolder.MyMusic),
                            @"C:\Users\Public\Public Music"
                        };
                        Settings.Default.VideoLibrary = new System.Collections.Specialized.StringCollection
                        {
                            Environment.GetFolderPath(Environment.SpecialFolder.Personal) + @"\Videos",
                            @"C:\Users\Public\Public Videos"
                        };
                        FL.UpdateAll();
                        Settings.Default.Save();
                        FL.Save();
                        break;
                    case Cmd.Actions.UpdateLibaries:
                        FL.UpdateAll();
                        break;
                    case Cmd.Actions.ResetDocumentsLibrary:
                        Settings.Default.DocumentsLibrary = new System.Collections.Specialized.StringCollection
                        {
                            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                            @"C:\Users\Public\Public Documents",
                            Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\OneDrive",
                            Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory)
                        };
                        FL.UpdateAll();
                        break;
                    case Cmd.Actions.ResetMusicLibrary:
                        Settings.Default.MusicLibrary = new System.Collections.Specialized.StringCollection
                        {
                            Environment.GetFolderPath(Environment.SpecialFolder.MyMusic),
                            @"C:\Users\Public\Public Music"
                        };
                        FL.UpdateAll();
                        break;
                    case Cmd.Actions.ResetVideosLibrary:
                        Settings.Default.VideoLibrary = new System.Collections.Specialized.StringCollection
                        {
                            Environment.GetFolderPath(Environment.SpecialFolder.Personal) + @"\Videos",
                            @"C:\Users\Public\Public Videos"
                        };
                        FL.UpdateAll();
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
                        if (CCmd.Param1 != "")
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
                        if (CCmd.Param1 != "")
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
                            if (CCmd.Param1 != "")
                            {
                                Process.Start(CCmd.URL, CCmd.Param1);
                            }
                            else
                            {
                                Process.Start(CCmd.URL);
                            }
                        }
                        catch (Exception ex)
                        {
                            Say("While attempting to execute the shell command " + PickFirst(CCmd.CommandPhrase) + ". I encountered a problem, " + ex.Message);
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
                        while (!CloseThreads)
                        {
                            Thread.Sleep(200);
                        }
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
                new ExHandle(ex, "There was a failure exeucuting the command, " + AudioIn + ". " + ex.Message + ", the Command ID is " + CCmd.ID);
            }


            return Ret;
        }
        #endregion

        private void BackGroundVc_SpeechRecognized(object sender, SpeechRecognizedEventArgs e)
        {
            Cw("BackgroundVc> " + e.Result.Text);
            if (e.Result.Confidence < 0.87)
            {
                Cw(e.Result.Text + " [Confidence Low: " + e.Result.Confidence + "]");
                FailedRecognition += 1;
            }
            else
            {
                switch (e.Result.Text)
                {
                    case "Mute":
                        MediaControl.Mute();
                        break;
                    case "Unmute":
                        MediaControl.UnMute();
                        break;
                    case "Next song":
                    case "Next track":
                        MediaControl.NextTrack();
                        break;
                    case "Previous song":
                    case "Previous track":
                        MediaControl.PreviousTrack();
                        break;
                    case "Play Music":
                    case "Play Audio":
                    case "Play Track":
                    case "Resume Music":
                    case "Resume Audio":
                    case "Resume Track":
                    case "Play Video":
                    case "Play Clip":
                    case "Resume Video":
                    case "Resume Clip":
                    case "Play Movie":
                    case "Resume Movie":
                        MediaControl.Play();
                        break;
                    case "Pause Music":
                    case "Pause Audio":
                    case "Pause Track":
                    case "Pause Video":
                    case "Pause Clip":
                    case "Pause Movie":
                        MediaControl.Pause();
                        break;
                    default:
                        //"Wake up"
                        if (e.Result.Text == Settings.Default.MyName || e.Result.Text == "Come back online" || e.Result.Text == "Im back" || e.Result.Text == "Wake up")
                        {
                            Listen();
                            switch (rand.Next(1, 10))
                            {
                                case 1:
                                    Say("Hello " + Settings.Default.UsersStatus);
                                    break;
                                case 2:
                                    Say(ToD);
                                    break;
                                case 3:
                                    Say("Im Awake");
                                    break;
                                case 4:
                                    Say(Settings.Default.UsersStatus);
                                    break;
                                case 5:
                                    Say(Settings.Default.MyName + " at your service");
                                    break;
                                case 6:
                                    Say("How may I assist you");
                                    break;
                                default:
                                    Say(ToD + " " + Settings.Default.UsersName);
                                    break;
                            }
                        }
                        else
                        {
                            Say("unrecognised background command, " + e.Result.Text);
                        }
                        break;
                }
            }
        }


        #endregion
        //The class continues in the commandhandlers.cs file
    }
}
