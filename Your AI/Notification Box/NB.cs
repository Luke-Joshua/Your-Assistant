using System;
using System.Collections.Generic;
using System.Windows;
using System.Data;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using System.Speech.Recognition;
using System.Speech.Synthesis;
using Your_AI.Properties;

namespace Your_AI
{
    public class NBI
    {
        public string Message = "";
        public string Title = "";
        public string Path = null;
        public Image Icon = null;
        public ThreadStart Action = null;

        public NBI(string _Tit, string _msg, string _Path, Image _Icon, ThreadStart _Action)
        {
            Message = _msg;
            Title = _Tit;
            Path = _Path;
            Icon = _Icon;
            Action = _Action;
        }
    }

    class NB
    {
        public static bool lrun = false;

        private string msg = "";
        private string cap = null;
        private string path = null;
        private Image img = null;
        private ThreadStart ts = null;
        private int t =8;

        public void Mloop()
        {
            Form2.Notifications.Add(new NBI(cap, msg, path, img, ts));
        }

        public NB(string message)
        {
            msg = message;
            new Thread(Mloop).Start();
        }

        public NB(string message, string title)
        {
            msg = message;
            cap = title;
            Mloop();
        }

        public NB(string message, string title, int _time)
        {
            msg = message;
            cap = title;
            t = _time;
            new Thread(Mloop).Start();
        }

        public NB(string message, string title, ThreadStart StartOnClick)
        {
            msg = message;
            cap = title;
            ts = StartOnClick;
            new Thread(Mloop).Start();
        }

        public NB(Image icon, string message, string title, ThreadStart StartOnClick)
        {
            img = icon;
            msg = message;
            cap = title;
            ts = StartOnClick;
            Mloop();
        }

        public NB(Image icon, string message, string title, ThreadStart StartOnClick, int _time)
        {
            img = icon;
            msg = message;
            cap = title;
            ts = StartOnClick;
            t = _time;
            new Thread(Mloop).Start();
        }

        public NB(string message, string title, string url)
        {
            msg = message;
            cap = title;
            path = url;
            new Thread(Mloop).Start();
        }
        
    }
}
