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
        List<string> AllCommands = new List<string>();

        public TypeInCommand()
        {
            InitializeComponent();

            foreach(Cmd cphrase in Form2.OperationalCommands)
            {
                string[] Items = cphrase.CommandPhrase.Split(new string[] { "|" }, StringSplitOptions.RemoveEmptyEntries);

                foreach(string phrase in Items)
                {
                    AllCommands.Add(Cmd.RemoveVars(phrase));
                }                
            }
            ShowAllSuggestions();
            this.Show();
        }

        private void TB_Command_TextChanged(object sender, EventArgs e)
        {
            Text = "Type In Command And Press Enter";

            if (TB_Command.Text.Contains("\r\n"))
            {
                string input = TB_Command.Text.Replace("\r\n", "");

                bool Found = false;
                foreach (string r in AllCommands)
                {
                    if (!Found)
                    {
                        if (input == r)
                        {
                            Found = true;
                        }
                        else if (r.ToLower() == input.ToLower())
                        {
                            input = r;
                            Found = true;
                        }
                    }
                }


                if (!Found)
                {
                    if (LB_Suggestions.Items.Count > 0 && input.Trim() != "")
                    {
                        input = LB_Suggestions.Items[0].ToString();
                    }
                    else
                    {
                        TB_Command.Text = input;
                        Text = "Command Unrecognised";
                        return;
                    }
                }

                Form2.Cw("Typed In command> " + input);

                int wait = 0;
                while (!Form2.LastCommand[Form2.CurrentCommandIndexer].Called)
                {
                    if (wait == 30)
                    {
                        Form2.Say("This Computer appears to be running slowly");
                        Form2.CommandDealer(input, 100, 1, Form2.CurrentCommandIndexer);
                    }
                    Thread.Sleep(50);
                    wait++;
                }

                Form2.LastCommand.Add(new CalledCommand(input, 100));
                Form2.CurrentCommandIndexer++;

                //Thread CmdHandler = new Thread(CommandReciever);
                Form2.LastCommand[Form2.CurrentCommandIndexer].Thrd = new Thread(Form2.CommandReciever);
                Form2.LastCommand[Form2.CurrentCommandIndexer].Thrd.Start();

                TB_Command.Text = "";
                Focus();
                TB_Command.Focus();
            }
            else if (TB_Command.Text.Contains("\t"))
            {
                TB_Command.Text = LB_Suggestions.Items[0].ToString();
            }
            else if (TB_Command.Text == "")
            {
                ShowAllSuggestions();
            }
            else
            {
                LB_Suggestions.Items.Clear();

                foreach(string r in AllCommands)
                {
                    if (r.ToLower().StartsWith(TB_Command.Text.ToLower()))
                    {
                        LB_Suggestions.Items.Add(r);
                    }
                }

                if (LB_Suggestions.Items.Count == 0)
                {
                    foreach (string r in AllCommands)
                    {
                        if (r.ToLower().Contains(TB_Command.Text.ToLower()))
                        {
                            LB_Suggestions.Items.Add(r);
                        }
                    }
                }
            }
        }

        void ShowAllSuggestions()
        {
            LB_Suggestions.Items.Clear();
            LB_Suggestions.Items.AddRange(AllCommands.ToArray());
        }

        private void LB_Suggestions_SelectedIndexChanged(object sender, EventArgs e)
        { 
            TB_Command.Text = LB_Suggestions.SelectedItem.ToString();
            TB_Command.Focus();
        }
    }
}
