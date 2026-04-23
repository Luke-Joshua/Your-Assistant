using System;
using System.Collections.Generic;
using System.IO;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Your_AI
{
    public partial class EIS_Editor : Form
    {
        string Documentation = "";
        
        bool Edited;

        public EIS_Editor()
        {
            InitializeComponent();
            PB_Logo.Image = Form2.RenderAnySize(Your_AI.Properties.Resources.icons8_code_file_96);
            this.Show();
        }

        public EIS_Editor(string script)
        {
            InitializeComponent();
            PB_Logo.Image = Form2.RenderAnySize(Your_AI.Properties.Resources.icons8_code_file_96);

            if (File.Exists(script))
            {
                TB_Code.Text = File.ReadAllText(script);
                Edited = false;
            }
            else
            {
                TB_Code.Text = script;
                Edited = false;
            }
            this.Show();
        }

        void CheckSave()
        {
            try
            {
                if (Edited)
                {
                    if (MessageBox.Show(this.Owner,"Would you like to save changes?", "Save EIS file?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        SaveFile();
                    }
                }
            }
            catch (Exception ex)
            {
                new ExHandle(ex, "Failure prompting file save, ", false, true);
            }
        }

        void SaveFile()
        {
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    File.WriteAllText(saveFileDialog1.FileName, TB_Code.Text);
                    Edited = false;
                }
                catch (Exception ex)
                {
                    new ExHandle(ex, "Exception when attempting to save script, ", false, true);
                }
            }
        }

        private void BTN_Run_Click(object sender, EventArgs e)
        {
            try
            {
                List<Bug> Bugs = new EIS_Viewer(TB_Code.Text).Bugs;

                if (Bugs.Count > 0)
                {
                    List<string[]> Data = new List<string[]>();
                    foreach (Bug b in Bugs)
                    {
                        Data.Add(new string[] { b.Line.ToString(), b.Error, b.Document });
                    }

                    new ListForm(false, Bugs.Count + " bugs reported", null, new string[] { "No.", "Bug", "Path" }, Data).Show();
                }
            }
            catch (Exception ex)
            {
                new ExHandle(ex, "Exception when attempting to run script, ", false, true);
            }
        }

        private void BTN_Save_Click(object sender, EventArgs e)
        {
            SaveFile();
        }

        private void BTN_Open_Click(object sender, EventArgs e)
        {
            try
            {
                CheckSave();

                if (openFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    TB_Code.Text = File.ReadAllText(openFileDialog1.FileName);
                    Edited = false;
                }
            }
            catch (Exception ex)
            {
                new ExHandle(ex, "Exception when attempting to open script file, ", false, true);
            }
        }

        private void EIS_Editor_FormClosing(object sender, FormClosingEventArgs e)
        {
            CheckSave();
            if (!Form2.ImLoaded) { Environment.ExitCode = 0; Environment.Exit(0); Application.Exit(); }
        }

        private void TB_Code_TextChanged(object sender, EventArgs e)
        {
            Edited = true;
        }

        private void LL_Documentation_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            new EIS_Viewer(Documentation);
        }

        private void LL_Variables_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Vars.ShowVariablesForm();
        }

        private void EIS_Editor_ResizeEnd(object sender, EventArgs e)
        {
            TB_Code.Size = new Size(P_FullPanel.Width - 24, P_FullPanel.Size.Height - 88);
        }
    }
}
