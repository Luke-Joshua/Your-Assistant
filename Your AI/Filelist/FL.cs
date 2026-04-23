using System;
using System.Collections.Generic;
using System.Linq;
using AxWMPLib;
using System.Threading;
using Your_AI.Properties;
using System.IO;

namespace Your_AI
{
    public class FL
    {
        public const string Seperator = "	%%	&&	";
        public const string FileName = "FileListDatabase.V1.FLDB";
        public static bool Loaded = false;
        public static bool SuspectedDuplication;
        public static string[] ArtistSeperators { get { return new string[] { " - ", "-", ", ", ",", " | ", "|", " : ", ":" }; } }
        public static string[] ArtistSeperatorsExtra { get { return new string[] { " - ", "-", ", ", ",", " | ", "|", " ", " : ", ":" }; } }

        public static List<FileListItem> FilesList;

        public FL()
        {
            SuspectedDuplication = false;
            Load();
        }

        public static int CountOccurences(string source, string instance)
        {
            if (source == null || instance == null || !source.Contains(instance))
            { return 0; }
            else
            { return (source.Length - source.Replace(instance, "").Length) / instance.Length; }
        }
        public static bool IsAPartOf(string source, string[] options, bool IgnoreCase)
        {
            foreach (string op in options)
            {
                if (IgnoreCase)
                {
                    source = MusicLibrary.MakeLowerCase(source);
                    string opnc = MusicLibrary.MakeLowerCase(op);
                    if (opnc.Contains(source)) { return true; }
                }
                else
                {
                    if (op.Contains(source)) { return true; }
                }
                
            }

            return false;
        }

        public static string TimeFormat(int val)
        {
            if(val<10)
            {
                return "0" + Convert.ToString(val);
            }
            else
            {
                return Convert.ToString(val);
            }
        }

