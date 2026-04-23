using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Threading;
using Your_AI.Properties;
using System.Speech.Recognition;

namespace Your_AI
{
    public class Cmd
    {
        private string _ID = "";
        public string ID { get { return _ID; }
            set
            {
                string valuex = value;
                CheckPoint:
                bool IsNew = true;
                foreach (string id in AllIDs)
                {
                    if(id == valuex||valuex=="")
                    {
                        IsNew = false;
                    }
                }
                if (IsNew)
                { if (valuex.StartsWith(CommandAuthers.User)) { CustomIdTotal++; } _ID = valuex; }
                else if (!valuex.Contains("-"))
                { valuex = NewUserCommandID(); goto CheckPoint; }
                else
                {
                    valuex = valuex.Split("-".ToCharArray())[0] + "-" + Convert.ToInt32(valuex.Split("-".ToCharArray())[1]) + 1;
                    goto CheckPoint;
                }
            }
        }
        public string CommandPhrase = "";
        public string Action = "";
        public double MinimumConfidence = 0.5;
        public string SuccessResponce = "";
        public string Require = "";
        public string CommandAuther = "";
        public string Tags = "";
        public string URL = "";
        public string Param1 = "";
        public string Param2 = "";
        public bool CommandEnabled = true;
        public string Desciption = "";

        public static List<string> AllIDs = new List<string>();
        public static List<string> AllCommandPhrases = new List<string>();
        public static List<string> CustomVariables = new List<string>();
        public static int CustomIdTotal = 0;
        public static string FileName = "OperationalCommands_1.0";
        public static string Headers = "ID,Command Phrase,Action,Minimum Confidence,Successful Responce,Requie,Command Auther,Tags,URL,Parameter 1,Parameter 2,Command Enabled,Command Description";
        public static string[] LettersOrNumbers = { "a", "b", "c", "d", "e", "f", "g", "h", "i", "j", "k", "l", "m", "n", "o", "p", "q", "r", "s", "t", "u", "v", "w", "x", "y", "z", "1", "2", "3", "4", "5", "6", "7", "8", "9", "0" };

        public static class Actions
        {
            public static string[] RequireCommandLine = new string[] { Shell, ExecuteBat };
            public static string[] RequireURL= new string[] { Shell, ExecuteBat, Play, DeleteFile, CreateFile };
            public static string[] RequireDateLayout = new string[] { TellDate };
            public static string[] RequireSendKeysTable = new string[] { SendKey };
            public static string[] RequireConfirmation = new string[] { ShutDown, LogOff, Restart, ShutDownWhenDoneCopying };
            public static string[] RequireVirtualKeysTable = new string[] { VirtualKey };
            public static string[] RequireDirectory = new string[] { DeleteDirectory, CreateDirectory, OpenFolder };
            public static string[] RequireVariables = new string[] { JustTalk };

            public static string[] RequireSendMessage = new string[] { SendMessage };
            public static string[] RequireCodeBox = new string[] { RunBat, RunPhython, CreateFile };
            public static string[] RequireFunctionSet = new string[] { NewThread };
            public static string[] RequireMiliSecondsAmount = new string[] { Wait };
            public static string[] RequireFromToParams = new string[] { CopyFile, MoveFile };
            public static string[] RequireDictateTextOrFile = new string[] {  };

            public const string JustTalk = "Just Talk";
            public const string KillApp = "Close Me";
            public const string StopListening = "Stop Listening";
            public const string StopTalking = "Stop Talking";
            public const string Shell = "Shell";
            public const string TellTime = "Tell Time";
            public const string TellDate = "Tell Date";
            public const string RepeatLast = "What did you say";
            public const string INeverSaidThat = "I never said that";
            public const string CheckWeather = "Check Weather";
            public const string CheckTomorrowsWeather = "Check Tomorrows Weather";
            public const string SayTemperature = "Say Temperature";
            public const string SendKey = "Press Key (Send Key Method)";
            public const string VirtualKey = "Virtual Key Press (Virtual Key Method)";
            public const string HideMe = "Hide Me";
            public const string SendToBack = "Send Me to Back";
            public const string ComeBack = "Come Back";
            public const string ShowSettings = "Show Settings";
            public const string ShowMusicLibrary = "Bring Up Music Library";
            public const string ShowVideoLibrary = "Bring Up Video Library";
            public const string AddCustomCommand = "Add A Custom Command";
            public const string ShowAllCommands = "Show All Commands";
            public const string ShowEventViewer = "Show Events Viewer";
            public const string Wait = "Wait";
            public const string MinimizeMe = "Minimize Me";
            public const string CreateFile = "Full Audio Input Disable";
            public const string FullAudioInputDisable = "Complete Audio Input Disable";
            public const string MoveFile = "Move File";
            public const string DeleteFile = "Delete File";
            public const string CreateDirectory = "Create Directory";
            public const string DeleteDirectory = "Delete Directory (Will delete all files within it)";
            public const string CopyFile = "Copy File";
            public const string Yes = "Yes";
            public const string No = "No";
            public const string Stop = "Stop";
            public const string Mute = "Mute";
            public const string UpdateCommands = "Update Commands";
            public const string UpdateLibaries = "Update Libaries";
            public const string AddVideoDirectory = "Add video library directory";
            public const string AddMusicDirectory = "Add music library directory";
            public const string WhatsPlaying = "Whats playing";
            public const string PlayMusic = "Play Music";
            public const string PlayMusicSuggestion = "Play a suggested song";
            public const string Play = "Play";
            public const string Pause = "Pause";
            public const string NextTrack = "Next Track";
            public const string PreviousTrack = "Previous Track";
            public const string NewThread = "New Thread";
            public const string CloseThreads = "Close Threads";
            public const string WhatDidYouHear = "What Did You Hear";
            public const string StartWindowsCommandPrompt = "Start Windows Command Prompt";
            public const string DictateFromClipboard = "Read Text From Clipboard";
            public const string ListAllCommands = "List All Commands";
            public const string ListAllSongs = "List All Songs";
            public const string OpenFolder = "OpenFolder";
            public const string ShowEmails = "Show Emails";//From Here
            public const string ShowEmail = "ShowEmail";
            public const string ReadEmails = "Read Email";
            public const string NextEmail = "Next Email";
            public const string PreviousEmail = "Previous Email";
            public const string ShutDown = "Shut Down Computer";
            public const string LogOff = "Log Off User";
            public const string Restart = "Restart Computer";
            public const string RestoreDefaultCommands = "Restore Default Commands";
            public const string NewAlarm = "New Alarm";
            public const string NewAppointment = "New Appointment";
            public const string NewReminder = "New Reminder";
            public const string ExecuteBat = "Run .Bat code";
            public const string CheckEmails = "Check for new emails";
            public const string Test = "Text";
            public const string ShutDownWhenDoneCopying = "Shut Down When Done Copying";
            public const string NotifyMeWhenDoneCopying = "Notify Me When Done Copying";
            public const string MultipleCommands = "Multiple Commands";
            public const string SayWindSpeed = "Say Wind Speed";
            public const string PlayVideo = "Play Video";
            public const string Multiple = "Multiple Commands";
            public const string RunBat = "Run .Bat script(batch script)";
            public const string RunPhython = "Run Phython script";
            public const string SendMessage = "Send Window Msg";
            public const string ResetDocumentsLibrary = "Reset Documents Library";
            public const string ResetMusicLibrary = "Reset Music Library";
            public const string ResetVideosLibrary = "Reset Videos Library";
            public const string ResetAllLibraries = "Reset All Libraries";


            public static string[] AllActions = { JustTalk, KillApp, StopListening, StopTalking, Shell, TellTime, TellDate, RepeatLast, INeverSaidThat, CheckWeather,
                CheckTomorrowsWeather, SayTemperature, SendKey, HideMe, SendToBack, ComeBack, ShowSettings, ShowMusicLibrary, ShowVideoLibrary, ShowEventViewer, ShowEmails, ShowEmail,
                ReadEmails, NextEmail, PreviousEmail, ShutDown, LogOff,
                Restart, Yes, No, Stop, Mute, UpdateCommands, NewAlarm, NewAppointment, NewReminder, WhatsPlaying, ExecuteBat, AddCustomCommand, ShowAllCommands, AddVideoDirectory,
                AddMusicDirectory, CheckEmails, WhatDidYouHear, Play, Pause, NextTrack, PreviousTrack, NewThread, CloseThreads, Test, ShutDownWhenDoneCopying, NotifyMeWhenDoneCopying,
                MultipleCommands, SayWindSpeed, UpdateLibaries, PlayMusic, PlayVideo, PlayMusicSuggestion, MinimizeMe, Multiple, RunBat, RunPhython, ResetDocumentsLibrary,
                ResetMusicLibrary, ResetVideosLibrary, ResetAllLibraries, Wait, FullAudioInputDisable, CreateFile, MoveFile, CopyFile, DeleteFile, CreateDirectory,
                DeleteDirectory, StartWindowsCommandPrompt, DictateFromClipboard, VirtualKey, ListAllCommands, ListAllSongs, OpenFolder };
        }
        public static class CommandAuthers
        {
            public static string Default = "Default";
            public static string User = "User";
            public static string AutoCommandBuilder = "Auto Command Builder";
            public static string Conversational = "Conversational";
            public static string Imported = "Imported";

