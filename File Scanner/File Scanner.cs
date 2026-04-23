using System;
using System.Collections.Generic;
using System.Linq;
using AxWMPLib;
using System.Threading;
using System.IO;
using Your_AI;

namespace File_Scanner
{
    public class File_Scanner
    {
        public const string Seperator = "	%%	&&	";
        public const string FileName = "File_ScannerDatabase.V1.FLDB";
        public const string RemoveDirectoryFile = "Remove from libraries.txt";
        public const string AccessDeniedFile = "Access to folder denied.txt";
        public static string[] ArtistSeperators { get { return new string[] { " - ", "-", ", ", ",", " | ", "|", " : ", ":" }; } }
        public static string[] ArtistSeperatorsExtra { get { return new string[] { " - ", "-", ", ", ",", " | ", "|", " ", " : ", ":" }; } }
        public static bool SuspectedDuplication = false;
        public static List<FileListItem> FilesList;

        public File_Scanner()
        {
            Load();
        }

        public static int CountOccurences(string source, string instance)
        {
            if (source == null || instance == null || !source.Contains(instance))
            { return 0; }
            else
            { return (source.Length - source.Replace(instance, "").Length) / instance.Length; }
        }
        
        public static bool HasA(string source, char[] options)
        {
            foreach (char op in options)
            {
                if (source.Contains(op)) { return true; }
            }

            return false;
        }

        public static bool IsA(string source, string[] options)
        {
            foreach (string op in options)
            {
                if (source == op) { return true; }
            }

            return false;
        }
        
