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
    public partial class TypeInCommand : Form
    {
        public TypeInCommand()
        {
            InitializeComponent();

            foreach(Cmd cphrase in Form1.OperationalCommands)
            {
                string[] Items = cphrase.CommandPhrase.Split(new string[] { "|" }, StringSplitOptions.RemoveEmptyEntries);

                foreach(string phrase in Items)
                {
                    CB_Input.AutoCompleteCustomSource.Add(Cmd.RemoveVars(phrase));
                    CB_Input.Items.Add(Cmd.RemoveVars(phrase));
                }                
            }

            this.Show();
        }

        private void BTN_Go_Click(object sender, EventArgs e)
        {
            string input = CB_Input.Text;

            Form1.Cw("Typed In command> " + input);

            int wait = 0;
            while (!Form1.LastCommand[Form1.CurrentCommandIndexer].Called)
            {
                if (wait == 30)
                {
                    Form1.Say("This Computer appears to be running slowly");
                    Form1.CommandDealer(input, 100, 1, Form1.CurrentCommandIndexer);
                }
                Thread.Sleep(50);
                wait++;
            }

            Form1.LastCommand.Add(new CalledCommand(input, 100));
            Form1.CurrentCommandIndexer++;

            //Thread CmdHandler = new Thread(CommandReciever);
            Form1.LastCommand[Form1.CurrentCommandIndexer].Thrd = new Thread(Form1.CommandReciever);
            Form1.LastCommand[Form1.CurrentCommandIndexer].Thrd.Start();

            CB_Input.Text = "";
            Focus();
            CB_Input.Focus();
        }

        private void CB_Input_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void CB_Input_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar == 13)
            {
                BTN_Go_Click(null, null);
            }
        }

        private void TypeInCommand_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BTN_Go_Click(null, null);
            }
        }
    }
}