            public static string[] All = new string[] {Default, User, AutoCommandBuilder, Conversational, Imported};
        }
        public static class Tag
        {
            public static string PromptAutherisation = "PromptAutherisation ";
        }
        public static class Variables
        {
            public static string MyName = "{MyName}";
            public static string UsersName = "{UsersName}";
            public static string UsersStatus = "{UsersTitle}";
            public static string ToD = "{TimeOfDay}";
            public static string SoM = "{SirOrMa'am}";
            public static string UsersGender = "{UsersGender}";
            public static string CurrentTime = "{CurrentTime}";
            public static string WeatherNow = "{WeatherNow}";
            public static string WeatherTomorrow = "{WeatherTomorrow}";
            public static string WeatherTemperature = "{WeatherTemperature}";
            public static string WeatherWindSpeed = "{WeatherWindSpeed}";

            public static List<Vars> ToList()
            {
                var ret = new List<Vars>();
                ret.Add(new Vars(MyName, Settings.Default.MyName, "User defined name that identifies this application"));
                ret.Add(new Vars(UsersName, Settings.Default.UsersName, "The name the user would like to be reffered to as"));
                ret.Add(new Vars(UsersStatus, Settings.Default.UsersStatus, "This is the users title"));
                ret.Add(new Vars(ToD, Form2.ToD, "This is an auto generated string that represents the time of day", CommandAuthers.Default));
                ret.Add(new Vars(SoM, Form2.SoM, "User defined setting regarding what the user would like to be reffed to as.", CommandAuthers.Default));
                ret.Add(new Vars(UsersGender, Form2.UsersGender, "The users prefered gender Identification"));
                ret.Add(new Vars(CurrentTime, DateTime.Now.GetDateTimeFormats('t')[0], "This will automatically display the current time.", CommandAuthers.Default));
                ret.Add(new Vars(WeatherNow, Weather.WeatherNow(), "This will report the forcasted weather for today", CommandAuthers.Default));
                ret.Add(new Vars(WeatherTomorrow, Weather.TomorrowsWeather(), "This will report the forcasted weather for tomorrow.", CommandAuthers.Default));
                ret.Add(new Vars(WeatherTemperature, Weather.TemperatureNow(), "This will report the forecasted temperature for right now", CommandAuthers.Default));
                ret.Add(new Vars(WeatherWindSpeed, Weather.WindSpeedNow(), "This will report the forecasted wind speed for right now.", CommandAuthers.Default));

                return ret;
            } 
        }
        private static string _LE = "";
        public static string LastError
        {
            get { return _LE; }
            set { new LogEvent(LogEventTypes.DatabaseFailure, value); new LogEvent(LogEventTypes.DatabaseLoadingFailure, FileName + "> LastError>" + LastError); _LE = value; }
        }

        public Cmd(string _ID, string _CommandPhase, string _Action, double _MinConfidence, string _SuccessResponces, string _require, string _CmdAuther, string _Tags, string _URL, string _Param1, string _Param2, bool _CmdEnabled, string _Description)
        {
            ID = _ID;
            CommandPhrase = _CommandPhase;
            Action = _Action;
            MinimumConfidence = _MinConfidence;
            SuccessResponce = _SuccessResponces;
            Require = _require;
            CommandAuther = _CmdAuther;
            Tags = _Tags;
            URL = _URL;
            Param1 = _Param1;
            Param2 = _Param2;
            CommandEnabled = _CmdEnabled;
            Desciption = _Description;
        }

        public Cmd()
        {

        }

        public void Check()
        {
            if (CommandPhrase.Contains(Settings.Default.MyName)) { CommandPhrase = CommandPhrase.Replace(Settings.Default.MyName, ""); }
            if (CommandPhrase.Contains(Settings.Default.CommandNodeSeperator)) { CommandPhrase = CommandPhrase.Replace(Settings.Default.CommandNodeSeperator, ""); }
            if (CommandPhrase.Contains(Settings.Default.MCCommandSeperator)) { CommandPhrase = CommandPhrase.Replace(Settings.Default.MCCommandSeperator, ""); }
            if (CommandPhrase.Contains(Settings.Default.MCNodeSeperator)) { CommandPhrase = CommandPhrase.Replace(Settings.Default.MCNodeSeperator, ""); }

            if (Action.Contains(Settings.Default.MyName)) { Action = Action.Replace(Settings.Default.MyName, ""); }
            if (Action.Contains(Settings.Default.CommandNodeSeperator)) { Action = Action.Replace(Settings.Default.CommandNodeSeperator, ""); }
            if (Action.Contains(Settings.Default.MCCommandSeperator)) { Action = Action.Replace(Settings.Default.MCCommandSeperator, ""); }
            if (Action.Contains(Settings.Default.MCNodeSeperator)) { Action = Action.Replace(Settings.Default.MCNodeSeperator, ""); }

            if (SuccessResponce.Contains(Settings.Default.MyName)) { SuccessResponce = SuccessResponce.Replace(Settings.Default.MyName, ""); }
            if (SuccessResponce.Contains(Settings.Default.CommandNodeSeperator)) { SuccessResponce = SuccessResponce.Replace(Settings.Default.CommandNodeSeperator, ""); }
            if (SuccessResponce.Contains(Settings.Default.MCCommandSeperator)) { SuccessResponce = SuccessResponce.Replace(Settings.Default.MCCommandSeperator, ""); }
            if (SuccessResponce.Contains(Settings.Default.MCNodeSeperator)) { SuccessResponce = SuccessResponce.Replace(Settings.Default.MCNodeSeperator, ""); }

            if (CommandAuther.Contains(Settings.Default.MyName)) { CommandAuther = CommandAuther.Replace(Settings.Default.MyName, ""); }
            if (CommandAuther.Contains(Settings.Default.CommandNodeSeperator)) { CommandAuther = CommandAuther.Replace(Settings.Default.CommandNodeSeperator, ""); }
            if (CommandAuther.Contains(Settings.Default.MCCommandSeperator)) { CommandAuther = CommandAuther.Replace(Settings.Default.MCCommandSeperator, ""); }
            if (CommandAuther.Contains(Settings.Default.MCNodeSeperator)) { CommandAuther = CommandAuther.Replace(Settings.Default.MCNodeSeperator, ""); }

            if (Tags.Contains(Settings.Default.MyName)) { Tags = Tags.Replace(Settings.Default.MyName, ""); }
            if (Tags.Contains(Settings.Default.CommandNodeSeperator)) { Tags = Tags.Replace(Settings.Default.CommandNodeSeperator, ""); }
            if (Tags.Contains(Settings.Default.MCCommandSeperator)) { Tags = Tags.Replace(Settings.Default.MCCommandSeperator, ""); }
            if (Tags.Contains(Settings.Default.MCNodeSeperator)) { Tags = Tags.Replace(Settings.Default.MCNodeSeperator, ""); }

            if (URL.Contains(Settings.Default.MyName)) { URL = URL.Replace(Settings.Default.MyName, ""); }
            if (URL.Contains(Settings.Default.CommandNodeSeperator)) { URL = URL.Replace(Settings.Default.CommandNodeSeperator, ""); }
            if (URL.Contains(Settings.Default.MCCommandSeperator)) { URL = URL.Replace(Settings.Default.MCCommandSeperator, ""); }
            if (URL.Contains(Settings.Default.MCNodeSeperator)) { URL = URL.Replace(Settings.Default.MCNodeSeperator, ""); }

            if (Param1.Contains(Settings.Default.MyName)) { Param1 = Param1.Replace(Settings.Default.MyName, ""); }
            if (Param1.Contains(Settings.Default.CommandNodeSeperator)) { Param1 = Param1.Replace(Settings.Default.CommandNodeSeperator, ""); }
            if (Param1.Contains(Settings.Default.MCCommandSeperator)) { Param1 = Param1.Replace(Settings.Default.MCCommandSeperator, ""); }
            if (Param1.Contains(Settings.Default.MCNodeSeperator)) { Param1 = Param1.Replace(Settings.Default.MCNodeSeperator, ""); }

            if (Param2.Contains(Settings.Default.MyName)) { Param2 = Param2.Replace(Settings.Default.MyName, ""); }
            if (Param2.Contains(Settings.Default.CommandNodeSeperator)) { Param2 = Param2.Replace(Settings.Default.CommandNodeSeperator, ""); }
            if (Param2.Contains(Settings.Default.MCCommandSeperator)) { Param2 = Param2.Replace(Settings.Default.MCCommandSeperator, ""); }
            if (Param2.Contains(Settings.Default.MCNodeSeperator)) { Param2 = Param2.Replace(Settings.Default.MCNodeSeperator, ""); }

            if (ID == "")
            {
                if (CommandAuther != "")
                { ID = Cmd.MakeNewId(CommandAuther); }
                else { ID = Cmd.NewUserCommandID(); }

                LastError = "Command ID was blank, I resolved this problem by creating a new command ID.";
            }
            else if (FL.IsAPartOf(ID, AllIDs.ToArray(), false))
            {
                if (CommandAuther != "")
                { ID = Cmd.MakeNewId(CommandAuther); }
                else { ID = Cmd.NewUserCommandID(); }

                LastError = "Command ID was already in use, I resolved this problem by creating a new command ID.";
            }
            else if (!ID.Contains("-"))
            {
                if (CommandAuther != "")
                { ID = Cmd.MakeNewId(CommandAuther); }
                else { ID = Cmd.NewUserCommandID(); }

                LastError = "Command ID did not contain command ID seperator, I resolved this problem by creating a new command ID.";
            }
        }

