using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Windows.Input;
using System.Linq;
using System.Text;
using Your_AI.Properties;
using System.Windows.Forms;

namespace Your_AI
{
    public partial class DevForm : Form
    {
        public static string OutPut = "";
        string SetSaid = "";
        string SetHeard = "";


        public DevForm()
        {
            InitializeComponent();
            Timer1.Start();
        }

        private void TB_CommandInput_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if(e.KeyData == Keys.Enter)
            {
                string command = TB_CommandInput.Text;
                TB_CommandInput.Text = "";


                //Do Command...
            }
        }

        private void Timer1_Tick(object sender, EventArgs e)
        {
            if(TB_Output.Text != OutPut)
            {
                TB_Output.Text = OutPut;
            }
            
            if(SetHeard!= Form1.LastAudioInput)
            {
                TB_Dialog.Text += "\r\nUser : " + Form1.LastAudioInput;
                SetHeard = Form1.LastAudioInput;
            }

            if (SetSaid != Form1.LastSaid)
            {
                TB_Dialog.Text += "\r\n" + Settings.Default.MyName + " : " + Form1.LastSaid;
                SetSaid = Form1.LastSaid;
            }
        }
    }
}
