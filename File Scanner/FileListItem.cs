using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace File_Scanner
{
    public class FileListItem
    {
        public string URL;
        public string Title;
        public string Extension;
        private int _Calls;
        public int Calls { get { return _Calls; } set { if (value < int.MaxValue - 1) { _Calls = value; } else { _Calls = int.MaxValue - 1000; } } }
        public bool Enabled;
        public string Params;

        public static class Param
        {
            public static string OverRideTitle = "<TitleO>";
            public static string Title = "<Title>";
            public static string OverRideArtist = "<ArtistO>";
            public static string Artist = "<Artist>";
            public static string Length = "<Length>";
            public static string BPM = "<BPM>";
            public static string Image = "<Image>";
            public static string ILikeThis = "<ILikeThis>";
            public static string Rating = "<Rating>";

            public static string[] AllParams = new string[] { OverRideTitle, Title, OverRideArtist, Artist, Length, BPM, Image, ILikeThis, Rating };
        }

        public FileListItem()
        {
            URL = "";
            Title = "";
            Extension = "";
            Calls = 0;
            Enabled = true;
            Params = "";
        }

        public FileListItem(string Path, string _Title, string _Extension, int calls, bool enabled, string _Params)
        {
            URL = Path;
            Title = _Title;
            Extension = _Extension;
            Calls = calls;
            Enabled = enabled;
            Params = _Params;
        }

        public string GetParam(string ParamInChevrons)
        {
            if (Params.Contains(ParamInChevrons))
            {
                return Params.Split(new string[] { ParamInChevrons }, StringSplitOptions.None)[1];
            }
            else { return ""; }
        }

        public void SetParam(string ParamInChevrons, string data)
        {
            Params = File_Scanner.SetParam(Params, ParamInChevrons, data);
        }
    }
}
