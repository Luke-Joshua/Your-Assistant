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
    public partial class GetTextForm : Form
    {
        public string Result = "";
        public string OkButtonText = "Done";

        public GetTextForm(Control Parent)
        {
            InitializeComponent();

            int x = 0;
            int y = 0;


            if (Cursor.Position.X > Screen.GetBounds(Parent).X / 2)
            {
                x = Cursor.Position.X - 15;
            }
            else
            {
                x = Cursor.Position.X - 15 - this.Width;
            }

            if (Cursor.Position.Y > Screen.GetBounds(Parent).Y / 2)
            {
                y = Cursor.Position.Y - 15;
            }
            else
            {
                y = Cursor.Position.Y + 15;
            }           

            this.Location = new Point(x, y);
        }

        private void TextBox1_TextChanged(object sender, EventArgs e)
        {
            if(textBox1.Text.EndsWith("\n"))
            {
                this.DialogResult = DialogResult.OK; 
            }
            else
            { Result = textBox1.Text; }
            
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            Result = textBox1.Text;
            this.DialogResult = DialogResult.OK;
        }

        private void GetTextForm_Load(object sender, EventArgs e)
        {
            textBox1.Text = Result;
            button1.Text = OkButtonText;
        }
    }
}
