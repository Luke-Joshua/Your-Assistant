using System;
using System.Collections.Generic;
using System.Windows.Input;
using System.Data;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Speech.Recognition;
using System.Speech.Synthesis;
using Your_AI.Properties;

namespace Your_AI
{
    public partial class Form1 : Form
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
        public static int FadeOutButtons;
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
        /*public static bool FX_Hide;
        public static bool FX_Hide;
        public static bool FX_Hide;*/

        public static List<Form> ShowForms;
        #endregion

        AudioSignalProblem LastAudioSignalProblem;
        int ASPCount = 0;
        public static bool SaveOnShutDown = false;
        public static bool SaveFileListOnShutDown = false;
        public static string LastSaid = "";
        public static string SecondLastAudioInput;
        public static bool TooQuietAsked = false;
        static int WasVolume = 100;

        static MediaControl Media;
        public static FileList FL;
        public static Random rand = new Random();
        public static List<NBI> Notifications = new List<NBI>();
        public static string ToD { get { if (DateTime.Now.Hour < 12) { return "morning"; } else if (DateTime.Now.Hour < 18) { return "afternoon"; } else if (DateTime.Now.Hour > 18) { return "evening"; } else { return "hello"; } } }
        public static string UsersGender { get { if (Settings.Default.UserIsMale) { return "Male"; } else { return "Female"; } } }
        public static string SoM { get { if (Settings.Default.UserIsMale) { return "Sir"; } else { return "Ma'am"; } } }
        public static Color ToggleBackColor { get { if (MouseHoveringOverToggle) { return Color.FromArgb(80, 80, 80); } else { return Color.FromArgb(64, 64, 64); } } }
        public static Image PlayIcon { get { if (MediaControl.IsPlaying) { return Resources.icons8_pause_100; } else { return Resources.icons8_play_100; } } }
        public static Image MuteIcon { get { if (MediaControl.Muted) { return Resources.icons8_mute_100; } else { return  Resources.icons8_audio_100; } } }
        public static Color RandomColor { get { return Color.FromArgb(rand.Next(20, 240), rand.Next(20, 240), rand.Next(20, 240)); } }

        public Form1()
        {
            KillCalled = false;
            new Thread(Start).Start();
            new Thread(LoadClassesAndUpdateThread).Start();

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
            PB_1.ForeColor = Color.Turquoise;
            PB_1.CoreBrushAngle = 270;

            Media = new MediaControl();

            ImLoaded = true;
            UpdatingCommands = true;
            this.Show();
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

                    foreach (System.Speech.Synthesis.InstalledVoice v in Form1.Voice.GetInstalledVoices())
                    {
                        if (Settings.Default.VoiceName == v.VoiceInfo.Name)
                        {
                            try { Voice.SelectVoice(Settings.Default.VoiceName); }
                            catch (Exception ex) { new ExHandle(ex, "I failed to set the voice synthesizer " + Settings.Default.VoiceName); }
                        }
                    }
                }
                catch (Exception ex)  { new ExHandle(ex, "Failure while setting up voice synthesizer, ", false, true); }
                try
                {
                    BackGroundVc.SetInputToDefaultAudioDevice();
                    BackGroundVc.LoadGrammarAsync(new Grammar(new GrammarBuilder(new Choices(
                        Settings.Default.MyName, "Come back online", "Im back", "Wake up",
                        "Mute", "Unmute",
                        "Play Music", "Play Audio", "Play Track", "Resume Music", "Resume Audio", "Resume Track", "Play Video", "Play Clip", "Resume Video", "Resume Clip", "Play Movie", "Resume Movie",
                        "Pause Music", "Pause Audio", "Pause Track", "Pause Video", "Pause Clip", "Pause Movie", 
                        "Next song", "Next track", 
                        "Previous song", "Previous track"))));
                    BackGroundVc.SpeechRecognized += new EventHandler<SpeechRecognizedEventArgs>(BackGroundVc_SpeechRecognized);
                }
                catch (Exception ex)  { new ExHandle(ex, "I failed to load my background voice commands, " + ex.Message + ".I cannot function and will shutdown", false, false); Sayr("I failed to load my background voice commands, " + ex.Message + ". I cannot function and will shutdown."); Killapp(); }