        public static string RemNo(string source, string Matcher)
        {
            if (source == "") { return source; }
            else if (Matcher == "") { return source; }
            else if (source == Matcher) { return ""; }
            else if (source.Length < Matcher.Length) { return source; }

            string[] AccptedChars = { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" };
            string ret = source;
            bool matched = true;
            int mPos = 0;

            try
            {
                for (int Pos = 0; Pos <= source.Length; Pos++)
                {
                    if (mPos == Matcher.Length && Pos == source.Length)
                    {
                        Console.WriteLine("Short straw test: '" + ret + "'\t\tFrom: '" + source + "'");
                        return ret;
                    }
                    else if (mPos == Matcher.Length)
                    {
                        if (Matcher.Substring(mPos - 1, 1) == source.Substring(Pos, 1))
                        {
                            return ret;
                        }
                        else if (Matcher.Substring(mPos - 1, 1) == "*" && IsA(source.Substring(Pos, 1), AccptedChars))
                        {
                            return ret;
                        }
                        else
                        {
                            return source;
                        }
                    }
                    else if (Pos == source.Length)
                    {
                        return ret;
                    }
                    else if (Matcher.Substring(mPos, 1) == source.Substring(Pos, 1))
                    {
                        matched = true;
                        mPos += 1;
                        ret = ret.Remove(0, 1);
                    }
                    else if (Matcher.Substring(mPos, 1) == "*" && IsA(source.Substring(Pos, 1), AccptedChars))
                    {
                        matched = true;
                        mPos += 1;
                        ret = ret.Remove(0, 1);
                    }
                    else
                    {
                        if (matched)
                        {
                            if (mPos > 0 && mPos != Matcher.Length)
                            {
                                if (Matcher.Substring(mPos - 1, 1) == "*" && IsA(source.Substring(Pos, 1), AccptedChars))
                                {
                                    matched = true;
                                    ret = ret.Remove(0, 1);
                                }
                                else
                                {
                                    return source;
                                }
                            }
                            else if (mPos == Matcher.Length)
                            {
                                return ret;
                            }
                            else
                            {
                                return source;
                            }
                        }
                        else
                        {
                            return source;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("\n\nException throw in File_Scanner.RemNo('" + source + "', '" + Matcher + "')> " + ex.Message + "\n\nStackTrace: " + ex.StackTrace);
            }

            return ret;
        }

        public static string SetMediaTitle(string url)
        {
            if (url == "") { return ""; }

            string ret = Path.GetFileNameWithoutExtension(url);

            try
            {
                foreach (string bbit in Program.RemoveTitles)
                {
                    ret = ret.Replace(" " + bbit, "");
                    ret = ret.Replace(bbit, "");

                    ret = ret.Replace(bbit, "");
                    ret = ret.Replace(" ()", "");
                    ret = ret.Replace(" ( )", "");
                    ret = ret.Replace(" (  )", "");

                    ret = ret.Replace("(  )", "");
                }

                foreach (string RemFromBegining in Program.RemoveBegginning)
                {
                    ret = RemNo(ret, RemFromBegining);
                }

                if (CountOccurences(ret, "_") > 3)
                {
                    ret = ret.Replace("_", " ");
                }
            }
            catch (Exception ex)
            {
                new ExHandle(ex);
            }
            return ret;
        }

        public static FileListItem AddMedia(string nURL, string extv)
        {
            bool Matched_BackStopper = false;

            if (FilesList != null && FilesList.Count != 0)
            {
                foreach (FileListItem b in FilesList)
                {
                    if (b.URL == nURL) { Matched_BackStopper = true; return b; }
                }
            }

            string Title = SetMediaTitle(nURL);

            if (Matched_BackStopper)
            {
                new LogEvent(LogEventTypes.UnexpectedProblem, "FilesList>AddMedia>Matched_BackStopper is true. Duplicate file added to the files list database. Should never happen.");
                SuspectedDuplication = true;
            }
            return new FileListItem(nURL, Title, extv, 0, true, "");
        }

        public static FileListItem AddFile(string nURL, string ext)
        {
            bool Matched_BackStopper = false;

            if (FilesList != null && FilesList.Count != 0)
            {
                foreach (FileListItem b in FilesList)
                {
                    if (b.URL == nURL) { Matched_BackStopper = true; return b; }
                }
            }

            if (Matched_BackStopper)
            {
                new LogEvent(LogEventTypes.UnexpectedProblem, "FilesList>AddFile>Matched_BackStopper is true. Duplicate file added to the files list database. Should never happen.");
                SuspectedDuplication = true;
            }

            return new FileListItem(nURL, Path.GetFileNameWithoutExtension(nURL), ext, 0, true, "");
        }

        public static void RemoveFromSearchDirectories(string BadPath)
        {
            string prev = "";
            if (File.Exists(Program.Output + RemoveDirectoryFile))
            {
                prev = File.ReadAllText(Program.Output + RemoveDirectoryFile);
            }

            if (prev.Contains(BadPath))
            {
                prev = prev.Replace("\n"+BadPath, "");
            }

            File.WriteAllText(Program.Output + RemoveDirectoryFile, prev + "\n" + BadPath);
        }

        public static void AddToAccessDeniedDirectories(string BadPath)
        {
            string prev = "";
            if (File.Exists(Program.Output + AccessDeniedFile))
            {
                prev = File.ReadAllText(Program.Output + AccessDeniedFile);
            }

            if (prev.Contains(BadPath))
            {
                prev = prev.Replace("\n" + BadPath, "");
            }

            File.WriteAllText(Program.Output + AccessDeniedFile, prev + "\n" + BadPath);
        }

        public static List<FileListItem> GetAllMediaFiles(string path, string pat, List<string> EndConstant)
        {
            if (HasA(path, Path.GetInvalidPathChars()))
            {
                RemoveFromSearchDirectories(path);
                return new List<FileListItem>();
            }
            if (!Directory.Exists(path))
            {
                RemoveFromSearchDirectories(path);
                return new List<FileListItem>();
            }

            List<FileListItem> files = new List<FileListItem>();
            List<string> AccessDenied = new List<string>();
            Exception Exi = new Exception();
            try
            {
                string[] folders = Directory.GetDirectories(path);
                foreach (string folder in folders)
                {
                    try
                    {
                        foreach (string ext in EndConstant)
                        {
                            string[] n = Directory.GetFiles(folder, pat + ext, SearchOption.AllDirectories);

                            foreach (string loc in n)
                            {
                                files.Add(AddMedia(loc, ext));
                            }
                        }
                    }
                    catch (UnauthorizedAccessException exUA)
                    {
                        AccessDenied.Add(folder);
                        Exi = exUA;
                    }
                }

                if (folders.Length == AccessDenied.Count)
                {
                    new ExHandle(Exi, "I do not have access to a library, I am removing it from my search directories.\r\n\"" + path + "\"");
                    RemoveFromSearchDirectories(path);
                }
                else
                {
                    foreach (string dir in AccessDenied)
                    {
                        AddToAccessDeniedDirectories(dir);
                    }
                }
            }
            catch (Exception ex) { new ExHandle(ex); }

            return files;
        }

        public static List<FileListItem> GetAllFiles(string path, string pat, List<string>EndConstant)
        {
            if (HasA(path, Path.GetInvalidPathChars()))
            {
                RemoveFromSearchDirectories(path);
                return new List<FileListItem>();
            }
            if (!Directory.Exists(path))
            {
                RemoveFromSearchDirectories(path);
                return new List<FileListItem>();
            }

            List<FileListItem> files = new List<FileListItem>();
            List<string> AccessDenied = new List<string>();
            Exception Exi = new Exception();
            try
            {
                string[] folders = Directory.GetDirectories(path);
                foreach (string folder in folders)
                {
                    try
                    {
                        foreach (string ext in EndConstant)
                        {
                            string[] n = Directory.GetFiles(folder, pat + ext, SearchOption.AllDirectories);

                            foreach (string loc in n)
                            {
                                files.Add(AddFile(loc, ext));
                            }
                        }
                    }
                    catch (UnauthorizedAccessException exUA)
                    {
                        AccessDenied.Add(folder);
                        Exi = exUA;
                    }
                }
                if (folders.Length == AccessDenied.Count)
                {
                    new ExHandle(Exi, "I do not have access to a folder, I am removing it from my search directories.\r\n\"" + path + "\"");
                    RemoveFromSearchDirectories(path);
                }
                else
                {
                    foreach (string dir in AccessDenied)
                    {
                        AddToAccessDeniedDirectories(dir);
                    }
                }
            }
            catch (Exception ex) { new ExHandle(ex); }

            return files;
        }

        public static void Update()
        {
            Console.WriteLine("Updating file list");

            List<FileListItem> NewList = new List<FileListItem>();

            try
            {
                for (int f = 0; f < Program.Paths.Count; f++)
                {
                    NewList.AddRange(GetAllMediaFiles(Program.Paths[f], "*", Program.Extentions));
                }
            }
            catch (Exception ex)
            {
                new LogEvent(LogEventTypes.UnexpectedProblem, "The File_Scanner.Update() threw an exception in an unexpected way. It triggered a second catch that should never be reached.");
                new ExHandle(ex);
            }

            try
            {
                if (SuspectedDuplication)
                {
                    NewList = CheckForFileDuplications(NewList);
                    SuspectedDuplication = false;
                }
                FilesList = NewList;
                Save();
            }
            catch (Exception ex)
            {
                new LogEvent(LogEventTypes.UnexpectedProblem, ("I failed to merge my scanned file list to my active file list and save my file list database, " + ex.Message);
                if (FilesList == null) { FilesList = new List<FileListItem>(); }
            }
        }
        
        public static List<FileListItem> CheckForFileDuplications(List<FileListItem> clist)
        {
            List<FileListItem> ret = new List<FileListItem>();
            int duplications = 0;

            for (int item = 0; item < clist.Count; item++)
            {
                List<int> Occurences = new List<int>();

                int x = 0;
                foreach (FileListItem pool in clist)
                {
                    if (pool.URL == clist[item].URL)
                    {
                        Occurences.Add(x);
                    }
                    x++;
                }

                if (Occurences.Count == 1 && Occurences[0] != item)
                {
                    Form1.Cw("Flawed coding. Single Occurence did not match the current item position");
                    new LogEvent(LogEventTypes.UnexpectedProblem, "File_Scanner.Cs>CheckForFileDuplications> Flawed coding. Single Occurence did not match the current item position");
                }
                else if (Occurences.Count == 1 && Occurences[0] == item)
                {
                    ret.Add(clist[item]);//All is well, this should happen
                }
                else if (Occurences.Count > 1)
                {
                    duplications++;

                    if (Occurences[Occurences.Count - 1] == item)
                    { ret.Add(clist[item]); }
                    else
                    {
                        //Wait for the last one to occur
                    }
                }
                else
                {
                    Form1.Cw("Flawed coding. Checking for duplications of an item that does not appear to exist");
                    new LogEvent(LogEventTypes.UnexpectedProblem, "File_Scanner.Cs>CheckForFileDuplications> Flawed coding. Checking for duplications of an item that does not appear to exist. Variables -> item : " + item + " Occurences : " + Occurences.Count + " Total Duplications : " + duplications + " Total list size : " + clist.Count);
                }
            }

            if (duplications != 0)
            {
                MusicLibrary.MediaUpdating = true;
                new LogEvent(LogEventTypes.UnexpectedProblem, "File_Scanner.Cs>CheckForFileDuplications> " + duplications + " file duplications detected and removed. Original File_Scanner size was " + clist.Count + " items, the current File_Scanner size is " + ret.Count + " items.");
                MusicLibrary.MediaUpdated = true;
            }

            return ret;
        }

        public static void Load()
        {
            List<FileListItem> NewList = new List<FileListItem>();

            if (File.Exists(Settings.Default.SettingsFolder + FileName))
            {
                string text = File.ReadAllText(Settings.Default.SettingsFolder + FileName);
                string[] Lines = text.Split(new string[] { "\n" }, StringSplitOptions.None);

                int ln = 0;
                foreach (string h in Lines)
                {
                    string[] data = h.Split(new string[] { Seperator }, StringSplitOptions.None);
                    //Do data composition checks
                    if (data.Count() == 6)
                    {
                        NewList.Add(new FileListItem(data[1], data[0], data[2], Convert.ToInt32(data[3]), Convert.ToBoolean(data[4]), data[5]));
                    }
                    else
                    {
                        Form1.Cw("Error Loading file list database on line: " + ln + ". Checksum failed. Only " + data.Count() + " Params.");
                    }
                    ln++;
                }

                try { FilesList = NewList; Loaded = true; }
                catch (Exception ex)
                { FilesList = new List<FileListItem>(); Form1.Say("I failed to merge my files list database to my active list of files. " + ex.Message); }

                if (Settings.Default.UpdateFile_ScannerOnStartUp)
                { UpdateAllAsync(); }
            }
            else
            {
                Form1.Say("I cannot seem to locate my file list database, I will perform a rescan of all files");
                new LogEvent(LogEventTypes.FileMissing, Settings.Default.SettingsFolder + FileName);
                UpdateAll();
            }
        }

        public static void Save()
        {
            string SaveTo = "";
            try
            {
                int nx = 0;
                foreach (FileListItem g in FilesList)
                {
                    if (nx == 0)
                    {
                        SaveTo = g.Title + Seperator
                            + g.URL + Seperator
                            + g.Extension + Seperator
                            + Convert.ToString(g.Calls) + Seperator
                            + Convert.ToString(g.Enabled) + Seperator
                            + g.Params;
                    }
                    else
                    {
                        SaveTo += "\n" +
                            g.Title + Seperator
                            + g.URL + Seperator
                            + g.Extension + Seperator
                            + Convert.ToString(g.Calls) + Seperator
                            + Convert.ToString(g.Enabled) + Seperator
                            + g.Params;
                    }
                    nx++;
                }

                try
                {
                    if (Settings.Default.SettingsFolder != "")
                    { try { Directory.CreateDirectory(Settings.Default.SettingsFolder); } catch { } }

                    File.WriteAllText(Settings.Default.SettingsFolder + FileName, SaveTo);
                }
                catch (Exception ex)
                {
                    new ExHandle(ex, "I failed to save my file list database, ");
                }
            }
            catch (Exception ex)
            {
                new ExHandle(ex, "I failed to save my file list database, ");
            }
        }

        public static string GetParam(string source, string ParamInChevros)
        {
            if (source.Contains(ParamInChevros))
            {
                return source.Split(new string[] { ParamInChevros }, StringSplitOptions.None)[1];
            }
            else { Form1.Cw("GetParam('" + source + "', '" + ParamInChevros + "') Param Not Found"); return ""; }
        }

        public static string SetParam(string source, string ParamInChevrons, string data)
        {
            if (IsA(data, FileListItem.Param.AllParams))
            {
                data = data.ToLower();
            }

            string ret = "";
            if (source.Contains(ParamInChevrons))
            {
                string[] sep = source.Split(new string[] { ParamInChevrons }, StringSplitOptions.None);

                if (sep.Count() == 3)
                {
                    ret = sep[0];
                    ret += ParamInChevrons;
                    ret += data;
                    ret += ParamInChevrons;
                    ret += sep[2];

                    Form1.Cw("\nSetting Parameter(Count was 3). \nParam: '" + ParamInChevrons + "'. \nRet: '" + ret + "'. \nSource: '" + source + "'. \nData '" + data + "'.");

                    return ret;
                }
                else if (sep.Count() > 3)
                {
                    Form1.Cw("\nParamerter has been repeated. \nParam: '" + ParamInChevrons + "'. \nSource: '" + source + "'. \nData '" + data + "'.");

                    ret = "";

                    foreach (string paramS in FileListItem.Param.AllParams)
                    {
                        if (paramS != ParamInChevrons && source.Contains(paramS))
                        {
                            ret += paramS + GetParam(source, paramS) + paramS;
                        }
                    }

                    new LogEvent(LogEventTypes.ActiveDatabaseIntegrityError, FileName + "> File_Scanner.SetParam> Source contained the ParamInChevrons however when the string was split it was more than 3. As a param split should. User was not told. Params was extracted and rebuilt.");
                    ret += ret + ParamInChevrons + data + ParamInChevrons;
                    Form1.Cw("Repeated input : '" + source + "'\nCorrected output : " + ret);
                    return ret;
                }
                else
                {
                    source = source.Replace(ParamInChevrons, "");
                    Form1.Say("While editing a songs parameters in my file list database, a checksum failed indicating data corruption. The problem is being fixed");
                    new LogEvent(LogEventTypes.ActiveDatabaseIntegrityError, FileName + "> File_Scanner.SetParam> Source contained the ParamInChevrons however when the string was split it was less than 3. As a param split should. User was told.");
                }
            }

            ret += source + ParamInChevrons + data + ParamInChevrons;
            return ret;
        }

        public static string MusicParams(string URL, string currentsongtitle, string orig)
        {
            try
            {
                TagLib.File tg;
                WMPLib.IWMPMedia sFile;

                string ret = orig;

                string s_Title = "";
                string s_Artist = "";
                string s_BPM = "";
                string s_Length = "";
                int l = 0;

                try
                {
                    tg = TagLib.File.Create(URL);
                    s_Title = tg.Tag.Title;
                    s_Artist = tg.Tag.FirstPerformer;
                    if (tg.Tag.BeatsPerMinute != 0)
                    {
                        s_BPM = tg.Tag.BeatsPerMinute.ToString();
                    }
                    l = (int)tg.Properties.Duration.TotalSeconds;
                }
                catch
                {
                    //Ignore this exception because only 1 thing causes it and it freezes the app often
                    try
                    {
                        Thread.CurrentThread.SetApartmentState(ApartmentState.STA);

                        AxWMPLib.AxWindowsMediaPlayer Player = new AxWindowsMediaPlayer();
                        Player.CreateControl();
                        Player.settings.autoStart = false;
                        Player.Visible = false;
                        Player.Ctlcontrols.stop();
                        Player.URL = URL;

                        sFile = Player.newMedia(URL);

                        s_Title = sFile.getItemInfo("Title");
                        s_Artist = sFile.getItemInfo("Artist");
                        s_BPM = sFile.getItemInfo("BPM");
                        l = (int)Player.Ctlcontrols.currentItem.duration;
                    }
                    catch (Exception ex)
                    {
                        new NB(ex.Message + "\r\n" + URL, "Exceptions loading song data.");
                        new LogEvent(LogEventTypes.ErrorLoadingMediaData, "Double exception: " + ex.Message + "\r\n\r\nPath : '" + URL + "'");
                    }
                }

                int len = l;

                if (len / 60 > 60)
                {
                    s_Length = Convert.ToString(len / 3600) +
                        ":" + Convert.ToString(len / 60 - (len / 3600) * 60) +
                        ":" + Convert.ToString(len - (len / 60) * 60);
                }
                else
                {
                    s_Length = Convert.ToString(len / 60) +
                        ":" + Convert.ToString(len - (len / 60) * 60);
                }

                if (s_Title == "" && currentsongtitle != "")
                {
                    s_Title = currentsongtitle;
                }
                else if (s_Title == "" && currentsongtitle == "")
                {
                    s_Title = GetParam(orig, "<Title>");
                    if (s_Title == "") { s_Title = Path.GetFileNameWithoutExtension(URL); }
                }

                if (s_Artist == null || s_Artist == "")
                {
                    foreach (string sep in ArtistSeperators)
                    {
                        string fln = Path.GetFileNameWithoutExtension(URL);

                        if (s_Title != null && s_Title.Contains(sep))
                        {
                            string[] parts = s_Title.Split(new string[] { sep }, StringSplitOptions.None);
                            if (parts.Count() == 2)
                            {
                                s_Artist = parts[0];
                                s_Title = parts[1];
                            }
                        }
                        else if (fln.Contains(sep))
                        {
                            string[] parts = fln.Split(new string[] { sep }, StringSplitOptions.None);
                            if (parts.Count() == 2)
                            {
                                s_Artist = parts[0];
                                if (s_Title == "") { s_Title = parts[1]; }
                            }
                        }
                    }
                }

                s_Title = File_Scanner.SetMediaTitleFromTitle(s_Title);
                s_Artist = File_Scanner.SetMediaTitleFromTitle(s_Artist);

                if (s_Artist != null && s_Artist != "")
                {
                    if (File_Scanner.CountOccurences(s_Title, " - ") == 1)
                    {
                        string t = s_Title.ToLower();
                        string a = s_Artist.ToLower();

                        if (t.Split(new string[] { " - " }, StringSplitOptions.None)[0] == a)
                        {
                            s_Title.Remove(0, s_Title.Split(new string[] { " - " }, StringSplitOptions.None)[0].Length + " - ".Length);
                        }
                        else if (t.Split(new string[] { "-" }, StringSplitOptions.None)[0] == a)
                        {
                            s_Title.Remove(0, s_Title.Split(new string[] { "-" }, StringSplitOptions.None)[0].Length + "-".Length);
                        }
                    }
                    else if (s_Title.Contains(s_Artist) && s_Title.Contains(" - ") && File_Scanner.CountOccurences(s_Title, " - ") == 1)
                    {
                        s_Artist = s_Title.Split(new string[] { " - " }, StringSplitOptions.None)[0];
                    }
                    else if (s_Title.Contains(s_Artist) && s_Title.Contains("-") && File_Scanner.CountOccurences(s_Title, "-") == 1)
                    {
                        s_Artist = s_Title.Split(new string[] { "-" }, StringSplitOptions.None)[0];
                    }
                }
                else
                {
                    try
                    {
                        string[] subs = URL.Split("\\".ToCharArray());
                        s_Artist = subs[subs.Count() - 2];
                        Form1.Cw("Artist set from folder: " + s_Artist + "\t\t\t" + s_Artist + " - " + s_Title);
                    }
                    catch (Exception ex)
                    {
                        new ExHandle(ex);
                        Form1.Cw("Error URL: " + URL);
                        s_Artist = GetParam(orig, "<Artist>");
                    }
                }

                if (s_Title.Contains(s_Artist))
                {
                    s_Title = s_Title.Replace(s_Artist, "");

                    foreach (string sep in ArtistSeperatorsExtra)
                    {
                        if (s_Title.StartsWith(sep))
                        {
                            s_Title = s_Title.Remove(0, sep.Length);
                        }
                        else if (s_Title.EndsWith(sep))
                        {
                            s_Title = s_Title.Remove(s_Title.Length - sep.Length, sep.Length);
                        }
                    }
                }

                bool errTitle = false;
                bool errArt = false;

                //<Title>
                if (s_Title != "")
                {
                    ret = SetParam(ret, FileListItem.Param.Title, s_Title);
                }
                else { errTitle = true; }
                //<Artist>
                if (s_Artist != "")
                {
                    ret = SetParam(ret, FileListItem.Param.Artist, s_Artist);
                }
                else { errArt = true; }
                //<BPM>
                if (s_BPM != "")
                {
                    ret = SetParam(ret, FileListItem.Param.BPM, s_BPM);
                }
                //<Length>
                if (s_Length != "" || s_Length != "0:0:0")
                {
                    ret = SetParam(ret, FileListItem.Param.Length, s_Length);
                }

                if (!errTitle && errArt)
                {
                    Form1.Cw("Artist failed but not title : " + URL + "\tTitle : " + s_Title);
                }
                else if (errTitle && errArt)
                {
                    Form1.Cw("Artist and title failed : " + URL);
                }

                return ret;
            }
            catch (Exception ex)
            {
                new ExHandle(ex);
            }
            return orig;
        }
    }
}
