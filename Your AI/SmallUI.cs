using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Your_AI
{
    public partial class SmallUI : Form
    {
        public SmallUI()
        {
            InitializeComponent();
        }

        private void SmallUI_Load(object sender, EventArgs e)
        {
            Random r = new Random();
            int SectorCount = 8;

            CircleSections s = new CircleSections()
            {
                SweepAngle = 30,
                StartAngle = 0,
                SweepThickness = 125,
                Color1 = Color.FromArgb( 20, 20, 0 * (255 / SectorCount)),
                Color2 = Color.FromArgb( r.Next(0, 250), r.Next(10, 255), r.Next(5, 245)),
                Item = global::Your_AI.Properties.Resources.icons8_pause_100,
                Text = "A",
            };
            circleUI1.Sections.Add(s);

            s = new CircleSections()
            {
                SweepAngle = 50,
                StartAngle = 35,
                SweepThickness = r.Next(50, 85),
                Color1 = Color.FromArgb( 20, 20, 1 * (255 / SectorCount)),
                Color2 = Color.FromArgb( r.Next(0, 250), r.Next(10, 255), r.Next(5, 245)),
                Item = global::Your_AI.Properties.Resources.icons8_add_to_database_48,
                Text = "B",
            };
            circleUI1.Sections.Add(s);

            s = new CircleSections()
            {
                SweepAngle = 30,
                StartAngle = 90,
                SweepThickness = r.Next(50, 85),
                Color1 = Color.FromArgb( 20, 20, 2 * (255 / SectorCount)),
                Color2 = Color.FromArgb( r.Next(0, 250), r.Next(10, 255), r.Next(5, 245)),
                Item = global::Your_AI.Properties.Resources.DictationPNG,
                Text = "C",
            };
            circleUI1.Sections.Add(s);

            s = new CircleSections()
            {
                SweepAngle = 55,
                StartAngle = 285,
                SweepThickness = 80,
                Color1 = Color.FromArgb( 20, 20, 3 * (255 / SectorCount)),
                Color2 = Color.FromArgb( r.Next(0, 250), r.Next(10, 255), r.Next(5, 245)),
                Item = global::Your_AI.Properties.Resources.icons8_close_window_48,
                Text = "D",
            };
            circleUI1.Sections.Add(s);

            s = new CircleSections()
            {
                SweepAngle = 80,
                StartAngle = 145,
                SweepThickness = 85,
                Color1 = Color.FromArgb( 20, 20, 4 * (255 / SectorCount)),
                Color2 = Color.FromArgb( r.Next(0, 250), r.Next(10, 255), r.Next(5, 245)),
                Item = global::Your_AI.Properties.Resources.icons8_database_administrator_48,
            Text = "E",
            };
            circleUI1.Sections.Add(s);
        }
    }
}
