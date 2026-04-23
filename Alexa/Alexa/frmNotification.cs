using System;
using Your_AI.Properties;
using System.Drawing;
using System.IO;
using System.Diagnostics;
using System.Threading;
using System.Windows.Forms;

namespace Your_AI
{
    public partial class Form_Notification : Form
    {
        public string Msg = "";
        public string Title = Settings.Default.MyName;
        public ThreadStart Action = null;
        public string URL = "";
        public Image Img = Your_AI.Properties.Resources.Icon;
        private int cd = 8;
        bool FirstTimerLoop = true;
        public int CountDown { get { return cd; } set { cd = value; } }

        public Form_Notification(string _Title, string _Message, ThreadStart _Action, string _Url, Image _Icon, int pos)
        {
            InitializeComponent();
            this.Location = new Point(Screen.PrimaryScreen.Bounds.Width - (this.Width + 5), 5);

            CountDown = Settings.Default.NB_FloatTime;
            Title = _Title;
            Msg = _Message;
            Action = _Action;
            URL = _Url;
            if (_Icon != null)
            { PB_Icon.BackgroundImage = _Icon; PB_Icon.ImageAlign = ContentAlignment.MiddleCenter;  PB_Icon.BackgroundImageLayout = ImageLayout.Stretch; }
            else
            { PB_Icon.BackgroundImage = Your_AI.Properties.Resources.Image; }
            L_Title.Text = _Title;
            L_Message.Text = _Message;
            PB_Icon.Image = _Icon;

            this.Location = new Point(Location.X, pos);

            this.Show();
            Form1.Cw("NOTIFICATION BOX LOADED");
            timer1.Start();
        }

        private void FrmNotification_Click(object sender, EventArgs e)
        {
            ClickHandler();
        }

        private void BTN_Close_Click(object sender, EventArgs e)
        {
            CountDown = 1;
        }

        private bool ClickHandler()
        {
            CountDown = 1;
            try
            {
                if (Action != null) {CountDown = 1; new Thread(Action).Start(); return true; }
                else if (File.Exists(URL)) { Process.Start(URL); return true; }
                else if (URL != "") { new NB("The file : " + URL + "\r\n\r\nDoes not exists.", "Missing File"); new LogEvent(LogEventTypes.FileMissing, URL); return true; }
                else { }
            }
            catch (Exception ex)
            {
                new ExHandle(ex);
                new NB("Exception Thrown: " + ex.Message, "Notification Box Execution Failure");
            }
            return false;
        }

        private void L_Message_Click(object sender, EventArgs e)
        {
            ClickHandler();
        }

        private void PB_Icon_Click(object sender, EventArgs e)
        {
            ClickHandler();
        }

        private void L_Title_Click(object sender, EventArgs e)
        {
            ClickHandler();
        }

        private void Timer1_Tick(object sender, EventArgs e)
        {
            if (FirstTimerLoop)
            {
                FirstTimerLoop = false;
                Form1.Cw("Displaying NB");
            }
            if(CountDown == 1)
            {
                this.Close();
                this.Dispose();
                Form1.Cw("Closing Notification box");
                timer1.Stop();
            }
            CountDown--;
        }
    }
}