                try
                {
                    //Wait For FileList
                    Wait:

                    if(!FileList.Loaded)
                    { Cw("Waiting For filelist"); Thread.Sleep(50); goto Wait; }

                    UpdateVoiceCommands(true);

                    MainVc.SetInputToDefaultAudioDevice();                    
                    MainVc.SpeechRecognized += new EventHandler<SpeechRecognizedEventArgs>(MainVc_SpeechRecognized);
                    MainVc.AudioSignalProblemOccurred += new EventHandler<AudioSignalProblemOccurredEventArgs>(MainVc_AudioSignalProblem);
                    MainVc.AudioLevelUpdated += new EventHandler<AudioLevelUpdatedEventArgs>(MainVc_AudioLevelUpdate);
                    MainVc.SpeechRecognitionRejected += new EventHandler<SpeechRecognitionRejectedEventArgs>(MainVc_SpeechRecognitionRejected);
                                        
                }
                catch (Exception ex)  { new ExHandle(ex); Sayr("I failed to load my main voice commands, " + ex.Message + ". I cannot function and will shutdown."); Killapp(); }
            }
            catch (Exception ex) 
            { new ExHandle(ex); Sayr("I had an unexpected error when i was loading my voice recogniseres and must shutdown, " + ex.Message); Killapp(); }

            #region Set settings if null or defaults
            if (Settings.Default.UsersName == "____!____") { Settings.Default.UsersName = Environment.UserName; }

            if (Settings.Default.MusicLibrary == null)
            {
                Settings.Default.MusicLibrary = new System.Collections.Specialized.StringCollection
                {
                    Environment.GetFolderPath(Environment.SpecialFolder.MyMusic),
                    Environment.GetFolderPath(Environment.SpecialFolder.CommonMusic)
                };
                SaveOnShutDown = true;
            }

            if (Settings.Default.VideoLibrary == null)
            {
                Settings.Default.VideoLibrary = new System.Collections.Specialized.StringCollection
                {
                    Environment.GetFolderPath(Environment.SpecialFolder.MyMusic),
                    Environment.GetFolderPath(Environment.SpecialFolder.CommonMusic)
                };
                SaveOnShutDown = true;
            }

            if (Settings.Default.DocumentsLibrary == null)
            {
                Settings.Default.DocumentsLibrary = new System.Collections.Specialized.StringCollection
                {
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    Environment.GetFolderPath(Environment.SpecialFolder.CommonDocuments),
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
            if (OperationalCommands!=null) { Cmd.SaveDatabase(); }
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

            if (OperationalCommands == null||OperationalCommands.Count == 0)
            {
                new LogEvent(LogEventTypes.UnexpectedProblem, "After loading the the commands database, Operational commands was blank");
                CreateOperationalCommandsList();
            }

            UpdatePercentage = 45;

            bool WasListening = false;
            if(Listening) { StopListening(); WasListening = true; }
            UpdatingCommands = true;
            
            MainChoices = Cmd.LoadListToChoices(OperationalCommands);

            Cw(OperationalCommands.Count + " Commands loaded to voice recogniser choices");

            UpdatePercentage = 89;

            if (GramarLoaded) { MainVc.UnloadAllGrammars(); Cw("Unloading Gramar"); }
            MainVc.LoadGrammar(new Grammar(new GrammarBuilder(MainChoices)));
            GramarLoaded = true;
            UpdatePercentage = 96;
                        
            if (WasListening) { Listen(); }
            
            UpdatingCommands = false;
            UpdatePercentage = 100;
        }

        public static void Killapp()
        {
            KillCalled = true;
            StopListening();
            BackGroundVc.RecognizeAsyncStop();

            Settings.Default.Save();

            if (SaveOnShutDown)
            { SaveAll(); }
            if (SaveFileListOnShutDown)
            { FileList.Save(); }

            Environment.ExitCode = 0;
            Environment.Exit(0);
            Application.Exit();
        }

        public static void SaveAll()
        {
            Cmd.SaveDatabase();
            SaveOnShutDown = false;

            if (DictationPadForm.ReplaceStrings != null)
            {
                DictationPadForm.SaveReplaceNames();
            }
        }

        void Welcome()
        {
            MainVc.RecognizeAsync(RecognizeMode.Multiple);
            Listening = true;
            Say(Settings.Default.Startup_Voice);
            UpdatingCommands = false;
        }
        #endregion

        #region Threads
        void CheckKeyboardKeys()
        {
            while (!KillCalled)
            {
                if(MediaControl.IsPlaying || MediaControl.PlayCalled)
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
                    else if ((Keyboard.GetKeyStates(Key.LeftCtrl) & KeyStates.Down) > 0 && (Keyboard.GetKeyStates(Key.LeftAlt) & KeyStates.Down) > 0 && (Keyboard.GetKeyStates(Key.RightAlt) & KeyStates.Down) > 0)
                    {
                        FX_ComeForward = true;
                        FX_ShowTypeInCommands = true;
                        Thread.Sleep(700);
                    }
                    else if (((Keyboard.GetKeyStates(Key.LeftCtrl) & KeyStates.Down) > 0 || (Keyboard.GetKeyStates(Key.RightCtrl) & KeyStates.Down) > 0) && ((Keyboard.GetKeyStates(Key.LeftShift) & KeyStates.Down) > 0 || (Keyboard.GetKeyStates(Key.RightShift) & KeyStates.Down) > 0) && (Keyboard.GetKeyStates(Key.C) & KeyStates.Down) > 0)
                    {
                        ReadFromClipBoard();
                    }
                    else if (((Keyboard.GetKeyStates(Key.LeftCtrl) & KeyStates.Down) > 0 || (Keyboard.GetKeyStates(Key.RightCtrl) & KeyStates.Down) > 0) && ((Keyboard.GetKeyStates(Key.LeftShift) & KeyStates.Down) > 0 || (Keyboard.GetKeyStates(Key.RightShift) & KeyStates.Down) > 0) && ((Keyboard.GetKeyStates(Key.LeftAlt) & KeyStates.Down) > 0 || (Keyboard.GetKeyStates(Key.RightAlt) & KeyStates.Down) > 0))
                    {
                        Voice.SpeakAsyncCancelAll();
                    }
                }
                catch(Exception ex)
                {
                    new ExHandle(true, ex);
                }
            }
            Form1.Cw("Keyboard thread has ended");
        }
        void LoadClassesAndUpdateThread()
        {
            /***Set classes here***/
            FL = new FileList();
                
            Thread k1 = new Thread(CheckKeyboardKeys);
            CheckForIllegalCrossThreadCalls = false;
            k1.SetApartmentState(ApartmentState.STA);
            k1.Start();
            
            //Updating commands is in Form1
            PromptUpdateCommands = true;
            //KillCalled is in Form1
            ShowForms = new List<Form>();

        FormCheck:
            if (!ImLoaded) { Thread.Sleep(50); goto FormCheck; }
            timer1.Start();


            Thread.Sleep(20000);
            int reca = 3;

            int x = 0;

            while (!KillCalled) {
                if (x >= 8000)
                { x = 0; }
                else
                { x++; }

                if (x == 4000 || FileList.SuspectedDuplication)
                {
                    FileList.FilesList = FileList.CheckForFileDuplications(FileList.FilesList);
                }

                if (reca > 5)
                {
                    reca = 0;
                    FileList.UpdateAllAsync();
                } else if (x == 0) { reca++; }

                if ((x == 30000||x == 60000)&& SaveOnShutDown)
                { new Thread(SaveAll).Start(); }

                if (x==50000&& SaveFileListOnShutDown)
                { new Thread(FileList.Save).Start(); }

                Thread.Sleep(100);
            }
        }
        private void Timer_Forms_Tick(object sender, EventArgs e)
        {
            #region ButtonVisibility
            if (FadeOutButtons == 0)
            {
                HideAllButtonsAndPanels();
            }
            else
            {
                FadeOutButtons--;
            }     
            #endregion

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

            #region Functions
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
            if(PB_1.Text != Settings.Default.MyName)
            { PB_1.Text = Settings.Default.MyName; }
            
            string dis;
            
            for(int c = 0; c < ShowForms.Count; c++)
            {
                ShowForms[c].Show();
                ShowForms.RemoveAt(c);
            }

            #region Status's
            if (CurrentlyTalking)
            {
                if(PB_1.Font!=new Font("Segoe UI", 17))
                { PB_1.Font = new Font("Segoe UI", 17); }                
            }
            else
            {
                if (PB_1.Font != new Font("Segoe UI", 15))
                { PB_1.Font = new Font("Segoe UI", 15); }
            }
            
            if (Listening)
            {                
                if (MouseHoveringOverToggle)
                {
                    if (Listening)
                    {
                        if(PB_1.TextBottom != "Stop Listening?")
                        { PB_1.TextBottom = "Stop Listening?";}                        
                    }
                    else
                    {
                        if(PB_1.TextBottom != "Start Listening?")
                        { PB_1.TextBottom = "Start Listening?"; }                        
                    }
                }
                else
                {
                    if(PB_1.TextBottom != "Listening")
                    { PB_1.TextBottom = "Listening"; }                    
                }

                if(PB_1.ProgressColor1!=Color.LightGreen)
                {
                    PB_1.ProgressColor1 = Color.LimeGreen;
                    PB_1.ProgressColor2 = Color.LimeGreen;
                }
                
                if(PB_1.StartAngle != (int)(270 + ((100 - AudioLevel) * 1.8)))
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
                if(PB_1.TextBottom != "Muted")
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
                        if(PB_1.TextBottom != "Stop Listening?")
                        { PB_1.TextBottom = "Stop Listening?"; }                        
                    }
                    else
                    {
                        if(PB_1.TextBottom != "Start Listening?")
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

                if(PB_1.ProgressColor1!= Color.Red)
                {
                    PB_1.ProgressColor1 = Color.Red;
                    PB_1.ProgressColor2 = Color.Red;
                    PB_1.Value = 100;
                }                
            }

            if (BTN_Mute.BackgroundImage != MuteIcon)
            {
                BTN_Mute.BackgroundImage = MuteIcon;
            }

            if (PlayIcon != BTN_PlayPause.BackgroundImage)
            { BTN_PlayPause.BackgroundImage = PlayIcon; }
            #endregion
            //Continue load reduction from here
            #region Current song title
            if (SetCurrentSongTitleURL != MediaControl.Player.URL)
            {
                
                SetCurrentSongTitleURL = MediaControl.Player.URL;
                TB_SongName.Text = MediaControl.CurrentSongTitle;
                TB_SongArtist.Text = MediaControl.CurrentSongArtist;

                if (MediaControl.CurrentSongArt != null)
                { BTN_MusicLibrary.BackgroundImage = MediaControl.CurrentSongArt; }
                else
                { BTN_MusicLibrary.BackgroundImage = Resources.Play_List; }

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

            
            #endregion

            #region Last Audio Input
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
            
            if (SuccessfullRecognition != 0)
            { SuccessfullRecognition -= 1; PB_1.CoreColor2 = Color.Green; }
            else if (FailedRecognition != 0)
            { FailedRecognition -= 1; PB_1.CoreColor2 = Color.DarkRed; }
            else
            { PB_1.CoreColor2 = ToggleBackColor; }

            if (Threads != 0)
            { PB_1.CoreColor1 = ThinkColours[rand.Next(0, 18)]; }
            else
            { PB_1.CoreColor1 = ToggleBackColor; }
            #endregion

            #region Skip at marker && Continue Playing
            if (MediaControl.IsPlaying && MediaControl.Player.Ctlcontrols.currentPosition >= MediaControl.SkipAtMarker && MediaControl.SkipAtMarker != 0)
            {
                FX_NextTrack = true;
            }
            if(MediaControl.IsPlaying)
            {
                if (MediaControl.Player.Ctlcontrols.currentPosition == MediaControl.Player.currentMedia.duration)
                {
                    Cw("Skipping one second ahead");
                    MediaControl.NextTrack();
                }
            }
            
            #endregion
                        
            if ((int)((double)Settings.Default.SleepTimeOut_Seconds / 0.7) == SleepCountUp)
            {
                Cw("Sleep time reached");
                StopListening();
            }

            SleepCountUp++;
            if (KillCalled) { this.Hide(); this.Close(); }
        }

        public static Color[] ThinkColours =
        { Color.PeachPuff, Color.OrangeRed, Color.Magenta, Color.Purple, Color.PaleTurquoise, Color.DarkTurquoise, Color.Lime, Color.Gold,
            Color.GreenYellow, Color.Honeydew, Color.RoyalBlue, Color.MistyRose, Color.Moccasin, Color.Navy, Color.NavajoWhite, Color.Teal,
        Color.MediumSeaGreen, Color.MediumVioletRed};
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
                if(BackGroundVc.AudioState != AudioState.Stopped)
                {
                    BackGroundVc.RecognizeAsyncCancel();
                }
                if(MainVc.AudioState != AudioState.Stopped)
                {
                    MainVc.RecognizeAsyncCancel();
                }
                Listening = false;
                AudioInDisabled = true;
            }
            catch(Exception ex) { new ExHandle(ex, "Failed to stop all audio inputs, "); }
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
            Cw("\nSayr> " + words + "\n");
            Voice.Speak(words);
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
                Form1.Say(DictationPadForm.AutoCorrect(Convert.ToString(iData.GetData(DataFormats.UnicodeText))));
                new NB("Reading out text from the clip board. Press Ctrl + Alt + Shift to stop talking.", "Reading out text");
                Thread.Sleep(700);
            }
            else if (iData.GetDataPresent(DataFormats.Text))
            {
                Form1.Say(DictationPadForm.AutoCorrect(Convert.ToString(iData.GetData(DataFormats.Text))));
                new NB("Reading out text from the clip board. Press Ctrl + Alt + Shift to stop talking.", "Reading out text");
                Thread.Sleep(700);
            }
            else
            {
                string data = Convert.ToString(iData.GetData(iData.GetType()));
                Form1.Cw("Clipboard type is : " + Convert.ToString(iData.GetType()) + ". \nThe converted data: " + data);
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
                MediaControl.SetVolume((int)((double)VoiceVolume * 0.7));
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

        private void PB_1_MouseEnter(object sender, EventArgs e)
        {
            MouseHoveringOverToggle = true;
            if(FadeOutButtons == 0) { ShowAllButtonsAndHidePanels(); }
            FadeOutButtons = Settings.Default.NB_FloatTime;
            

            if (SuccessfullRecognition != 0)
            { SuccessfullRecognition -= 1; PB_1.CoreColor2 = Color.Green; }
            else if (FailedRecognition != 0)
            { FailedRecognition -= 1; PB_1.CoreColor2 = Color.DarkRed; }
            else
            { PB_1.CoreColor2 = ToggleBackColor; }

            if (Threads != 0)
            { PB_1.CoreColor1 = ThinkColours[rand.Next(0, 18)]; }
            else
            { PB_1.CoreColor1 = ToggleBackColor; }
        }

        private void PB_1_MouseLeave(object sender, EventArgs e)
        {
            MouseHoveringOverToggle = false;

            if (SuccessfullRecognition != 0)
            { SuccessfullRecognition -= 1; PB_1.CoreColor2 = Color.Green; }
            else if (FailedRecognition != 0)
            { FailedRecognition -= 1; PB_1.CoreColor2 = Color.DarkRed; }
            else
            { PB_1.CoreColor2 = ToggleBackColor; }

            if (Threads != 0)
            { PB_1.CoreColor1 = ThinkColours[rand.Next(0, 18)]; }
            else
            { PB_1.CoreColor1 = ToggleBackColor; }
        }

        void HideAllButtonsAndPanels()
        {
            P_Music.Visible = false;
            P_Settings.Visible = false;
            P_Tools.Visible = false;

            PB_Button_Tools.Visible = false;
            PB_Button_Settings.Visible = false;
            PB_Button_Minimize.Visible = false;
            PB_Button_Close.Visible = false;

            ClearSectors();
        }

        void PortionSectorsAndInvalidate()
        {
            for (int i = 0; i < PB_1.Sections.Count; i++)
            {
                PB_1.Sections[i].StartAngle = (double)((double)360 / (double)PB_1.Sections.Count) * (double)i;
                PB_1.Sections[i].SweepAngle = (double)360 / (double)PB_1.Sections.Count;
                PB_1.Sections[i].BrushAngle = (float)PB_1.Sections[i].StartAngle - 90;
                PB_1.Sections[i].Color1 = RandomColor;
                PB_1.Sections[i].Color2 = Settings.Default.BackColor;
            }
            PB_1.Invalidate();
        }

        Bitmap Render(Image img)
        {
            Bitmap ret = new Bitmap(img, 32, 32);

            for(int y = 0; y < ret.Height; y++)
            {
                for(int x = 0; x < ret.Width; x++)
                {
                    Color cur = ret.GetPixel(x, y);
                    if(cur.R == 0 && cur.G == 0 && cur.B == 0 && cur.A > 0)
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
            if(PB_1.Sections.Count>0)
            { PB_1.Sections.Clear(); }
            PB_1.Invalidate();
        }

        void ShowMainSectors()
        {
            ClearSectors();

            CircleSections s = new CircleSections()
            {
                Text = "",
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(Resources.Settings),
                ClickHandler = new EventHandler(PB_Sector_SettingsClick)
            };
            PB_1.Sections.Add(s);

            s = new CircleSections()
            {
                Text = "",
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(Resources.icons8_add_to_database_48),
                ClickHandler = new EventHandler(BTN_AddCommand_Click)
            };
            PB_1.Sections.Add(s);

            s = new CircleSections()
            {
                Text = "",
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(Resources.icons8_database_administrator_48),
                ClickHandler = new EventHandler(BTN_CmdSettings_Click)
            };
            PB_1.Sections.Add(s);

            s = new CircleSections()
            {
                Text = "",
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(global::Your_AI.Properties.Resources.icons8_audio_100),
                ClickHandler = new EventHandler(PB_Sector_Music)
            };
            PB_1.Sections.Add(s);

            s = new CircleSections()
            {
                Text = "",
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(Resources.Dictation),
                ClickHandler = new EventHandler(BTN_Dictate_Click)
            };
            PB_1.Sections.Add(s);

            s = new CircleSections()
            {
                Text = "",
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(Resources.icons8_minimize_window_48),
                ClickHandler = new EventHandler(PB_Button_Minimize_Click)
            };
            PB_1.Sections.Add(s);

            s = new CircleSections()
            {
                Text = "",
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
                Text = "",
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(Resources.Settings),
                ClickHandler = new EventHandler(BTN_Settings_Click)
            };
            PB_1.Sections.Add(s);

            s = new CircleSections()
            {
                Text = "",
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(Resources.icons8_database_administrator_48),
                ClickHandler = new EventHandler(BTN_CmdSettings_Click)
            };
            PB_1.Sections.Add(s);

            s = new CircleSections()
            {
                Text = "",
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(Resources.icons8_add_to_database_48),
                ClickHandler = new EventHandler(BTN_AddCommand_Click)
            };
            PB_1.Sections.Add(s);

            PortionSectorsAndInvalidate();
        }

        private void PB_Sector_Music(object sender, EventArgs e)
        {
            ClearSectors();

            CircleSections s = new CircleSections()
            {
                Text = "",
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(Resources.DeAlfa_MoreVol_100),
                ClickHandler = new EventHandler(BTN_IncreaseVolume_Click)
            };
            PB_1.Sections.Add(s);

            s = new CircleSections()
            {
                Text = "",
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(Resources.DeAlfa_LessVol_100),
                ClickHandler = new EventHandler(BTN_DecreaseVolume_Click)
            };
            PB_1.Sections.Add(s);

            s = new CircleSections()
            {
                Text = "",
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(Resources.icons8_mute_100),
                ClickHandler = new EventHandler(Mute_Click)
            };
            PB_1.Sections.Add(s);

            s = new CircleSections()
            {
                Text = "",
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(Resources.Play_List),
                ClickHandler = new EventHandler(BTN_MusicLibrary_Click)
            };
            PB_1.Sections.Add(s);

            s = new CircleSections()
            {
                Text = "",
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(Resources.DeAlfa_Previous_100),
                ClickHandler = new EventHandler(BTN_Previous_Click)
            };
            PB_1.Sections.Add(s);

            s = new CircleSections()
            {
                Text = "",
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(Resources.icons8_play_100),
                ClickHandler = new EventHandler(BTN_PlayPause_Click)
            };
            PB_1.Sections.Add(s);

            s = new CircleSections()
            {
                Text = "",
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(Resources.DeAlfa_Next_100),
                ClickHandler = new EventHandler(BTN_Next_Click)
            };
            PB_1.Sections.Add(s);

            s = new CircleSections()
            {
                Text = "",
                SweepThickness = Settings.Default.SectorThickness,
                Color1 = Settings.Default.BackColor,
                Color2 = Settings.Default.BackColor,
                Item = Render(Resources.icons8_shuffle_100),
                ClickHandler = new EventHandler(BTN_Shuffle_Click)
            };
            PB_1.Sections.Add(s);

            PortionSectorsAndInvalidate();
        }

        void ShowAllButtonsAndHidePanels()
        {
            P_Settings.Visible = false;
            P_Music.Visible = true;
            P_Tools.Visible = false;

             PB_Button_Tools.Visible = false;
             PB_Button_Settings.Visible = false;
             PB_Button_Minimize.Visible = false;
             PB_Button_Close.Visible = false;

            ShowMainSectors();
        }
        
        private void PB_Button_Tools_Click(object sender, EventArgs e)
        {
            if (P_Tools.Visible)
            {
                HideAllButtonsAndPanels();
            }
            else
            {                
                HideAllButtonsAndPanels();
                P_Tools.Visible = true;
                PB_Button_Tools.Visible = true;
            }
        }

        private void PB_Button_Settings_Click(object sender, EventArgs e)
        {
            if (P_Settings.Visible)
            {
                HideAllButtonsAndPanels();
            }
            else
            {
                HideAllButtonsAndPanels();
                P_Settings.Visible = true;
                PB_Button_Settings.Visible = true;
            }
        }

        private void PB_Button_Minimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
            HideAllButtonsAndPanels();
            FadeOutButtons = 0;
        }

        private void PB_Button_Close_Click(object sender, EventArgs e)
        {
            HideAllButtonsAndPanels();
            this.Hide();
            Killapp();
        }

        private void PB_1_MouseHover(object sender, EventArgs e)
        {
            FadeOutButtons = Settings.Default.NB_FloatTime;
        }

        private void P_Music_MouseHover(object sender, EventArgs e)
        {
            FadeOutButtons = Settings.Default.NB_FloatTime;
            
            if (P_Tools.Visible)
            {
                HideAllButtonsAndPanels();
                P_Music.Visible = true;
            }            
        }
        #endregion

        #region Button Clicks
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
            BTN_PlayPause.BackgroundImage = PlayIcon;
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

        private void PB_1_Click(object sender, EventArgs e)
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

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!KillCalled) { Killapp(); }
        }
        #endregion

        #region Background Recognisers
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


        //The Rest are in the Command Handler File
        #endregion
        //The class continues in the commandhandlers.cs file
    }
}
