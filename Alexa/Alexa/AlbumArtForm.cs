using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Your_AI
{
    public partial class AlbumArtForm : Form
    {
        public AlbumArtForm(Image Art)
        {
            InitializeComponent();
            try
            {
                this.BackgroundImage = Art;
                this.Size = new Size(Art.Width + 2, Art.Height + 31);
                this.Show();
            }
            catch(Exception ex)
            {
                new ExHandle(ex, true);
            }
        }
    }
}
