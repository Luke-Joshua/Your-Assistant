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
    public partial class EventsViewer : Form
    {
        public EventsViewer()
        {
            InitializeComponent();

            List<LoggedEvent> logs = new List<LoggedEvent>();

            logs = LogEvent.Events();
            
            foreach(LoggedEvent log in logs)
            {
                DGV_Events.Rows.Add(log.Time, log.Date, log.Event, log.Message);
            }

            this.WindowState = FormWindowState.Normal;
            this.Visible = true;
            this.Show();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void DGV_Events_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            TB_DateTime.Text = DGV_Events.SelectedRows[0].Cells[0].Value.ToString() + " - " + DGV_Events.SelectedRows[0].Cells[1].Value.ToString() + " - " + DGV_Events.SelectedRows[0].Cells[2].Value.ToString();

            TB_Message.Text = DGV_Events.SelectedRows[0].Cells[3].Value.ToString();
        }
    }
}