        public static string RemoveVars(string IKS)
        {
            if (IKS==null) { LastError = "RemoveVars(). Parameter was equal to null."; return null; }
            if (IKS.Contains(Cmd.Variables.MyName))
            { IKS = IKS.Replace(Cmd.Variables.MyName, Settings.Default.MyName); }

            if (IKS.Contains(Cmd.Variables.ToD))
            { IKS = IKS.Replace(Cmd.Variables.ToD, Form2.ToD); }

            if (IKS.Contains(Cmd.Variables.UsersGender))
            { IKS = IKS.Replace(Cmd.Variables.UsersGender, Form2.UsersGender); }

            if (IKS.Contains(Cmd.Variables.UsersName))
            { IKS = IKS.Replace(Cmd.Variables.UsersName, Settings.Default.UsersName); }

            if (IKS.Contains(Cmd.Variables.UsersStatus))
            {
                if (Cmd.Variables.UsersStatus != "") { IKS = IKS.Replace(Cmd.Variables.UsersStatus, Settings.Default.UsersStatus); }
                else { IKS = IKS.Replace(Cmd.Variables.UsersStatus, Form2.SoM); }
            }

            if (IKS.Contains(Cmd.Variables.CurrentTime))
            { IKS = IKS.Replace(Cmd.Variables.CurrentTime, DateTime.Now.GetDateTimeFormats('t')[0]); }

            if (IKS.Contains(Cmd.Variables.SoM))
            { IKS = IKS.Replace(Cmd.Variables.SoM, Form2.SoM); }

            if (IKS.Contains(Cmd.Variables.WeatherNow))
            { IKS = IKS.Replace(Cmd.Variables.WeatherNow, Weather.WeatherNow()); }

            if (IKS.Contains(Cmd.Variables.WeatherTemperature))
            { IKS = IKS.Replace(Cmd.Variables.WeatherTemperature, Weather.TemperatureNow()); }

            if (IKS.Contains(Cmd.Variables.WeatherTomorrow))
            { IKS = IKS.Replace(Cmd.Variables.WeatherTomorrow, Weather.TomorrowsWeather()); }

            if (IKS.Contains(Cmd.Variables.WeatherWindSpeed))
            { IKS = IKS.Replace(Cmd.Variables.WeatherWindSpeed, Weather.WindSpeedNow()); }
            return IKS;
        }

        public static Cmd RemoveVars(Cmd S)
        {
            Cmd Ret;
            Ret = S;
            Ret.RemoveVars();
            return Ret;
        }

        public void RemoveVars()
        {
            CommandPhrase = RemoveVars(CommandPhrase);
            SuccessResponce = RemoveVars(SuccessResponce);
            Require = RemoveVars(Require);
            URL = RemoveVars(URL);
            Param1 = RemoveVars(Param1);
            Param2 = RemoveVars(Param2);
            Desciption = RemoveVars(Desciption);
        }

        public static string[] FromStringToArray(string text)
        {
            if (text == "")
            { LastError = "Cannot convert blank string into command"; return null; }
            else if (text.Contains(Settings.Default.CommandNodeSeperator))
            { LastError = "String does not contain any sub command seperators"; return null; }
            else if (text.Contains(Settings.Default.MyName))
            { LastError = "ilegal occurance of a command seperator"; return null; }
            string[] Ret;

            string[] Splitter = { Settings.Default.CommandNodeSeperator };

            Ret = text.Split(Splitter, StringSplitOptions.None);

            if (Ret.Count() != 13) { LastError = "String does not have enough elements to make a command, string command structure failure"; return null; }
            else if (Ret[0] == "") { LastError = "String command has a blank ID"; return null; }
            else if (Ret[1] == "") { LastError = "String command has a blank command phrase"; return null; }

            return Ret;
        }

        public string ToString(Cmd C)
        {
            if (C == null) { LastError = "Cannot convert a null command to a string"; return null; }
            if (C.CommandPhrase == "") { LastError = "Cannot convert a command to string with no command phrase"; return null; }
            if (C.ID == "") { LastError = "Cannot convert a command to string with no ID"; return null; }

            string ret = C.ID + Settings.Default.CommandNodeSeperator +
                C.CommandPhrase + Settings.Default.CommandNodeSeperator +
                C.Action + Settings.Default.CommandNodeSeperator +
                C.MinimumConfidence + Settings.Default.CommandNodeSeperator +
                C.SuccessResponce + Settings.Default.CommandNodeSeperator +
                C.Require + Settings.Default.CommandNodeSeperator +
                C.CommandAuther + Settings.Default.CommandNodeSeperator +
                C.Tags + Settings.Default.CommandNodeSeperator +
                C.URL + Settings.Default.CommandNodeSeperator +
                C.Param1 + Settings.Default.CommandNodeSeperator +
                C.Param2 + Settings.Default.CommandNodeSeperator +
                C.CommandEnabled + Settings.Default.CommandNodeSeperator +
                C.Desciption + Settings.Default.CommandNodeSeperator;

            return ret;
        }

        public static string[] ToStringArray(Cmd C)
        {
            return new string[]
            {
                C.ID,
                C.CommandPhrase,
                C.Action,
                Convert.ToString(C.MinimumConfidence),
                C.SuccessResponce,
                C.Require,
                C.CommandAuther,
                C.Tags,
                C.URL,
                C.Param1,
                C.Param2,
                Convert.ToString(C.CommandEnabled),
                C.Desciption
            };
        }

        public static Cmd FromStringArray(string[] s)
        {
            if (s == null) { LastError = "Cmd.FromStringArray> Cannot convert a null string to command"; return null; }

            try
            {
                if (s[0] == null || s[0] == "") { LastError = "Cmd.FromStringArray> Command(as a string) has no ID."; return null; }
                if (s[1] == null || s[1] == "") { LastError = "Cmd.FromStringArray> Command(as a string) has no command phrase(s)."; return null; }

                return new Cmd(s[0], s[1], s[2], Convert.ToDouble(s[3]), s[4], s[5], s[6], s[7], s[8], s[9], s[10], Convert.ToBoolean(s[11]), s[12]);
            }
            catch (Exception ex) { new ExHandle(ex); LastError = "Exception thrown: " + ex.Message; }

            return null;
        }

        public string Sub_ToString(Cmd C)
        {
            if (C == null) { LastError = "Cannot convert a null sub command to a string"; return null; }

            string ret = C.ID + Settings.Default.MCNodeSeperator +
                C.CommandPhrase + Settings.Default.MCNodeSeperator +
                C.Action + Settings.Default.MCNodeSeperator +
                C.MinimumConfidence + Settings.Default.MCNodeSeperator +
                C.SuccessResponce + Settings.Default.MCNodeSeperator +
                C.Require + Settings.Default.MCNodeSeperator +
                C.CommandAuther + Settings.Default.MCNodeSeperator +
                C.Tags + Settings.Default.MCNodeSeperator +
                C.URL + Settings.Default.MCNodeSeperator +
                C.Param1 + Settings.Default.MCNodeSeperator +
                C.Param2 + Settings.Default.MCNodeSeperator +
                C.CommandEnabled + Settings.Default.MCNodeSeperator +
                C.Desciption + Settings.Default.MCNodeSeperator;

            return ret;
        }

