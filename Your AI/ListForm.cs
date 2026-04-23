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
    public partial class ListForm : Form
    {
        ThreadStart SettingsButtonAction;
        public List<string[]> Result = null;
        void LoadControls(bool AutoShow, string Title, Icon Ico, ThreadStart SettingsAction, string[] Columns, List<string[]> Items, int SortColumn, bool ShowDone)
        {
            InitializeComponent();
            this.Text = Title;
            L_Title.Text = Title;

            DGV_L.AllowUserToResizeColumns = true;

            if (Icon != null)
            {
                this.Icon = Ico;
            }
            SettingsButtonAction = SettingsAction;
            if(SettingsAction == null)
            {
                BTN_Settings.Enabled = false;
                BTN_Settings.Visible = false;
            }

            for(int c = 0; c < Columns.Length; c++)
            {
                DGV_L.Columns.Add(Columns[c], Columns[c]);

                if (c == 1)
                {
                    DGV_L.Columns[c].MinimumWidth = 50;
                    DGV_L.Columns[c].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                }
                else
                {
                    DGV_L.Columns[c].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                }
            }

            for(int x = 0; x < Items.Count; x++)
            {
                DGV_L.Rows.Add(Items[x]);
            }


            if (SortColumn >= 0 && SortColumn < Columns.Length)
            {
                DGV_L.Sort(DGV_L.Columns[SortColumn], ListSortDirection.Ascending);
            }
            else
            {
                DGV_L.Sort(DGV_L.Columns[0], ListSortDirection.Ascending);
            }

            if (!ShowDone)
            {
                iTalk_Icon_Tick1.Visible = true;
                BTN_Settings.Visible = true;
            }

            if (AutoShow)
            {
                Form2.ShowForms.Add(this);
            }
            else
            {
                DGV_L.AllowUserToAddRows = true;
                DGV_L.AllowUserToDeleteRows = true;
                DGV_L.EditMode = DataGridViewEditMode.EditOnEnter;
                DGV_L.ReadOnly = false;
            }
        }

        public ListForm(string Title, Icon Ico, ThreadStart SettingsAction, string[] Columns, List<string[]> Items, int SortColumn, bool ShowDone)
        {
            LoadControls(true, Title, Ico, SettingsAction, Columns, Items, SortColumn, ShowDone);
        }

        public ListForm(bool AutoShow, string Title, Icon Ico, ThreadStart SettingsAction, string[] Columns, List<string[]> Items, int SortColumn, bool ShowDone)
        {
            LoadControls(AutoShow, Title, Ico, SettingsAction, Columns, Items, SortColumn, ShowDone);
        }

        public ListForm(bool AutoShow, string Title, ThreadStart SettingsAction, string[] Columns, List<string[]> Items)
        {
            LoadControls(AutoShow, Title, null, SettingsAction, Columns, Items, 0, false);
        }

        public ListForm(string Title, ThreadStart SettingsAction, string[] Columns, List<string[]> Items)
        {
            LoadControls(true, Title, null, SettingsAction, Columns, Items, 0, false);
        }

        public ListForm(string Title, ThreadStart SettingsAction, List<string[]> Items)
        {
            int Cols = 0;
            for (int r = 0; r < Items.Count; r++)
            {
                int cur = Items[r].Length;

                if(cur > Cols) { Cols = cur; }
            }

            List<string> Columns = new List<string>();

            for(int c = 0; c < Cols; c++)
            {
                Columns.Add("Column " + c);
            }

            LoadControls(true, Title, null, SettingsAction, Columns.ToArray(), Items, 0, false);
        }

        public ListForm(bool AutoShow, string Title, ThreadStart SettingsAction, List<string[]> Items, bool ShowDone)
        {
            int Cols = 0;
            for (int r = 0; r < Items.Count; r++)
            {
                int cur = Items[r].Length;

                if (cur > Cols) { Cols = cur; }
            }

            List<string> Columns = new List<string>();

            for (int c = 0; c < Cols; c++)
            {
                Columns.Add("Column " + c);
            }

            LoadControls(AutoShow, Title, null, SettingsAction, Columns.ToArray(), Items, 0, ShowDone);
        }

        private void ListForm_ResizeEnd(object sender, EventArgs e)
        {
            DGV_L.Size = new Size(P_FullPanel.Width - 24, P_FullPanel.Size.Height - 49);
            BTN_Settings.Location = new Point(P_FullPanel.Width - 37, BTN_Settings.Location.Y);
            iTalk_Icon_Tick1.Location = new Point(BTN_Settings.Location.X - (BTN_Settings.Width * 2) - 5, BTN_Settings.Location.Y);
        }

        private void BTN_Settings_Click(object sender, EventArgs e)
        {
            new Thread(SettingsButtonAction).Start();
        }

        private void ITalk_Icon_Tick1_Click(object sender, EventArgs e)
        {
            DGV_L.EndEdit();
            DGV_L.Update();

            Result = new List<string[]>();
            List<string> row;

            for (int r = 0; r < DGV_L.RowCount-1; r++)
            {
                if (DGV_L.Rows[r].Cells[0].Value != null)
                {
                    row = new List<string>();
                    for (int c = 0; c < DGV_L.Rows[r].Cells.Count; c++)
                    {
                        if(DGV_L.Rows[r].Cells[c].Value != null)
                        { row.Add(DGV_L.Rows[r].Cells[c].Value.ToString()); }
                        
                    }
                    Result.Add(row.ToArray());
                }                
            }
            this.DialogResult = DialogResult.OK;
        }
    }
}
