using System;
using System.Collections.Generic;
using System.IO;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Your_AI
{
    public partial class VideoPlayer : Form
    {
        public VideoPlayer(string URL)
        {
            if (!File.Exists(URL))
            {
                return;
            }
            InitializeComponent();
            axWindowsMediaPlayer1.URL = URL;
            this.Show();
            axWindowsMediaPlayer1.Ctlcontrols.play();
        }
    }
}