        public static bool HasA(string source, string[] options)
        {
            foreach (string op in options)
            {
                if (source.Contains(op)) { return true; }
            }

            return false;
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

        public static bool IsA(string source, string[] options, bool IgnoreCase)
        {
            if (IgnoreCase)
            {
                foreach (string op in options)
                {
                    if (source.StartsWith(op, StringComparison.CurrentCultureIgnoreCase) && source.Length == op.Length) { return true; }
                }
            }
            else
            {
                foreach (string op in options)
                {
                    if (source == op) { return true; }
                }
            }
            

            return false;
        }

        public static bool IsA(string source, System.Collections.Specialized.StringCollection options)
        {
            foreach (string op in options)
            {
                if (source == op) { return true; }
                else if (source == "." + op) { return true; }                
            }

            return false;
        }

        public static bool CaseCompare(string source, System.Collections.Specialized.StringCollection options, bool IgnoreCase)
        {
            if (IgnoreCase)
            {
                foreach (string op in options)
                {
                    if (source.ToLower() == op.ToLower()) { return true; }
                    if (source.ToLower() == "." + op.ToLower()) { return true; }
                }
            }
            else
            {
                foreach (string op in options)
                {
                    if (source == op) { return true; }
                    if (source == "." + op) { return true; }
                }
            }
            /*foreach (string op in options)
            {
                if (source == op) { return true; }
                else if (source == "." + op) { return true; }
            }*/

            return false;
        }

        public static bool CaseCompare(string source, string[] options, bool IgnoreCase)
        {
            if (IgnoreCase)
            {
                foreach (string op in options)
                {
                    if (source.ToLower() == op.ToLower()) { return true; }
                    if (source.ToLower() == "." + op.ToLower()) { return true; }
                }
            }
            else
            {
                foreach (string op in options)
                {
                    if (source == op) { return true; }
                    if (source == "." + op) { return true; }
                }
            }
            return false;
        }

        public static bool CaseCompare(string source, string option, bool IgnoreCase)
        {
            if (IgnoreCase)
            {
                if (source.ToLower() == option.ToLower()) { return true; }
                if (source.ToLower() == "." + option.ToLower()) { return true; }
            }
            else
            {
                if (source == option) { return true; }
                if (source == "." + option) { return true; }
            }
            return false;
        }
        
        public static string RepNoCase(string source, string find, string replace)
        {
            string Ret = source;
            string ser = source.ToLower();

            if(ser.Contains(find.ToLower()))
            {
                int start = ser.IndexOf(find);

                Ret.Remove(start, find.Length);
                Ret.Insert(start, replace);
            }
            
            return Ret;
        }

        public static string RemNo(string source, string Matcher)
        {
            if (source == "") { return source; }
            else if (Matcher == "") { return source; }
            else if (source == Matcher) { return ""; }
            else if (source.Length < Matcher.Length) { return source; }

            string[] AccptedChars = {"0", "1", "2", "3", "4", "5", "6", "7", "8", "9" };
            string ret = source;
            bool matched = true;
            int mPos = 0;

            try
            {
                for (int Pos = 0; Pos <= source.Length; Pos++)
                {
                    if (mPos == Matcher.Length && Pos == source.Length)
                    {
                        Form2.Cw("Short straw test: '" + ret + "'\t\tFrom: '" + source+"'");
                        return ret;                        
                    }
                    else if (mPos == Matcher.Length)
                    {
                        if (Matcher.Substring(mPos-1, 1) == source.Substring(Pos, 1))
                        {
                            return ret;
                        }
                        else if(Matcher.Substring(mPos-1, 1) == "*" && IsA(source.Substring(Pos, 1), AccptedChars))
                        {
                            return ret;
                        }
                        else
                        {
                            return source;
                        }
                    }
                    else if(Pos == source.Length)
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
                            if (mPos > 0&& mPos != Matcher.Length)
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
            catch(Exception ex)
            {
                Form2.Cw("\n\nException throw in FileList.RemNo('" + source + "', '" + Matcher + "')> " + ex.Message + "\n\nStackTrace: " + ex.StackTrace);
            }

            return ret;
        }

        public static string SetMediaTitleFromTitle(string ret)
        {
            if (ret == "" || ret == null) { return ""; }

            try
            {
                foreach (string bbit in Settings.Default.PiecesToRemoveFromTitles)
                {
                    ret = ret.Replace(" " + bbit, "");
                    ret = ret.Replace(bbit, "");

                    ret = ret.Replace(bbit, "");
                    ret = ret.Replace(" ()", "");
                    ret = ret.Replace(" ( )", "");
                    ret = ret.Replace(" (  )", "");

                    ret = ret.Replace("(  )", "");
                }

                foreach (string RemFromBegining in Settings.Default.RemoveFromBeginningOfMedia)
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
                new ExHandle(ex, false, false);
            }
            return ret;
        }

        public static string SetMediaTitle(string url)
        {
            if(url == "") { return ""; }

            string ret = Path.GetFileNameWithoutExtension(url);

            try
            {
                foreach (string bbit in Settings.Default.PiecesToRemoveFromTitles)
                {
                    ret = ret.Replace(" " + bbit, "");
                    ret = ret.Replace(bbit, "");

                    ret = ret.Replace(bbit, "");
                    ret = ret.Replace(" ()", "");
                    ret = ret.Replace(" ( )", "");
                    ret = ret.Replace(" (  )", "");

                    ret = ret.Replace("(  )", "");
                }

                foreach (string RemFromBegining in Settings.Default.RemoveFromBeginningOfMedia)
                {
                    ret = RemNo(ret, RemFromBegining);
                }
                
                if(CountOccurences(ret, "_")>3)
                {
                    ret = ret.Replace("_", " ");
                }
            }
            catch (Exception ex) 
            {
                new ExHandle(ex, false, false);
            }
            return ret;
        }

        public static FileListItem AddMedia(string nURL, string extv)
        {
            bool Matched_BackStopper = false;

            if(FilesList != null && FilesList.Count != 0)
            {
                foreach (FileListItem b in FilesList)
                {
                    if (b.URL == nURL) { Matched_BackStopper = true; return b; }
                }
            }

            string Title = SetMediaTitle(nURL);

            if(Matched_BackStopper)
            {
                Form2.Cw("Unexpected backstop triggered, duplicate file is being added to the file list");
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
                Form2.Cw("Unexpected backstop triggered, duplicate file is being added to the file list");
                new LogEvent(LogEventTypes.UnexpectedProblem, "FilesList>AddFile>Matched_BackStopper is true. Duplicate file added to the files list database. Should never happen.");
                SuspectedDuplication = true;
            }

            return new FileListItem(nURL, Path.GetFileNameWithoutExtension(nURL), ext, 0, true, "");
        }

        public static void RemoveFromSearchDirectories(string BadPath)
        {
            bool found = false;

            for (int x = 0; x < Settings.Default.DocumentsLibrary.Count; x++)
            {
                if (BadPath == Settings.Default.DocumentsLibrary[x])
                {
                    Settings.Default.DocumentsLibrary.RemoveAt(x);
                    found = true;
                    Form2.Say("I have removed a directory from the search library as I cannot access to that folder.");
                }
            }

            for (int x = 0; x < Settings.Default.MusicLibrary.Count; x++)
            {
                if (BadPath == Settings.Default.MusicLibrary[x])
                {
                    Settings.Default.MusicLibrary.RemoveAt(x);
                    found = true;
                    Form2.Say("I have removed a directory from the search library as I cannot access to that folder.");
                }
            }

            for (int x = 0; x < Settings.Default.VideoLibrary.Count; x++)
            {
                if (BadPath == Settings.Default.VideoLibrary[x])
                {
                    Settings.Default.VideoLibrary.RemoveAt(x);
                    found = true;
                    
                }
            }

            if (found)
            {
                Form2.Say("I have removed a directory from the search library as I cannot access to that folder.");
            }
            else
            {
                new LogEvent(LogEventTypes.UnexpectedProblem, "In FileList.cs>Filelist>Update()>AccessViolationExceptionHandling (exception already logged). Failure removing the problem folder path from the search library");
            }
        }

        public static List<FileListItem> GetAllMediaFiles(string path, string pat, System.Collections.Specialized.StringCollection EndConstant)
        {
            if (HasA(path, Path.GetInvalidPathChars()))
            {
                new NB("This folder location contains illegal charecters.\r\n" + path, "File Scanner");
                RemoveFromSearchDirectories(path);
                return new List<FileListItem>();
            }
            if(!Directory.Exists(path))
            {
                new NB("This folder location does not exist.\r\n" + path, "File Scanner");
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

                            foreach(string loc in n)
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
                    new ExHandle(Exi, "I do not have access to a library, I am removing it from my search directories.\r\n\"" + path + "\"", false, true);
                    RemoveFromSearchDirectories(path);
                }
                else
                {
                    foreach(string dir in AccessDenied)
                    {
                        bool AlreadyThere = false;
                        foreach(string d in Settings.Default.AccessDeniedFolders)
                        {
                            if(d == dir) { AlreadyThere = true; }
                        }
                        if(!AlreadyThere)
                        {
                            Settings.Default.AccessDeniedFolders.Add(dir);
                        }
                    }
                }
            }
            catch (Exception ex) { new ExHandle(ex); new NB("I failed to scan this folder dew to the exception:\r\n " + ex.Message + ". \r\n\r\nFolder: " + path, "Failed to scan folder"); }

            return files;
        }

        public static List<FileListItem> GetAllFiles(string path, string pat, System.Collections.Specialized.StringCollection EndConstant)
        {
            if (HasA(path, Path.GetInvalidPathChars()))
            {
                new NB("This folder location contains illegal charecters.\r\n" + path, "File Scanner");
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
                    new ExHandle(Exi, "I do not have access to a library, I am removing it from my search directories.\r\n\"" + path + "\"", false, true);

                    RemoveFromSearchDirectories(path);
                }
                else
                {
                    foreach (string dir in AccessDenied)
                    {
                        bool AlreadyThere = false;
                        foreach (string d in Settings.Default.AccessDeniedFolders)
                        {
                            if (d == dir) { AlreadyThere = true; }
                        }
                        if (!AlreadyThere)
                        {
                            Settings.Default.AccessDeniedFolders.Add(dir);
                        }
                    }
                }
            }
            catch (Exception ex) { new ExHandle(ex); new NB("I failed to scan this folder dew to the exception:\r\n " + ex.Message + ". \r\n\r\nFolder: " + path, "Failed to scan folder"); }

            return files;
        }

        public static void Update()
        {
            Form2.Cw("Updating file list");

            List<FileListItem> NewList = new List<FileListItem>();
            MusicLibrary.MediaUpdating = true;

            try
            {
                if (Settings.Default.SearchApps)
                {
                    string[] locs = new string[] { "C:\\ProgramData\\Microsoft\\Windows\\Start Menu", Environment.GetFolderPath(Environment.SpecialFolder.StartMenu) };
                    for (int f = 0; f < locs.Length; f++)
                    {
                        System.Collections.Specialized.StringCollection exts = new System.Collections.Specialized.StringCollection();
                        exts.Add(".lnk");
                        NewList.AddRange(GetAllFiles(locs[f], "*", exts));
                    }
                }
            }
            catch (Exception ex) 
            {
                new ExHandle(ex);
                new NB("I failed to scan the start menu for program links, " + ex.Message, "File List Scanner");
            }

            try
            {
                if (Settings.Default.SearchMusic)
                {
                    for (int f = 0; f < Settings.Default.MusicLibrary.Count; f++)
                    {
                        NewList.AddRange(GetAllMediaFiles(Settings.Default.MusicLibrary[f], "*", Settings.Default.MusicExtensions));
                    }
                }
            }
            catch (Exception ex) 
            {
                new ExHandle(ex);
                new NB("I failed to scan the music library, " + ex.Message, "File List Scanner");
            }

            try
            {
                if (Settings.Default.SearchVideos)
                {
                    for (int f = 0; f < Settings.Default.VideoLibrary.Count; f++)
                    {
                        NewList.AddRange(GetAllMediaFiles(Settings.Default.VideoLibrary[f], "*", Settings.Default.VideoExtensions));
                    }
                }
            }
            catch (Exception ex) 
            {
                new ExHandle(ex);
                new NB("I failed to scan the video library, " + ex.Message, "File List Scanner");
            }

            try
            {
                if (Settings.Default.SearchDocs)
                {
                    for (int f = 0; f < Settings.Default.VideoLibrary.Count; f++)
                    {
                        NewList.AddRange(GetAllMediaFiles(Settings.Default.VideoLibrary[f], "*", Settings.Default.DocumentExtensions));
                    }
                }
            }
            catch (Exception ex) 
            {
                new LogEvent(LogEventTypes.UnexpectedProblem, "The FileList.Update() threw an exception in an unexpected way. It triggered a second catch that should never be reached.");
                new ExHandle(ex, "I failed to scan my documents library ", true, true);
            }

            try
            {
                if (SuspectedDuplication)
                {
                    NewList = CheckForFileDuplications(NewList);
                    SuspectedDuplication = false;
                }
                FilesList = NewList;
                Loaded = true;
                MediaControl.LibLoaded = false;
                Save();
                Form2.Cw("FileList database updated");
            }
            catch (Exception ex) 
            {
                Form2.Say("I failed to merge my scanned file list to my active file list and save my file list database, " + ex.Message);
                if(FilesList == null) { FilesList = new List<FileListItem>(); }
            }
            MusicLibrary.MediaUpdating = false;
        }

        public static void UpdateAll()
        {
            Update();
            DeepUpdate();
            FileListForm.SearchCleared = false;
            FileListForm.LastSearch = "";
            FileListForm.Searched = "-";
            MusicLibrary.MediaUpdated = true;
            MusicLibrary.LastSearch = "";
            MusicLibrary.Searched = "-";
        }

        public static void UpdateAllAsync()
        {
            Thread x = new Thread(UpdateAll);
            x.SetApartmentState(ApartmentState.STA);
            x.Start();

        }
        
        public static FileListItem GetAllDetails(FileListItem cur)
        {
            FileListItem ret = cur;

            if (IsA(ret.Extension, Settings.Default.MusicExtensions))
            {
                ret.Params = MusicParams(cur.URL, cur.Title, cur.Params);
            }
            else if (IsA(ret.Extension, Settings.Default.VideoExtensions))
            {
                ret.Params = VideoParams(cur.URL, cur.Title, cur.Params);
            }

            return ret;
        }

        public static void DeepUpdate()
        {
            Form2.Cw("DeepUpdate() Started");
            MusicLibrary.MediaUpdating = true;
            try
            {
                for (int i = 0; i < FilesList.Count; i++)
                {
                    FileListItem c = GetAllDetails(FilesList[i]);
                    if (c != null)
                    {
                        FilesList[i] = c;
                    }
                    //Let it rest
                    Thread.Sleep(10);
                }
            }
            catch(Exception ex)
            {
                new ExHandle(ex);
            }
            

            MusicLibrary.MediaUpdating = false;
            MusicLibrary.MediaUpdated = true;
            Form2.Cw("DeepUpdate() Complete");
        }

        public static List<FileListItem> CheckForFileDuplications(List<FileListItem> clist)
        {
            List<FileListItem> ret = new List<FileListItem>();
            int duplications = 0;

            for (int item = 0; item < clist.Count; item++)
            {
                List<int> Occurences = new List<int>();
                
                FileListItem pool;
                for (int d = 0; d < clist.Count; d++)
                {
                    pool = clist[d];
                    if (pool.URL == clist[item].URL)
                    {
                        Occurences.Add(d);
                    }
                }
                
                if (Occurences.Count == 1 && Occurences[0] != item)
                {
                    Form2.Cw("Flawed coding. Single Occurence did not match the current item position");
                    new LogEvent(LogEventTypes.UnexpectedProblem, "FileList.Cs>CheckForFileDuplications> Flawed coding. Single Occurence did not match the current item position");
                }
                else if (Occurences.Count == 1 && Occurences[0] == item)
                {
                    ret.Add(clist[item]);//All is well, this should happen
                }
                else if(Occurences.Count > 1)
                {
                    duplications++;

                    if (Occurences[Occurences.Count-1] == item)
                    { ret.Add(clist[item]); }
                    else
                    { 
                        //Wait for the last one to occur
                    }
                }
                else
                {
                    Form2.Cw("Flawed coding. Checking for duplications of an item that does not appear to exist");
                    new LogEvent(LogEventTypes.UnexpectedProblem, "FileList.Cs>CheckForFileDuplications> Flawed coding. Checking for duplications of an item that does not appear to exist. Variables -> item : " + item+ " Occurences : " + Occurences.Count + " Total Duplications : " + duplications + " Total list size : " + clist.Count);
                }
            }

            if (duplications != 0)
            {
                MusicLibrary.MediaUpdating = true;
                new LogEvent(LogEventTypes.UnexpectedProblem, "FileList.Cs>CheckForFileDuplications> " + duplications + " file duplications detected and removed. Original filelist size was " + clist.Count + " items, the current filelist size is " + ret.Count + " items.");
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
                        Form2.Cw("Error Loading file list database on line: " + ln + ". Checksum failed. Only "+data.Count()+" Params.");
                    }
                    ln++;
                }

                try { FilesList = NewList; Loaded = true; }
                catch (Exception ex) 
                { FilesList = new List<FileListItem>(); Form2.Say("I failed to merge my files list database to my active list of files. " + ex.Message); }

                if (Settings.Default.UpdateFileListOnStartUp)
                { UpdateAllAsync(); }
            }
            else
            {
                Form2.Say("I cannot seem to locate my file list database, I will perform a rescan of all files");
                new LogEvent(LogEventTypes.FileMissing, Settings.Default.SettingsFolder + FileName);
                UpdateAll();
            }
        }