        public override string ToString()
        {
            return ToString(this);
        }

        public string Sub_ToString()
        {
            return Sub_ToString(this);
        }

        public static bool IsCommandPhraseAlreadyInUse(string prs)
        {
            foreach(string ActiveCommand in AllCommandPhrases)
            {
                if (ActiveCommand.Length == prs.Length)
                {
                    if (ActiveCommand.ToLower() == prs.ToLower())
                    {
                        return true;
                    }
                }                
            }
            return false;
        }

        public static void SaveDatabase()
        {
            if(Settings.Default.SettingsFolder == "")
            {
                Settings.Default.SettingsFolder = Directory.GetCurrentDirectory() + "\\";
                Settings.Default.Save();
            }
            try
            {
                List<string[]> save = new List<string[]>();

                for(int f = 0; f < Form2.OperationalCommands.Count; f++)
                {
                    save.Add(ToStringArray(Form2.OperationalCommands[f]));
                }

                new Csv(Settings.Default.SettingsFolder, FileName, Headers, save);
                /*string sav = FromList(Form2.OperationalCommands);

                try
                {
                    if (Settings.Default.SettingsFolder!= "") { try { Directory.CreateDirectory(Settings.Default.SettingsFolder); } catch (Exception ex) { new ExHandle(ex); } }
                    
                    if (!File.Exists(Settings.Default.SettingsFolder + FileName))
                    { new LogEvent(LogEventTypes.FileCreated, "Commands database was missing so it has now been created. " + Settings.Default.SettingsFolder + FileName); }
                    
                    File.WriteAllText(Settings.Default.SettingsFolder + FileName, sav);
                }
                catch (Exception ex) { new ExHandle(ex, "Could not save commands database", true, true); }*/

            }
            catch (Exception ex)
            {
                new ExHandle(ex, "Failure saving voice commands database", true, true);
                new LogEvent(LogEventTypes.DatabaseSavingFailure, FileName + "> " + ex.Message); 
            }
        }

        public static List<Cmd> LoadCommands(string CsvFile)
        {
            List<Cmd> ret = new List<Cmd>();
            try
            {
                if (!CsvFile.ToLower().EndsWith(".csv"))
                {
                    LastError = "Cmd.LoadCommands> The file is not of a .csv file.";
                }
                else if (File.Exists(CsvFile))
                {
                    List<string[]> Rows = Csv.Load(Path.GetDirectoryName(CsvFile), Path.GetFileNameWithoutExtension(CsvFile), Headers, true);

                    int Errs = 0;
                    int falsesize = 0;

                    if (Rows.Count == 0) { LastError = "Cmd.LoadCommands> There were no commands in the database."; }

                    foreach (string[] r in Rows)
                    {
                        if (r.Length == 13)
                        {
                            Cmd c = FromStringArray(r);
                            c.Check();
                            ret.Add(c);
                        }
                        else
                        {
                            Errs++;
                            falsesize = r.Length;
                        }
                    }
                    if (Errs > 0)
                    {
                        LastError = "Cmd.LoadCommands> " + Errs + " records did not have 13 fields, it had " + falsesize;
                    }
                }
                else
                {
                    LastError = "Cmd.LoadCommands> The file '" + CsvFile + "' does not exist.";
                }

                return ret;
            }
            catch (Exception ex)
            {
                new ExHandle(ex, "Failure loading commands database", true, true);
                new LogEvent(LogEventTypes.DatabaseLoadingFailure, CsvFile + ">" + ex.Message);
                return ret;
            }
        }

        /*public static List<Cmd> LoadCommands(string cURL)
        {
            List<Cmd> retlist = new List<Cmd>();
            try
            {
                if(File.Exists(cURL))
                {
                    Form2.Cw("Loading commands from " + cURL);
                    string raw = File.ReadAllText(cURL);

                    retlist = FromBigString(raw);
                    if (retlist != null)
                    {
                        for (int x = 0; x < retlist.Count; x++)
                        {
                            retlist[x].Check();
                        }
                    }
                    else
                    {

                    }
                }
                else
                {
                    new LogEvent(LogEventTypes.FileMissing, "Cmd.cs>Cmd>LoadCommands(string)> A database does not exist, " + cURL);
                }
            }
            catch (Exception ex)
            {
                new ExHandle(ex, "Failure loading commands database", true, true);
                new LogEvent(LogEventTypes.DatabaseLoadingFailure, FileName + ">" + cURL + ">" + ex.Message);
            }
            return retlist;
        }*/

        public static void DisableCommand(string CommandID)
        {
            for (int j = 0; j < Form2.OperationalCommands.Count; j++)
            {
                if(Form2.OperationalCommands[j].ID == CommandID)
                {
                    Form2.OperationalCommands[j].CommandEnabled = false;
                }
            }
        }

