using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Threading;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Drawing;
using AxWMPLib;
using Your_AI.Properties;

namespace Your_AI
{
    class MediaControl
    {
        public static AxWMPLib.AxWindowsMediaPlayer Player = null;

        public const int KeyEventF_ExtentedKey = 1;
        public const int KeyEventF_KeyUp = 0;
        public const int VK_Media_Next_Track = 0xB0;
        public const int VK_Media_Play_Pause = 0xB3;
        public const int VK_Media_Prev_Track = 0xB1;

        public static bool Muted;
        public static bool WasPlaying;
        public static bool WasOtherPlaying;

        public static TagLib.File tg;

        public const int APPCOMMAND_VOLUME_MUTE = 0x80000;
        public const int WM_APPCOMMAND = 0x319;
        public const int APPCOMMAND_MIC_VOLUME_UP = 26 * 65536;
        public const int APPCOMMAND_MIC_VOLUME_ = 25 * 65536;
        public const int APPCOMMAND_MIC_VOLUME_DOWN = 25 * 65536;
        [DllImport("user32.dll")]
        public static extern IntPtr SendMessage(IntPtr hwnd, int Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
#pragma warning disable IDE1006 // Naming Styles
        public static extern void keybd_event(byte virtualKey, byte scanCode, uint flags, IntPtr extraInfo);
#pragma warning restore IDE1006 // Naming Styles

        public static string CurrentSongTitle;
        public static string CurrentSongArtist;
        public static string CurrentSongBPM;
        public static string CurrentSongRating;
        public static Image CurrentSongArt;
        public static bool PlayCalled;
        public static bool Loading;
        private static bool checkaSaid;
        private static bool PeakSaid;
        public static int SkipAtMarker;

        public static bool IsPlaying { get { if (Player == null) { return false; } try { if (Player.playState == WMPLib.WMPPlayState.wmppsPlaying) { return true; } else { return false; } } catch { return false; } } }
        public static bool IsOtherPlaying { get { return true; } }
        public static bool IsAudioPlaying
        {
            get
            {
                if(IsPlaying)
                { return true; }
                else
                { return true; }
                
            }
        }

        public static List<string> SongsLib;
        public static List<string> PlayRecord;
        public static List<string> PlayNext;
        public static bool LibLoaded;
        public static int PRecIndex;

        public static bool Loaded = false;

        public static string NewSongURL
        {
            get
            {
                try
                {
                    CheckA:
                    if (PlayNext.Count != 0)
                    {
                        try
                        {
                            string r = PlayNext[PlayNext.Count - 1];
                            PlayNext.RemoveAt(PlayNext.Count - 1);

                            return r;
                        }
                        catch (Exception ex)
                        {
                            new ExHandle(ex);
                            Form1.Say("I failed to play the next song, " + ex.Message);
                        }
                    }

                    if (FileList.Loaded)
                    {
                        if (LibLoaded)
                        {
                            if (SongsLib.Count() == 0) { Form1.Say("The music library is empty"); return ""; }
                            return SongsLib[Form1.rand.Next(0, SongsLib.Count())];
                        }
                        else
                        {
                            List<string> newmLib = new List<string>();

                            foreach (string exts in Settings.Default.MusicExtensions)
                            {
                                foreach (FileListItem fls in FileList.FilesList)
                                {
                                    if (FileList.CaseCompare(fls.Extension, exts, true) && fls.Enabled) { newmLib.Add(fls.URL); }
                                }
                            }

                            SongsLib = newmLib;
                            LibLoaded = true;

                            if (SongsLib.Count() == 0) { Form1.Say("There are no songs in the music library to play"); LibLoaded = false; return ""; }
                            return SongsLib[Form1.rand.Next(0, SongsLib.Count()-1)];
                        }

                    }
                    else
                    {
                        if (!checkaSaid) { Form1.Say("Just waiting for my file list to load"); checkaSaid = true; }
                        CurrentSongTitle = "Loading Music Library";
                        Thread.Sleep(3000);
                        goto CheckA;
                    }
                }
                catch (Exception ex) 
                {
                    new ExHandle(ex, "An error was thrown while I was deciding which song to play from the music library, ");
                    return "";
                }

            }
        }
        
        public MediaControl()
        {
            Muted = false;
            WasPlaying = false;
            WasOtherPlaying = false;
            PlayCalled = false;
            Loading = false;
            checkaSaid = false;
            PeakSaid = false;

            SongsLib = new List<string>();
            PlayRecord = new List<string>();
            PlayNext = new List<string>();
            LibLoaded = false;

            Player = new AxWindowsMediaPlayer();
            Player.CreateControl();
            Player.Visible = false;
            Player.URL = "";
            Player.PlayStateChange += Player_PlayStateChange;
            Player.settings.volume = Settings.Default.Volume;
            Loaded = true;

            CurrentSongTitle = "";
            CurrentSongArtist = "";
            CurrentSongBPM = "";
            CurrentSongRating = "";
        }

        private void Player_PlayStateChange(object sender, _WMPOCXEvents_PlayStateChangeEvent e)
        {
            Loading = false;
            switch(Player.playState)
            {
                case WMPLib.WMPPlayState.wmppsPlaying:
                    MusicLibrary.MediaUpdating = false;
                    break;
                case WMPLib.WMPPlayState.wmppsMediaEnded:
                    Loading = true;
                    Form1.Cw("Player_PlayStateChange> Playing next song from here(Bad)");
                    Form1.FX_NextTrack = true;
                    break;
                case WMPLib.WMPPlayState.wmppsPaused:                    
                    break;
                case WMPLib.WMPPlayState.wmppsStopped:
                    Form1.Cw("MediaCtrol.Player> wmppsStopped");
                    break;
                case WMPLib.WMPPlayState.wmppsTransitioning:
                    Loading = true;
                    MusicLibrary.MediaUpdating = true;
                    break;
                case WMPLib.WMPPlayState.wmppsReady:
                    break;
                default:
                    Form1.Cw("MediaControl.Player> PlayStateChanged: (" + Player.playState + ") " + Player.playState.ToString());
                    break;
            }
        }

        public static void PlaySuggestedMusic()
        {
            PlayCalled = true;

            //Code a suggestion based off the 30 most frequent song calls

            string url = "";
            Nts:
            url = NewSongURL;

            bool found = false;

            for (int x = 0; x < FileList.FilesList.Count(); x++)
            {
                if (FileList.FilesList[x].URL == url)
                {
                    CurrentSongTitle = FileList.FilesList[x].Title;
                    FileList.FilesList[x].Calls += 1;
                    Form1.SaveFileListOnShutDown = true;
                    found = true;
                    Form1.Say("Let's play " + CurrentSongTitle + "|How about " + CurrentSongTitle + "|Do you feel like " + CurrentSongTitle + "|" + CurrentSongTitle);
                    Player.URL = url;
                    Player.Ctlcontrols.play();
                }
            }

            if (!found) { goto Nts; }
        }

        public static void PlayMusic()
        {
            PlayCalled = true;

            //Code a suggestion based off the 30 most frequent song calls

            string url = NewSongURL;
            Play(url);
        }

        public static void Play(string url)
        {
            try
            {
                if (!File.Exists(url))
                {
                    new NB("The file " + Path.GetFileNameWithoutExtension(url) + " does not exist", "File Missing");
                    Form1.Cw("File does not exist> " + url);
                }
                else if (FileList.CaseCompare(Path.GetExtension(url), Settings.Default.VideoExtensions, true))
                {
                    Process.Start(url);
                    //Handle Video
                }
                else if (FileList.CaseCompare(Path.GetExtension(url), Settings.Default.MusicExtensions, true))
                {
                    Loading = true;

                    CurrentSongTitle = "";
                    SkipAtMarker = 0;

                    PlayCalled = true;
                    bool found = false;

                    PlayRecord.Add(url);

                    PRecIndex = PlayRecord.Count();

                    for (int x = 0; x < FileList.FilesList.Count(); x++)
                    {
                        if (FileList.FilesList[x].URL == url)
                        {
                            Player.URL = url;
                            CurrentSongTitle = FileList.FilesList[x].GetParam(FileListItem.Param.Title);
                            CurrentSongArtist = FileList.FilesList[x].GetParam(FileListItem.Param.Artist);
                            CurrentSongBPM = FileList.FilesList[x].GetParam(FileListItem.Param.BPM) + " BPM";
                            CurrentSongRating = FileList.FilesList[x].GetParam(FileListItem.Param.Rating);

                            FileList.FilesList[x].Calls += 1;
                            Form1.SaveFileListOnShutDown = true;
                            found = true;

                            if (FileList.FilesList[x].Params.Contains("trim::"))
                            {
                                string[] Sepa = { "::" };
                                string[] dats = FileList.FilesList[x].Params.Split(Sepa, StringSplitOptions.None);


                                if (dats.Count() < 3)
                                {
                                    Form1.Say("Trim failed, not enough seperators");
                                    Player.Ctlcontrols.play();
                                }
                                else
                                {
                                    Player.Ctlcontrols.play();
                                    Player.Ctlcontrols.currentPosition = Convert.ToInt32(dats[1]);

                                    SkipAtMarker = Convert.ToInt32(dats[2]);
                                }
                            }
                            else
                            { Player.Ctlcontrols.play(); }

                            FileList.FilesList[x].Calls += 1;
                            
                            string paramas = FileList.MusicParams(Player.URL, FileList.FilesList[x].Title, FileList.FilesList[x].Params);

                            if (paramas != "")
                            { FileList.FilesList[x].Params = paramas; }
                            else
                            { paramas = FileList.FilesList[x].Params; }
                                                        
                            if (FileList.FilesList[x].GetParam(FileListItem.Param.ILikeThis) == "True")
                            {
                                CurrentSongRating = "I Like This. ";
                            }

                            if (FileList.FilesList[x].GetParam(FileListItem.Param.Rating)!= "")
                            {
                                CurrentSongRating += FileList.FilesList[x].GetParam(FileListItem.Param.Rating);
                            }
                            else
                            {
                                CurrentSongRating += "No";
                            }
                            
                            CurrentSongRating += " Star";

                            try
                            {
                                tg = TagLib.File.Create(Player.URL);
                                if(tg.Tag.Pictures.Count()> 0)
                                {
                                    MemoryStream ms = new MemoryStream(tg.Tag.Pictures[0].Data.ToArray());
                                    CurrentSongArt = Image.FromStream(ms);
                                }
                                else
                                {
                                    CurrentSongArt = null;
                                }
                            }
                            catch
                            {
                                //This often crashes so is ignored and when it crashes it often freezes the program
                                CurrentSongArt = null;
                            }

                            new NB(CurrentSongArt, FileList.FilesList[x].GetParam(FileListItem.Param.Title) + "\r\n" + FileList.FilesList[x].GetParam(FileListItem.Param.Artist), "Now Playing", Form1.ShowMusicLibrary);
                        }
                    }

                    if (found)
                    {
                    }
                    else
                    {
                        Player.URL = url;

                        Player.Ctlcontrols.play();
                        CurrentSongTitle = Path.GetFileNameWithoutExtension(url);
                    }

                }
                else
                {
                    Process.Start(url);
                    Form1.Say("I cannot play the file extension '"+Path.GetExtension(url)+"' for " + Path.GetFileNameWithoutExtension(url));
                }
            }
            catch (Exception ex) 
            {
                new ExHandle(ex, "An error occured while playing media, ");
                Loading = false;
            }
        }

        public static void Play()
        {
            if (PlayCalled)
            {
                if (Player.URL != "")
                {
                    Player.Ctlcontrols.play();
                    //Handle song title
                }
                else
                {
                    NextTrack();
                }
            }
            else
            {
                keybd_event(VK_Media_Play_Pause, 0, KeyEventF_ExtentedKey, IntPtr.Zero);
            }            
        }

        public static void Pause()
        {
            if (IsPlaying)
            {
                Player.Ctlcontrols.pause();
                PlayCalled = true;
            }
            else
            {
                keybd_event(VK_Media_Play_Pause, 0, KeyEventF_ExtentedKey, IntPtr.Zero);
            }
            
        }

        public static void NextTrack()
        {
            if (PlayCalled)
            {
                Loading = true;
                string Playt = NewSongURL;
                if (Playt!="")
                {
                    Form1.Title_pos = 0;
                    Play(Playt);
                }
                
            }
            else
            {
                keybd_event(VK_Media_Next_Track, 0, KeyEventF_ExtentedKey, IntPtr.Zero);
            }
        }

        public static void PreviousTrack()
        {
            if (PlayCalled && PRecIndex >= 1)
            {
                PRecIndex -= 1;
                int carry = PRecIndex;
                
                Play(PlayRecord[PRecIndex]);
                PRecIndex = carry;
            }
            else
            {
                keybd_event(VK_Media_Prev_Track, 0, KeyEventF_ExtentedKey, IntPtr.Zero);
            }
            
        }

        public static void Mute()
        {
            try
            {
                if (!Muted)
                {
                    if (IsPlaying)
                    {
                        Pause();
                        WasPlaying = true;
                        WasOtherPlaying = false;
                    }
                    else if (IsOtherPlaying)
                    { WasPlaying = false; WasOtherPlaying = true; }
                    else
                    { WasPlaying = false; WasOtherPlaying = false; }

                    Form1.Voice.SpeakAsyncCancelAll();
                    Form1.Voice.Volume = 0;
                    Form1.StopListening();
                    Muted = true;
                }
                else
                {
                    Form1.Cw("Mute called twice");
                }
            }
            catch (Exception ex) 
            {
                new NB("Failed to mute, " + ex.Message, "Error muting " + Settings.Default.MyName);
            }

        }

        public static void UnMute()
        {
            try
            {
                if (Muted)
                {
                    Form1.Listen();
                    if (WasPlaying)
                    { Play(); }
                    else if(WasOtherPlaying)
                    { keybd_event(VK_Media_Play_Pause, 0, KeyEventF_ExtentedKey, IntPtr.Zero); }
                    Form1.Voice.Volume = Settings.Default.Volume;
                    Muted = false;
                }
                else
                {
                    Form1.Cw("Mute called twice");
                }
            }
            catch (Exception ex) 
            {
                new NB("Failed to unmute, " + ex.Message, "Error unmuting " + Settings.Default.MyName);
            }
        }

        public static void IncreaseVolume()
        {
            try
            {
                if (Player.settings.volume < 90)
                {
                    Player.settings.volume += 10; PeakSaid = false;
                }
                else if (Player.settings.volume <= 95)
                {
                    Player.settings.volume += 5; PeakSaid = false;
                }
                else if (Player.settings.volume < 100)
                {
                    Player.settings.volume += 1; PeakSaid = false;
                }
                else
                {
                    if (!PeakSaid) { Form1.Say("I am already at 100 percent volume"); PeakSaid = true; }
                }
                Settings.Default.Volume = Player.settings.volume; Settings.Default.Save();
            }
            catch (Exception ex) 
            {
                new ExHandle(ex, "Failed to increase volume, ", true, true);
            }
        }

        public static void IncreaseVolume(int amount)
        {
            try
            {
                if (Player.settings.volume + amount <= 100)
                {
                    Player.settings.volume += amount; PeakSaid = false;
                }
                else if (Player.settings.volume + amount > 100)
                {
                    Player.settings.volume = 100; PeakSaid = false;
                }
                Settings.Default.Volume = Player.settings.volume; Settings.Default.Save();
            }
            catch (Exception ex) 
            {
                new ExHandle(ex, "I was unable to increase my volume, ", true, true);
            }
        }

        public static void DecreaseVolume()
        {
            try
            {
                if (Player.settings.volume > 10)
                {
                    Player.settings.volume -= 10; PeakSaid = false;
                }
                else if (Player.settings.volume >= 5)
                {
                    Player.settings.volume -= 5; PeakSaid = false;
                }
                else if (Player.settings.volume > 0)
                {
                    Player.settings.volume -= 1; PeakSaid = false;
                }
                Settings.Default.Volume = Player.settings.volume; Settings.Default.Save();
            }
            catch (Exception ex) 
            {
                new ExHandle(ex, "Failed to decrease volume, ", true, true);
            }
        }

        public static void DecreaseVolume(int amount)
        {
            try
            {
                if (Player.settings.volume - amount >= 0)
                {
                    Player.settings.volume -= amount; PeakSaid = false;
                }
                else if (Player.settings.volume - amount < 0)
                {
                    Player.settings.volume = 0; PeakSaid = false;
                }
                Settings.Default.Volume = Player.settings.volume; Settings.Default.Save();
            }
            catch (Exception ex) 
            {
                new ExHandle(ex, "Failed to decrease volume, ", true, true);
            }
        }

        public static void SetVolume(int amount)
        {
            if(amount < 1) { amount = 0; }
            if(amount > 99) { amount = 100; }
            
            tr:
            try
            {
                if (Loaded) { Player.settings.volume = amount; }
            } catch (Exception ex) { new ExHandle(ex); Thread.Sleep(300); goto tr; }
                       
            Settings.Default.Volume = amount;
            Settings.Default.Save();
        }
    }
}