        public static void Save()
        {
            string SaveTo = "";
            try
            {
                for (int nx = 0; nx < FL.FilesList.Count; nx++)
                {
                    FileListItem g = FL.FilesList[nx];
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
                        SaveTo += "\n"+
                            g.Title + Seperator
                            + g.URL + Seperator
                            + g.Extension + Seperator
                            + Convert.ToString(g.Calls) + Seperator
                            + Convert.ToString(g.Enabled) + Seperator
                            + g.Params;
                    }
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
            else { Form2.Cw("GetParam('"+source+"', '"+ParamInChevros+"') Param Not Found"); return ""; }
        }

        public static string SetParam(string source, string ParamInChevrons, string data)
        {
            if(IsA(data, FileListItem.Param.AllParams))
            {
                data = data.ToLower();
            }
            
            string ret = "";
            if (source.Contains(ParamInChevrons))
            {
                string[] sep = source.Split(new string[] { ParamInChevrons}, StringSplitOptions.None);

                if(sep.Count() == 3)
                {
                    ret = sep[0];
                    ret += ParamInChevrons;
                    ret += data;
                    ret += ParamInChevrons;
                    ret += sep[2];
                    
                    return ret;
                }
                else if (sep.Count() > 3)
                {
                    Form2.Cw("\nParamerter has been repeated. \nParam: '" + ParamInChevrons + "'. \nSource: '" + source + "'. \nData '" + data + "'.");

                    ret = "";
                    
                    foreach (string paramS in FileListItem.Param.AllParams)
                    {
                        if(paramS!= ParamInChevrons && source.Contains(paramS))
                        {
                            ret += paramS + GetParam(source, paramS) + paramS;
                        }
                    }
                    
                    new LogEvent(LogEventTypes.ActiveDatabaseIntegrityError, FileName + "> FileList.SetParam> Source contained the ParamInChevrons however when the string was split it was more than 3. As a param split should. User was not told. Params was extracted and rebuilt.");
                    ret += ret + ParamInChevrons + data + ParamInChevrons;
                    Form2.Cw("Repeated input : '" + source + "'\nCorrected output : " + ret);
                    return ret;
                }
                else
                {
                    source = source.Replace(ParamInChevrons, "");
                    Form2.Say("While editing a songs parameters in my file list database, a checksum failed indicating data corruption. The problem is being fixed");
                    new LogEvent(LogEventTypes.ActiveDatabaseIntegrityError,FileName + "> FileList.SetParam> Source contained the ParamInChevrons however when the string was split it was less than 3. As a param split should. User was told.");
                }
            }

            ret += source + ParamInChevrons + data + ParamInChevrons;
            return ret;
        }
        
        public static string MusicParams(string URL, string CurrentSongTitle, string OriginalParams)
        {
            try
            {
                TagLib.File tg;
                WMPLib.IWMPMedia sFile;
                
                string ret = OriginalParams;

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

                        Player.Dispose();
                    }
                    catch (Exception ex)
                    {
                        ///new NB(ex.Message + "\r\n" + URL, "Exceptions loading song data.");
                        new LogEvent(LogEventTypes.ErrorLoadingMediaData, "Double exception: " + ex.Message + "\r\n\r\nPath : '"+URL+"'");
                        return FileListItem.Param.Corrupted + "True" + FileListItem.Param.Corrupted;
                    }
                }

                if (l / 60 > 60)
                {
                    s_Length = TimeFormat(l / 3600) +
                        ":" + TimeFormat(l / 60 - (l / 3600) * 60) +
                        ":" + TimeFormat(l - (l / 60) * 60);
                }
                else
                {
                    s_Length = TimeFormat(l / 60) +
                        ":" + TimeFormat(l - (l / 60) * 60);                    
                }

                if (s_Title == "" && CurrentSongTitle != "")
                {
                    s_Title = CurrentSongTitle;
                }
                else if (s_Title == "" && CurrentSongTitle == "")
                {
                    s_Title = GetParam(OriginalParams, "<Title>");
                    if (s_Title == "") { s_Title = Path.GetFileNameWithoutExtension(URL); }
                }

                if (s_Artist == null || s_Artist == "")
                {
                    foreach(string sep in ArtistSeperators)
                    {
                        string fln = Path.GetFileNameWithoutExtension(URL);

                        if (s_Title != null && s_Title.Contains(sep))
                        {
                            string[] parts = s_Title.Split(new string[] { sep }, StringSplitOptions.None);
                            if(parts.Count() == 2)
                            {
                                s_Artist = parts[0];
                                s_Title = parts[1];
                            }
                        }                        
                        else if(fln.Contains(sep))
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

                if (s_Title == "" && CurrentSongTitle != "")
                {
                    s_Title = CurrentSongTitle;
                }
                else if (s_Title == "" && CurrentSongTitle == "")
                {
                    s_Title = GetParam(OriginalParams, "<Title>");
                    if (s_Title == "") { s_Title = Path.GetFileNameWithoutExtension(URL); }
                }

                s_Title = FL.SetMediaTitleFromTitle(s_Title);

                if (s_Artist != null && s_Artist != "")
                {
                    if (FL.CountOccurences(s_Title, " - ") == 1)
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
                    else if (s_Title.Contains(s_Artist) && s_Title.Contains(" - ") && FL.CountOccurences(s_Title, " - ") == 1)
                    {
                        s_Artist = s_Title.Split(new string[] { " - " }, StringSplitOptions.None)[0];
                    }
                    else if (s_Title.Contains(s_Artist) && s_Title.Contains("-") && FL.CountOccurences(s_Title, "-") == 1)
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
                        Form2.Cw("Artist set from folder: " + s_Artist + "\t\t\t" + s_Artist + " - " + s_Title);
                    }
                    catch (Exception ex)
                    {
                        new ExHandle(ex);
                        Form2.Cw("Error URL: " + URL);
                        s_Artist = GetParam(OriginalParams, "<Artist>");
                    }
                }

                if(s_Title.Contains(s_Artist))
                {
                    s_Title = s_Title.Replace(s_Artist, "");

                    foreach (string sep in ArtistSeperatorsExtra)
                    {
                        if(s_Title.StartsWith(sep))
                        {
                            s_Title = s_Title.Remove(0, sep.Length);
                        }
                        else if(s_Title.EndsWith(sep))
                        {
                            s_Title = s_Title.Remove(s_Title.Length-sep.Length, sep.Length);
                        }
                    }
                }

                bool errTitle = false;
                bool errArt = false;

                //<Title>
                if (s_Title != "")
                {
                    ret = SetParam(ret, FileListItem.Param.Title, s_Title);
                } else { errTitle = true; }
                //<Artist>
                if (s_Artist != "")
                {
                    ret = SetParam(ret, FileListItem.Param.Artist, s_Artist);
                } else { errArt = true; }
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
                    Form2.Cw("Artist failed but not title : " + URL + "\tTitle : " + s_Title);
                }
                else if(errTitle && errArt)
                {
                    Form2.Cw("Artist and title failed : " + URL);
                }

                return ret;
            }
            catch (Exception ex)
            {
                new ExHandle(ex);
            }
            return OriginalParams;
        }

        public static string VideoParams(string URL, string CurrentVideoTitle, string OriginalParams)
        {
            try
            {
                WMPLib.IWMPMedia sFile;

                string ret = OriginalParams;

                string s_Title = "";
                string s_Length = "";
                int l = 0;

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
                    l = (int)Player.Ctlcontrols.currentItem.duration;

                    Player.Dispose();
                }
                catch (Exception ex)
                {
                    new NB(ex.Message + "\r\n" + URL, "Exceptions loading video data.");
                }
                

                if (l / 60 > 60)
                {
                    s_Length = TimeFormat(l / 3600) +
                        ":" + TimeFormat(l / 60 - (l / 3600) * 60) +
                        ":" + TimeFormat(l - (l / 60) * 60);
                }
                else
                {
                    s_Length = TimeFormat(l / 60) +
                        ":" + TimeFormat(l - (l / 60) * 60);
                }

                if (s_Title == "" && CurrentVideoTitle != "")
                {
                    s_Title = CurrentVideoTitle;
                }
                else if (s_Title == "" && CurrentVideoTitle == "")
                {
                    s_Title = GetParam(OriginalParams, "<Title>");
                    if (s_Title == "") { s_Title = Path.GetFileNameWithoutExtension(URL); }
                }

                s_Title = FL.SetMediaTitleFromTitle(s_Title);

                //<Title>
                if (s_Title != "")
                {
                    ret = SetParam(ret, FileListItem.Param.Title, s_Title);
                }
                //<Length>
                if (s_Length != "" || s_Length != "0:0:0")
                {
                    ret = SetParam(ret, FileListItem.Param.Length, s_Length);
                }

                return ret;
            }
            catch (Exception ex)
            {
                new ExHandle(ex);
            }
            return OriginalParams;
        }
    }
}