        public static Choices LoadListToChoices(List<Cmd> list)
        {
            Choices Ret = new Choices();
            List<Cmd> ErrorCases = new List<Cmd>(); string ErrReason = "";

            int v = 0, TotalCommands = list.Count;

            
            foreach (Cmd z in list)
            {
                try
                {
                    if(z.CommandPhrase.Contains("\""))
                    { z.CommandPhrase = z.CommandPhrase.Replace("\"", " "); }
                    if (z.CommandPhrase.Contains("'"))
                    { z.CommandPhrase = z.CommandPhrase.Replace("'", " "); }

                    if (IsCommandPhraseAlreadyInUse(z.CommandPhrase))
                    {
                        //Bad
                        Form2.Cw("simple duplicate avoided");
                        ErrorCases.Add(z); ErrReason = "The command phrase was already in use";
                        DisableCommand(z.ID);
                    }
                    else if(z.CommandPhrase == "")
                    {
                        //Bad
                        ErrorCases.Add(z); ErrReason = "The command phrase was blank";
                        DisableCommand(z.ID);
                    }
                    else if (!FL.HasA(z.CommandPhrase.ToLower(), LettersOrNumbers))
                    {
                        //Bad
                        ErrorCases.Add(z); ErrReason = "The command phrase does not contain any words or letters";
                        DisableCommand(z.ID);
                    }
                    else if (z.CommandPhrase.Contains("|"))
                    {
                        string[] Ins = z.CommandPhrase.Split("|".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
                        foreach (string ina in Ins)
                        {
                            if (IsCommandPhraseAlreadyInUse(z.CommandPhrase))
                            {
                                //Bad
                                Form2.Cw("Complex duplicate avoided");
                                ErrorCases.Add(z); ErrReason = "A command phrase was already in use";
                                //Not Disabled as the rest of the command may be good
                            }
                            else
                            { //Good 
                                Ret.Add(RemoveVars(ina)); AllCommandPhrases.Add(ina);
                            }                            
                        }
                    }
                    else
                    {
                        //Good
                        Ret.Add(RemoveVars(z.CommandPhrase)); AllCommandPhrases.Add(z.CommandPhrase);
                    }
                }
                catch (Exception ex)  { new ExHandle(ex, "Failure adding command '" + z.ID + "' \"" + z.CommandPhrase + "\", dew to the exception ", false, false); ErrorCases.Add(z); ErrReason = ex.Message; }

                Form2.UpdatePercentage = 45 + (50 * (v / TotalCommands));
                Form2.UpdateRate++;
                v++;
            }

            if (ErrorCases.Count > 1)
            {
                Form2.Say("Failed to add " + ErrorCases.Count + " commands, " + ErrReason);
                new LogEvent(LogEventTypes.DatabaseConvertionFailure, "Cmd.LoadListToChoices> Failed to add " + ErrorCases.Count + " commands, " + ErrReason);
            }
            else if (ErrorCases.Count == 1)
            {
                Form2.Say("Failed to add the command " + ErrorCases[0].ID + " because of the reason, " + ErrReason);
                new LogEvent(LogEventTypes.DatabaseConvertionFailure, "Cmd.LoadListToChoices> Failed to add the command " + ErrorCases[0].ID + " because of the reason, " + ErrReason);
            }

            return Ret;
        }

        public static Cmd[] DefInternalCommands =
        {
            new Cmd("Default-1", "Hello|Hey|Hello " + Cmd.Variables.MyName + "|Hi|"+Cmd.Variables.MyName, Cmd.Actions.JustTalk, 0.7, "Hello|How are you "+Cmd.Variables.MyName+"|" + Cmd.Variables.ToD + " " + Cmd.Variables.UsersName, "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),
            new Cmd("Default-2", "How are you|How have you been holding up|how are you " + Cmd.Variables.MyName, Cmd.Actions.JustTalk, 0.7, "Good|Good and you|Well thank you and you", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),

            new Cmd("Default-3", "Goodbye " + Cmd.Variables.MyName + "|" +"Close " + Cmd.Variables.MyName + "|" + "Exit " + Cmd.Variables.MyName, Cmd.Actions.KillApp, 0.85, "||Goodbye|Until next time|Bye bye| | ", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),

            new Cmd("Default-4", Cmd.Variables.MyName + "|hey buddy", Cmd.Actions.JustTalk, 0.7, "Yes " + Cmd.Variables.UsersStatus+"|yes "+Cmd.Variables.SoM+"|What may I do for you|How may I assist you", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),

            new Cmd("Default-5", "What is my name|Tell me my name|Do you know my name|Do you know what my name is", Cmd.Actions.JustTalk, 0.7, Cmd.Variables.UsersStatus + " " + Cmd.Variables.UsersName, "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),
            new Cmd("Default-6", "What is your name|Tell me your name|Do you know what your name is", Cmd.Actions.JustTalk, 0.7, Cmd.Variables.MyName, "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),

            new Cmd("Default-7", "Stop Listening|Not talking to you", Cmd.Actions.StopListening, 0.7, "||Just say my name and I will come back online|Call me when you need me|", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),

            new Cmd("Default-8", "Stop talking|Ok I get it|Shut up|I dont want to know|Please shut up|Please be quiet|Silence|Be quiet|Please stop talking", Cmd.Actions.StopTalking, 0.8, "", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),

            new Cmd("Default-9", "Mute", Cmd.Actions.Mute, 0.96, "", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),

            new Cmd("Default-10", "Please repeat what you said|What did you say|Pardon|excuse me|Repeat what you last said|Repeat what you said last|Repeat that", Cmd.Actions.RepeatLast, 0.85, "", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),

            new Cmd("Default-11", "I never said that|I didn't say that|I did not say that|I didn't give you that command|", Cmd.Actions.INeverSaidThat, 0.8, "||Appologies. Correcting speech recognition|sorry. Updating my dataases", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),

            new Cmd("Default-12", "Switch window|Swop window|Show me the other window|show the other window|other window", Cmd.Actions.SendKey, 0.7, "", "", Cmd.CommandAuthers.Default, "", "", "%{TAB}", "", true, "" ),

            new Cmd("Default-13", "Close window|exit window|close this window", Cmd.Actions.SendKey, 0.7, "Exiting window|Closing window|", "", Cmd.CommandAuthers.Default, "", "", "^{F4}", "", true, "" ),

            new Cmd("Default-14", "Hide yourself|Go away|Out of my sight", Cmd.Actions.HideMe, 0.7, "||Appologies", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),

            new Cmd("Default-15", "Out of my way|Send to back|can you go to the back|go to the back", Cmd.Actions.SendToBack, 0.7, "", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),

            new Cmd("Default-16", "Come Back|Show yourself|Why can't I see you|Come forward|Can I see you|May I see you", Cmd.Actions.ComeBack, 0.7, "", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),

            new Cmd("Default-17", "Check for new emails|Do I have any new emails|Update emails|Sync emails|Do send recieve|Send recieve|Send recieve emails|Any new emails|Are there any new emails|Let me check my email", Cmd.Actions.CheckEmails, 0.8, "", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),

            new Cmd("Default-18", "Read Emails|Read Email|What do the emails say|Read the emails to me|Read out the email|Read out the emails|Tell me what the email says|Tell my what the emails say", Cmd.Actions.ReadEmails, 0.8, "", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),

            new Cmd("Default-19", "Next Email|Go to the next email|What about the next email|What does the next email say", Cmd.Actions.NextEmail, 0.7, "", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),

            new Cmd("Default-20", "Previous Email|Go to back to the last email|What about the previous email|What did the last email say", Cmd.Actions.NextEmail, 0.7, "", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),

            new Cmd("Default-21", "Show settings|Show settings form|bring up settings|Change settings", Cmd.Actions.ShowSettings, 0.7, "|||Bringing up settings", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),

            new Cmd("Default-22", "Show emails|Show me the emails|Show email list|Show email form|Bring up my emails", Cmd.Actions.ShowEmails, 0.7, "", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),
            new Cmd("Default-23", "Show email|Show me the email|Show me that email|Show in email form|Bring up the email|Bring up that email", Cmd.Actions.ShowEmail, 0.7, "", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),

            new Cmd("Default-24", "Show music library|What is my music library|Music list|Music collection|Show music collection", Cmd.Actions.ShowMusicLibrary, 0.7, "", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),

            new Cmd("Default-25", "Whats playing|What song is this|What song is playing|What is playing|Which song is this", Cmd.Actions.WhatsPlaying, 0.7, "", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),

            new Cmd("Default-26", "Show video library|What is my video library|videos list|video collection|Show video collection", Cmd.Actions.ShowVideoLibrary, 0.7, "", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),

            new Cmd("Default-27", "Shut down computer|Power off|Shut down|Power off Computer", Cmd.Actions.ShutDown, 0.7, "", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),
            new Cmd("Default-28", "Log off|Log out|Log off computer|Log out Computer|Log out user|Log out the user|Log out the computer|Lock Computer|Lock User|Log out of windows", Cmd.Actions.LogOff, 0.7, "", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),
            new Cmd("Default-29", "Restart Computer|Restart this computer|Restart Windows", Cmd.Actions.Restart, 0.7, "", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),

            new Cmd("Default-30", "Update Commands|Reinstall commands|Reload commands|Update Voice commands", Cmd.Actions.UpdateCommands, 0.7, "", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),
            new Cmd("Default-31", "Restore Default commands|Reset default commands to default|Reset default commands to factory settings", Cmd.Actions.RestoreDefaultCommands, 0.7, "", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),

            new Cmd("Default-32", "Stop|Abort|Cancel", Cmd.Actions.Stop, 0.85, "||Stopping", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),

            new Cmd("Default-33", "Yes|Affirmative|Yebo|Confirmed|Confirm|Approved", Cmd.Actions.Yes, 0.90, "", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),
            new Cmd("Default-34", "No|Negative|Denied|Absolutely not|Not", Cmd.Actions.No, 0.90, "", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),

            new Cmd("Default-35", "Add Custom Command|Create a new custom command|Let me add a custom command|Make a new custom command|Let's make a new custom command", Cmd.Actions.AddCustomCommand, 0.8, "", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),
            new Cmd("Default-36", "Show Custom Commands|Show me the custom commands|Bring up custom commands|Display custom commands|Show custom commands list", Cmd.Actions.ShowAllCommands, 0.8, "", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),

            new Cmd("Default-37", "Change music directory|Change where you look for music|Change where you look for my music|Change music library path|Change music library location|Change music directory|Change music path|Change music location", Cmd.Actions.AddMusicDirectory, 0.8, "", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),
            new Cmd("Default-38", "Change video directory|Change where you look for video|Change where you look for my video|Change video library path|Change video library location|Change video directory|Change video path|Change video location", Cmd.Actions.AddVideoDirectory, 0.8, "", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),

            new Cmd("Default-39", "Calculator|Start calculator|Bring up the calculator|Windows Calculator|Microsoft Calculator", Cmd.Actions.Shell, 0.7, "", "", Cmd.CommandAuthers.Default, "", "C:\\Windows\\System32\\calc.exe", "", "", true, "" ),

            new Cmd("Default-40", "Play Music|Play Audio|Play Track|Resume Music|Resume Audio|Resume Track|Play Video|Play Clip|Resume Video|Resume Clip|Play Movie|Resume Movie", Cmd.Actions.Play, 0.6, "", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),

            new Cmd("Default-41", "Pause Music|Pause Audio|Pause Track|Pause Video|Pause Clip|Pause Movie", Cmd.Actions.Pause, 0.7, "", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),

            new Cmd("Default-42", "Next song|Next Track|Skip song|Skip this song|Skip this track|Skip track", Cmd.Actions.NextTrack, 0.6, "", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),

            new Cmd("Default-43", "Previous song|Previous Track|Go back to the last song|Let me hear the last song", Cmd.Actions.PreviousTrack, 0.6, "", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),

            new Cmd("Default-44", "New Thread|Start thread|Start threads|Create a new thread", Cmd.Actions.NewThread, 0.7, "", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),
            new Cmd("Default-45", "Close the thread|Close Thread|Close the threads|Stop threads|Stop MultiThreading", Cmd.Actions.CloseThreads, 0.7, "", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),
            new Cmd("Default-46", "Test|Wiseman|Delta", Cmd.Actions.Test, 0.7, "", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),

            new Cmd("Default-47", "Tell Time|What time is it|What's the time|What is the current time|Please tell me the time|What's the clock|Check the time", Cmd.Actions.TellTime, 0.7, "", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),
            new Cmd("Default-48", "What day is it|What day of the week is it|Today is?|Which weekday is it|What's the week day|What day of the week is it", Cmd.Actions.TellDate, 0.7, "", "", Cmd.CommandAuthers.Default, "", "", "dddd", "", true, "" ),
            new Cmd("Default-49", "Tell date|What's the date|What's todays date|Please tell me todays date", Cmd.Actions.TellDate, 0.7, "", "", Cmd.CommandAuthers.Default, "", "", "dddd-dd-MMMM-yyyy", "", true, "" ),

            new Cmd("Default-50", "Check Weather|What's the weather like|How's the weather|What's the weather forcast|What's the weather report|Weather report|So how is the weather|Tell me the weather forcast|Weather forcast", Cmd.Actions.CheckWeather, 0.7, "", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),
            new Cmd("Default-51", "What's tomorrows weather like|What's the forcast for tomorrow|Tomorrow's weather forcast|What's tomorrow like|What will tomorrow be like|Tell me what the forcast is for tomorrow|Tell me what the weather forcast is for tomorrow", Cmd.Actions.CheckTomorrowsWeather, 0.7, "", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),
            new Cmd("Default-52", "What's the temperature|What is the current temperature|Tell me what the temperature is|What is the forcasted temperature|What's the temperature outside", Cmd.Actions.SayTemperature, 0.7, "", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),
            new Cmd("Default-53", "How strong is the wind today|What's the wind speed|What's the wind speed|What's the forcasted wind speed|Wind speed|Tell me the wind speed|Tell me the forcasted wind speed", Cmd.Actions.SayWindSpeed, 0.7, "", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),

            new Cmd("Default-54", "Update Libaries|Reload libaries|Refresh Libaries|Update file list|Update documents list", Cmd.Actions.UpdateLibaries, 0.7, "Libaries Updated", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),

            new Cmd("Default-55", "Play Music|I want to listen to music|", Cmd.Actions.JustTalk, 0.7, "What would you like to listen to|Which song do you want to listen to|Please name a song you would like to listen to|What are you in the mood for|Wanna tell me what to play or should I play a random song|Start with a specific one or shuffle all", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),
            new Cmd("Default-56", "Specific one", Cmd.Actions.JustTalk, 0.7, "Please tell me the song title so I can play it|And what might that be|What would you like to listen to", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),
            new Cmd("Default-57", "Im not sure|Any song|Any track|You decide|Im not sure what im in the mood for|I don't know what to play|Can you suggest a song|I can't decide what I want to listen to", Cmd.Actions.PlayMusicSuggestion, 0.7, "", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),
            new Cmd("Default-58", "Shuffle all|Play a random song|Just play music|Just play a song|Just play a track|Random song|Shuffle Library|Shuffle songs", Cmd.Actions.PlayMusic, 0.7, "", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),
            new Cmd("Default-59", "Play video|I want to watch a movie|I want to watch a video|I want to watch a serries|I want to watch an episode|I want to watch a film|I feel like watching a movie|What movies do I have", Cmd.Actions.ShowVideoLibrary, 0.7, "", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),

            new Cmd("Default-60", "Minimize yourself|Minimize your window|Reduce your window|Minimize Me", Cmd.Actions.MinimizeMe, 0.7, "", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),

            new Cmd("Default-61", "Reset Documents Library|Reset the documents library folders|Reset documents library folders", Cmd.Actions.ResetDocumentsLibrary, 0.7, "Documents Library reset, I have rescanned the library from default folder paths.", "", Cmd.CommandAuthers.Default, Cmd.Tag.PromptAutherisation, "", "", "", true, "" ),
            new Cmd("Default-62", "Reset Music Library|Reset the music library folders|Reset music library folders", Cmd.Actions.ResetMusicLibrary, 0.7, "Music Library reset, I have rescanned the library from default folder paths.", "", Cmd.CommandAuthers.Default, Cmd.Tag.PromptAutherisation, "", "", "", true, "" ),
            new Cmd("Default-63", "Reset Videos Library|Reset the videos library folders|Reset videos library folders", Cmd.Actions.ResetVideosLibrary, 0.7, "Video Library reset, I have rescanned the library from default folder paths.", "", Cmd.CommandAuthers.Default, Cmd.Tag.PromptAutherisation, "", "", "", true, "" ),
            new Cmd("Default-64", "Reset all Library|Reset all the library folders|Reset all library folders", Cmd.Actions.ResetVideosLibrary, 0.7, "All Libraries reset, I have rescanned the libraries from default folder paths and saved them.", "", Cmd.CommandAuthers.Default, Cmd.Tag.PromptAutherisation, "", "", "", true, "" ),

            new Cmd("Default-65", "Bring up events logger|Show events viewer|Show events logger|Bring up events viewer", Cmd.Actions.ShowEventViewer, 0.7, "Bringing up my events viwer|Displaying events viewer||", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),

            new Cmd("Default-66", "Full Audio Input Disable|Disable all voice recognisers|Stop listening and stay off|Go offline|Stop Recognising Audio|Stop Listening all|Disable all audio input", Cmd.Actions.FullAudioInputDisable, 0.7, "||Click on my interface to restore my speech recognition", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),

            new Cmd("Default-67", "Bring up a terminal for windows|Start cmd.exe|Start Windows Command Prompt|Start a windows terminal", Cmd.Actions.StartWindowsCommandPrompt, 0.7, "Starting up command prompt|Bringing up windows command prompt|Bringing up command prompt", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),

            new Cmd("Default-68", "Show All Commands|List All Commands|Show Me all your active commands|Show me a list of all your commands|Show all voice commands", Cmd.Actions.ListAllCommands, 0.7, "", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),
            new Cmd("Default-69", "Show All songs|Show me a list of all my songs|List all songs|Show me a list of all my songs", Cmd.Actions.ListAllSongs, 0.7, "", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),

            /*new Cmd("Default-", "KeyPhrase", Cmd.Actions.Blank, 0.7, "SucessResponce", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),
            new Cmd("Default-", "KeyPhrase", Cmd.Actions.Blank, 0.7, "SucessResponce", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),
            new Cmd("Default-", "KeyPhrase", Cmd.Actions.Blank, 0.7, "SucessResponce", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),
            new Cmd("Default-", "KeyPhrase", Cmd.Actions.Blank, 0.7, "SucessResponce", "", Cmd.CommandAuthers.Default, "", "", "", "", true, "" ),*/

        };

        public static List<Cmd> AutoCommandBuilder()
        {
            List<Cmd> retlist = new List<Cmd>();

            try
            {
                int k = 0, cnt = FL.FilesList.Count;
                for (int f = 0; f < FL.FilesList.Count; f++)
                {
                    FileListItem record = FL.FilesList[f];
                    string name = Path.GetFileNameWithoutExtension(record.URL);
                    name = name.Replace("\"", " ");
                    name = name.Replace("'", " ");

                    #region Music
                    if (Settings.Default.ACB_MakePlayMusic)
                    {
                        if (FL.IsA(record.Extension, Settings.Default.MusicExtensions))
                        {
                            if (record.Params.Contains(FileListItem.Param.Title))
                            {
                                string title = record.GetParam(FileListItem.Param.Title);
                                string artist = record.GetParam(FileListItem.Param.Artist);

                                title = title.Replace("\"", " ");
                                title = title.Replace("'", " ");

                                artist = artist.Replace("\"", " ");
                                artist = artist.Replace("'", " ");

                                if (title == "")
                                {

                                }
                                else if (title != "" && artist != "")
                                {
                                    name = title + " by " + artist;
                                }
                                else
                                {
                                    name = title;
                                }
                            }

                            retlist.Add(new Cmd(Cmd.MakeNewId(Cmd.CommandAuthers.AutoCommandBuilder, k),
                                "Please play " + name + "|Play " + name,
                                Cmd.Actions.Play,
                                0.6,
                                "|||Playing " + name,
                                "",
                                Cmd.CommandAuthers.AutoCommandBuilder,
                                "",
                                record.URL,
                                "",
                                "",
                                true,
                                "This command was automatically generated and will play the song " + name + "."));
                        }
                    }
                    #endregion
                    #region Videos
                    if (Settings.Default.ACB_MakePlayVideos)
                    {
                        if (FL.IsA(record.Extension, Settings.Default.VideoExtensions))
                        {
                            //VTS_
                            //(.VOB)
                            if (FL.IsA(record.Extension, Settings.Default.MusicExtensions))
                            {
                                if (record.Params.Contains(FileListItem.Param.Title) && record.Extension != ".VOB")
                                {
                                    string title = record.GetParam(FileListItem.Param.Title);
                                    if (title != "")
                                    {
                                        name = title;
                                    }

                                    retlist.Add(new Cmd(Cmd.MakeNewId(Cmd.CommandAuthers.AutoCommandBuilder, k),
                                    "Please play the video called" + name + "|Play the video called" + name,
                                    Cmd.Actions.Play,
                                    0.6,
                                    "|||Playing " + name,
                                    "",
                                    Cmd.CommandAuthers.AutoCommandBuilder,
                                    "",
                                    record.URL,
                                    "",
                                    "",
                                    true,
                                    "This command was automatically generated and will play the video called " + name + "."));
                                }
                                else if (record.Extension == ".VOB")
                                {
                                    string[] ps = record.URL.Split(new string[] { "\\" }, StringSplitOptions.None);
                                    name = ps[ps.Count() - 1];

                                    if (!retlist[retlist.Count - 1].CommandPhrase.EndsWith(name))
                                    {
                                        retlist.Add(new Cmd(Cmd.MakeNewId(Cmd.CommandAuthers.AutoCommandBuilder, k),
                                            "Please play the video called" + name + "|Play the video called" + name,
                                            Cmd.Actions.Play,
                                            0.6,
                                            "|||Playing " + name,
                                            "",
                                            Cmd.CommandAuthers.AutoCommandBuilder,
                                            "",
                                            record.URL,
                                            "",
                                            "",
                                            true,
                                            "This command was automatically generated and will play the video called " + name + "."));
                                    }
                                }
                                else
                                {
                                    retlist.Add(new Cmd(Cmd.MakeNewId(Cmd.CommandAuthers.AutoCommandBuilder, k),
                                    "Please Play the video called" + name + "|Play the video called" + name,
                                    Cmd.Actions.Play,
                                    0.6,
                                    "|||Playing " + name,
                                    "",
                                    Cmd.CommandAuthers.AutoCommandBuilder,
                                    "",
                                    record.URL,
                                    "",
                                    "",
                                    true,
                                    "This command was automatically generated and will play the video called " + name + "."));
                                }
                            }
                        }
                    }
                    #endregion                    
                    #region Documents
                    if (Settings.Default.ACB_MakeOpenDoc)
                    {
                        if (FL.IsA(record.Extension, Settings.Default.DocumentExtensions))
                        {
                            retlist.Add(new Cmd(Cmd.MakeNewId(Cmd.CommandAuthers.AutoCommandBuilder, k),
                                "Please open " + name + "|Open " + name + "|Bring up " + name,
                                Cmd.Actions.Shell,
                                0.6,
                                "|||Bringing up " + name,
                                "",
                                Cmd.CommandAuthers.AutoCommandBuilder,
                                "",
                                record.URL,
                                "",
                                "",
                                true,
                                "This command was automatically generated and will open the file called " + name + ". That is located at '" + record.URL + "'"));
                        }
                    }
                    #endregion
                    #region Apps
                    if (Settings.Default.ACB_MakePleaseStart)
                    {
                        if (FL.IsA(record.Extension, new string[] { ".lnk" }) && !name.ToLower().Contains("unistall"))
                        {
                            retlist.Add(new Cmd(Cmd.MakeNewId(Cmd.CommandAuthers.AutoCommandBuilder, k),
                            "Please start " + name + "|Start " + name,
                            Cmd.Actions.Shell,
                            0.6,
                            "|||Starting " + name + "|Bringing up " + name,
                            "",
                            Cmd.CommandAuthers.AutoCommandBuilder,
                            "",
                            record.URL,
                            "",
                            "",
                            true,
                            "This command was automatically generated and will the link for " + name + ". Which is located in '" + record.URL + "'"));
                        }
                    }
                    #endregion

                    //AllIDs.Add(MakeNewId(Cmd.CommandAuthers.AutoCommandBuilder, k));
                    Form2.UpdatePercentage = ((k / cnt) * 9) + 6;
                    Form2.UpdateRate++;
                    k++;
                }
                
                #region Websites
                if (Settings.Default.ACB_MakeCommonWebsites)
                {

                }
                #endregion
                #region Alarm builder
                if (Settings.Default.ACB_MakeHelpMakeAlarms)
                {

                }
                #endregion
                #region Screen Brightness
                if (Settings.Default.ACB_MakeScreenBrightness)
                {

                }
                #endregion
                #region System volume
                if (Settings.Default.ACB_MakeSystemVolume)
                {

                }
                #endregion
                #region Assistance Keys
                ///Scroll
                ///Page up
                ///Tab
                ///Ect
                #endregion

                #region Check for duplicates and unwanted stuff
                bool Remove;
                int dups=0;

                for (int t = 0; t < retlist.Count; t++)
                {
                    Remove = false;

                    for (int v = t; v >= 0; v--)
                    {
                        if(retlist[t].CommandPhrase.ToLower() == retlist[v].CommandPhrase.ToLower())
                        {
                            Remove = true;
                            dups++;
                        }
                    }

                    if (retlist[t].CommandPhrase.ToLower().Contains("uninstall"))
                    {
                        Remove = true;
                    }

                    if(Remove)
                    { retlist.RemoveAt(t); }
                }

                if (dups != 0)
                {
                    new NB(dups + " duplicate names not used in the auto command builder. Only the first instance of an item will be used.", "Auto Command Builder");
                }
                #endregion
            }
            catch (Exception ex)
            {
                new ExHandle(ex, "Auto command builder failure creating automatic commands");
            }

            return retlist;
        }

        public static Cmd FromString(string inp)
        {
            if (inp == null) { LastError = "Cmd.FromString> Cannot convert a null string to command"; return null; }
            if (inp == "") { LastError = "Cmd.FromString> Cannot convert a blank string to a command"; return null; }
            if (inp.Contains(Settings.Default.CommandsSeperator)) { LastError = "Cmd.FromString> string contains commands seperator but should only contain field seperators"; return null; }

            try
            {
                string[] s = inp.Split(new string[] { Settings.Default.CommandNodeSeperator }, StringSplitOptions.None);

                if (s[0] == null || s[0] == "") { LastError = "Cmd.FromString> Command(as a string) has no ID."; return null; }
                if (s[1] == null || s[1] == "") { LastError = "Cmd.FromString> Command(as a string) has no command phrase(s)."; return null; }

                return new Cmd(s[0], s[1], s[2], Convert.ToDouble(s[3]), s[4], s[5], s[6], s[7], s[8], s[9], s[10], Convert.ToBoolean(s[11]), s[12]);
            }
            catch (Exception ex) { new ExHandle(ex); LastError = "Exception thrown: " + ex.Message; }

            return null;
        }

        public static List<Cmd> FromBigString(string inp)
        {
            if (inp == null) { LastError = "Cmd.FromBigString> Cannot convert a null string to command list"; return null; }
            if (inp == "") { LastError = "Cmd.FromBigString> Cannot convert a blank string to a command list"; return null; }

            try
            {
                string[] s = inp.Split(new string[] { Settings.Default.CommandsSeperator }, StringSplitOptions.None);

                List<Cmd> ret = new List<Cmd>();
                int ErrCount = 0;

                foreach (string c in s)
                {
                    Cmd x = FromString(c);
                    if (x != null)
                    { ret.Add(x); }
                    else { ErrCount++; }
                }

                if (ErrCount > 1)
                {
                    new LogEvent(LogEventTypes.DatabaseConvertionFailure, "FromBigString> a (out of " + s.Count() + ") Command failed to convert to list from string. " + LastError + ". Input was '" + inp + "'.");
                    Form2.Say("A command failed to convert to list from list form. " + LastError);
                }
                else if (ErrCount == 1)
                {
                    new LogEvent(LogEventTypes.DatabaseConvertionFailure, "FromBigString> " + ErrCount + " (out of " + s.Count() + ") Commands failed to convert to list from string. " + LastError + ". Input was '" + inp + "'.");
                    Form2.Say(ErrCount + " commands failed to convert to list from string form. " + LastError);
                }
                return ret;
            }
            catch (Exception ex) { new ExHandle(ex); LastError = "Exception thrown: " + ex.Message; }

            return null;
        }
        
        public static Cmd Sub_FromString(string inp)
        {
            if (inp == null) { LastError = "Cmd.Sub_FromString> Cannot convert a null string to sub command"; return null; }
            if (inp == "") { LastError = "Cmd.Sub_FromString> Cannot convert a blank string to a sub command"; return null; }
            if (inp.Contains(Settings.Default.CommandsSeperator)) { LastError = "Cmd.Sub_FromString> sub string contains sub commands seperator but should only contain sub field seperators"; return null; }

            try
            {
                string[] s = inp.Split(new string[] { Settings.Default.MCNodeSeperator }, StringSplitOptions.None);
                
                return new Cmd(s[0], s[1], s[2], Convert.ToDouble(s[3]), s[4], s[5], s[6], s[7], s[8], s[9], s[10], Convert.ToBoolean(s[11]), s[12]);
            }
            catch (Exception ex) { new ExHandle(ex); LastError = "Exception thrown: " + ex.Message; }

            return null;
        }

        public static List<Cmd> Sub_FromBigString(string inp)
        {
            if (inp == null) { LastError = "Cmd.Sub_FromBigString> Cannot convert a null string to a sub command list"; return null; }
            if (inp == "") { LastError = "Cmd.Sub_FromBigString> Cannot convert a blank string to a sub command list"; return null; }

            try
            {
                string[] s = inp.Split(new string[] { Settings.Default.MCCommandSeperator }, StringSplitOptions.None);

                List<Cmd> ret = new List<Cmd>();
                int ErrCount = 0;

                foreach (string c in s)
                {
                    Cmd x = FromString(c);
                    if (x != null)
                    { ret.Add(x); }
                    else { ErrCount++; }
                }

                if (ErrCount > 1)
                {
                    new LogEvent(LogEventTypes.DatabaseConvertionFailure, "Sub_FromBigString> a (out of " + s.Count() + ") sub Command failed to convert to list from string. " + LastError + ". Input was '" + inp + "'.");
                    Form2.Say("A sub command failed to convert to list from list form. " + LastError);
                }
                else if (ErrCount == 1)
                {
                    new LogEvent(LogEventTypes.DatabaseConvertionFailure, "Sub_FromBigString> " + ErrCount + " (out of " + s.Count() + ") sub Commands failed to convert to list from string. " + LastError + ". Input was '" + inp + "'.");
                    Form2.Say(ErrCount + " sub commands failed to convert to list from string form. " + LastError);
                }
                return ret;
            }
            catch (Exception ex) { new ExHandle(ex); LastError = "Exception thrown: " + ex.Message; }

            return null;
        }

        public static string Sub_FromList(List<Cmd> list)
        {
            if (list == null) { LastError = "Cmd.Sub_FromList> Cannot convert a null sub list into a string"; return null; }
            if (list.Count == 0) { LastError = "Cmd.Sub_FromList> Cannot convert a blanks sub list into a string"; return null; }

            string Save = "";

            int ErrCount = 0;
            string ErrMsg = "";
            string ErrAt = "";

            bool first = true;
            try
            {
                foreach (Cmd v in list)
                {
                    try
                    {
                        if (first) { Save = v.Sub_ToString(v); first = false; }
                        else { Save += Settings.Default.MCCommandSeperator + v.Sub_ToString(v); }
                    }
                    catch (Exception ex) { ErrCount++; ErrMsg = ex.Message; ErrAt = ex.StackTrace; }
                }
            }
            catch (Exception ex) { new ExHandle(ex, "Cmd.Sub_FromList()> An exception was thrown while converting a sub cmd and adding it to a string to return it", true, true); }

            if (ErrCount == 1)
            {
                Form2.Sayr("Exception thrown while converting sub commands List to string, " + ErrMsg);
                new LogEvent(LogEventTypes.DatabaseConvertionFailure, "Cmd.Sub_FromList()> An exception was thrown while converting a sub cmd and adding it to a string to return it. Exception: " + ErrMsg + "\r\n\r\nAt: " + ErrAt);
            }
            else if (ErrCount > 1)
            {
                Form2.Sayr(ErrCount + "Exceptions thrown while converting sub ommands List to string, " + ErrCount + " out of " + list.Count + " sub commands, " + ErrMsg);
                new LogEvent(LogEventTypes.DatabaseConvertionFailure, "Cmd.Sub_FromList()> " + ErrCount + " exceptions to sub commands (Out of " + list.Count + ") were thrown while converting sub cmds and adding themm to a string to return it. Exception: " + ErrMsg + "\r\n\r\nAt: " + ErrAt);
            }

            return Save;
        }

        public static string FromList(List<Cmd> list)
        {
            if(list == null) { LastError = "Cmd.FromList> Cannot convert a null list into a string"; return null; }
            if(list.Count == 0) { LastError = "Cmd.FromList> Cannot convert a blank list into a string"; return null; }

            string Save = "";

            int ErrCount = 0;
            string ErrMsg = "";
            string ErrAt = "";

            bool first = true;
            try
            {
                foreach (Cmd v in list)
                {
                    try
                    {
                        if(first) { Save = v.ToString(v); first = false; }
                        else { Save += Settings.Default.CommandsSeperator + v.ToString(v); }
                    }
                    catch (Exception ex) { ErrCount++; ErrMsg = ex.Message; ErrAt = ex.StackTrace; }
                }
            }
            catch (Exception ex) { new ExHandle(ex, "Cmd.FromList()> An exception was thrown while converting a cmd and adding it to a string to return it", true, true); }
            
            if(ErrCount == 1)
            {
                Form2.Sayr("Exception thrown while converting Commands List to string, " + ErrMsg);
                new LogEvent(LogEventTypes.DatabaseConvertionFailure, "Cmd.FromList()> An exception was thrown while converting a cmd and adding it to a string to return it. Exception: " + ErrMsg + "\r\n\r\nAt: " + ErrAt);
            }
            else if (ErrCount > 1)
            {
                Form2.Sayr(ErrCount + "Exceptions thrown while converting Commands List to string, "+ErrCount+" out of "+list.Count+" commands, " + ErrMsg);
                new LogEvent(LogEventTypes.DatabaseConvertionFailure, "Cmd.FromList()> "+ErrCount+" exceptions (Out of " +list.Count+ ") were thrown while converting cmds and adding themm to a string to return it. Exception: " + ErrMsg + "\r\n\r\nAt: " + ErrAt);
            }

            return Save;
        }

        public static string NewUserCommandID()
        {
            int num = 0;
            int f = 0;
            foreach (Cmd c in Form2.OperationalCommands)
            {
                if (c.ID.StartsWith(CommandAuthers.User))
                {
                    if (c.ID.Contains("-"))
                    {
                        string[] ps = c.ID.Split("-".ToCharArray());
                        
                        if (ps.Count() == 2)
                        {
                            int vx = Convert.ToInt32(ps[1]);
                            if (vx > num) { num = vx; }
                        }
                        else
                        {
                            new LogEvent(LogEventTypes.ActiveDatabaseIntegrityError, "ID does not have the right amount of elements : " + c.ID + ". Cmd["+f+"]" + c.ToString());
                            new NB("This custom command ID does not have the correct amount of elements. " + c.ID, "User Command ID creation error");
                        }
                    }
                    else
                    {
                        new LogEvent(LogEventTypes.ActiveDatabaseIntegrityError, "ID does not have a command ID seperator. Cmd[" + f + "]" + c.ToString());
                        new NB("This custom command ID does not have an elements seperator. " + c.ID, "User Command ID error");
                    }
                    try
                    {
                        
                    }
                    catch (Exception ex) { new ExHandle(ex, "Error creating new custom command Id.", false, true); }
                }
                f ++;
            }

            num++;

            return Cmd.CommandAuthers.User + "-" + Convert.ToString(num);
        }

        public static string MakeNewId(string Auther)
        {
            int ind = 0;
            
            string ret = Auther + "-" + ind;

            for (int b = 0; b < AllIDs.Count; b++)
            {
                if (AllIDs[b]==ret)
                {
                    ind++;
                    ret = Auther + "-" + ind;
                    b = 0;
                }
            }

            return ret;
        }

        public static string MakeNewId(string Auther, int ind)
        {
            return Auther + "-" + ind;
        }
    }
}
