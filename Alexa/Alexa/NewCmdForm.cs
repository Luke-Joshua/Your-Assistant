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
    public partial class NewFxCmdForm : Form
    {
        public static string[] Letters;
        public static string[] Numbers;
        bool EditingForm = false;
        Cmd Editing;
        List<Cmd> Acts;
        int actnum = 0;
        int LastActNum = 0;
        //Check Alternates for already existing

        public NewFxCmdForm() { LoadControls(); this.Show(); Editing.ID = Cmd.NewUserCommandID(); Editing.CommandAuther = Cmd.CommandAuthers.User; Text = "Create New Command"; }

        public NewFxCmdForm(Cmd edit)
        {
            LoadControls();

            BTN_AddCommand.Enabled = false;
            BTN_AddCommand.Visible = false;

            BTN_Done.BackColor = BTN_AddCommand.BackColor;
            BTN_Done.Text = "Done";
            BTN_Done.Location = BTN_AddCommand.Location;
            BTN_Done.Size = BTN_AddCommand.Size;

            PX_CommandLine.Location = new Point(0, -1100);
            PX_SendKeys.Location = new Point(0, -1300);
            PX_URL.Location = new Point(0, -1400);
            PX_DateLayout.Location = new Point(0, -1700);
            PX_VirtualKeys.Location = new Point(0, -2200);

            Editing = edit;
            Text = "Edit Command - " + edit.ID;
            EditingForm = true;

            TB_CommandPhrase.Text = Editing.CommandPhrase.Split("|".ToCharArray())[0];
            TB_MinConfidence.Text = Convert.ToString((int)(Editing.MinimumConfidence*100));
            TB_Description.Text = Editing.Desciption;            
            TB_URL.Text = Editing.URL;
            CB_Actions.Text = "";
            CB_Enabled.Checked = Editing.CommandEnabled;
            CB_RequireConfirmation.Checked = Editing.Tags.Contains(Cmd.Tag. PromptAutherisation);

            if (DGV_Actions.Rows.Count != 1)
            { DGV_Actions.Rows.Clear(); }

            string[] alts = Editing.CommandPhrase.Split("|".ToCharArray());
            for (int y = 1; y < alts.Count(); y++)
            {
                DGV_Alternative_Phrases.Rows.Add(alts[y]);
            }

            if (Editing.Action == Cmd.Actions.Multiple)
            {
                Acts = Cmd.Sub_FromBigString(Editing.Param1);

                if (Acts != null)
                {
                    foreach (Cmd a in Acts)
                    {
                        DGV_Actions.Rows.Add(Editing.Action);
                    }

                    TB_Param1_CommandLine.Text = Acts[0].Param1;
                    TB_Param1_CommandLine.Text = Acts[0].Param1;
                    TB_Param1_DateLayout.Text = Acts[0].Param1;
                    TB_Param1_SendKeysCode.Text = Acts[0].Param1;

                    SetPanelNeeds(Acts[0].Action);
                }
                else
                {
                    Form1.Say("Error loading command actions for command, " + Editing.ID + ". " + Cmd.LastError);
                }
            }
            else
            {
                DGV_Actions.Rows.Add(Editing.Action);

                Acts.Add(Editing);

                TB_Param1_CommandLine.Text = Editing.Param1;
                TB_Param1_CommandLine.Text = Editing.Param1;
                TB_Param1_DateLayout.Text = Editing.Param1;
                TB_Param1_SendKeysCode.Text = Editing.Param1;

                SetPanelNeeds(Editing.Action);
            }

            alts = Editing.SuccessResponce.Split("|".ToCharArray());
            for (int y = 1; y < alts.Count(); y++)
            {
                DGV_Responcs.Rows.Add(alts[y]);
            }

            this.Text = Editing.ID + " : " + Editing.CommandAuther;

            this.Show();
        }
        
        private void LoadControls()
        {
            Letters = new string[] { "a", "b", "c", "d", "e", "f", "g", "h", "i", "j", "k", "l", "m", "n", "o", "p", "q", "r", "s", "t", "u", "v", "w", "x", "y", "z" };
            Numbers = new string[] { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" };
            Editing = new Cmd();
            Acts = new List<Cmd>();

            InitializeComponent();

            TabControl.SelectedIndex = 0;

            if (CB_Actions.Items.Count!= 0) { CB_Actions.Items.Clear(); }
            foreach (string ac in Cmd.Actions.AllActions)
            {
                CB_Actions.Items.Add(ac);
            }

            Editing = new Cmd();

            TB_CommandPhrase.Text = "";
            TB_MinConfidence.Text = "0.8";
            TB_Description.Text = "";
            TB_Param1_CommandLine.Text = "";
            TB_Param1_CommandLine.Text = "";
            TB_Param1_DateLayout.Text = "";
            TB_Param1_SendKeysCode.Text = "";
            TB_URL.Text = "";
            CB_Actions.Text = "";
            CB_Enabled.Checked = true;
            CB_RequireConfirmation.Checked = false;

            if(DGV_Actions.Rows.Count!=1)
            { DGV_Actions.Rows.Clear(); }

            if(DGV_Alternative_Phrases.Rows.Count!=1)
            { DGV_Alternative_Phrases.Rows.Clear(); }

            if (DGV_Responcs.Rows.Count != 1)
            { DGV_Responcs.Rows.Clear(); }

            TabControl.SelectedIndex = 0;

            #region Load Virtual Keys Table
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_LBUTTON", "0x01", "Left mouse button", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_RBUTTON", "0x02", "Right mouse button", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_CANCEL", "0x03", "Control-break processing", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_MBUTTON", "0x04", "Middle mouse button (three-button mouse)", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_XBUTTON1", "0x05", "X1 mouse button", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_XBUTTON2", "0x06", "X2 mouse button" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "-", "0x07", "Undefined", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_BACK", "0x08", "BACKSPACE key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_TAB", "0x09", "TAB key", "-", "0x0A-0B", "Reserved", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_CLEAR", "0x0C", "CLEAR key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_RETURN", "0x0D", "ENTER key" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "-", "0x0E-0F", "Undefined", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_SHIFT", "0x10", "SHIFT key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_CONTROL", "0x11", "CTRL key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_MENU", "0x12", "ALT key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_PAUSE", "0x13", "PAUSE key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_CAPITAL", "0x14", "CAPS LOCK key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_KANA", "0x15", "IME Kana mode", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_HANGUEL", "0x15", "IME Hanguel mode (maintained for compatibility; use VK_HANGUL)", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_HANGUL", "0x15", "IME Hangul mode", "-", "0x16", "Undefined", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_JUNJA", "0x17", "IME Junja mode", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_FINAL", "0x18", "IME final mode", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_HANJA", "0x19", "IME Hanja mode", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_KANJI", "0x19", "IME Kanji mode", "-", "0x1A", "Undefined", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_ESCAPE", "0x1B", "ESC key" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_CONVERT", "0x1C", "IME convert", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_NONCONVERT", "0x1D", "IME nonconvert", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_ACCEPT", "0x1E", "IME accept", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_MODECHANGE", "0x1F", "IME mode change request", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_SPACE", "0x20", "SPACEBAR", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_PRIOR", "0x21", "PAGE UP key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_NEXT", "0x22", "PAGE DOWN key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_END", "0x23", "END key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_HOME", "0x24", "HOME key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_LEFT", "0x25", "LEFT ARROW key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_UP", "0x26", "UP ARROW key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_RIGHT", "0x27", "RIGHT ARROW key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_DOWN", "0x28", "DOWN ARROW key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_SELECT", "0x29", "SELECT key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_PRINT", "0x2A", "PRINT key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_EXECUTE", "0x2B", "EXECUTE key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_SNAPSHOT", "0x2C", "PRINT SCREEN key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_INSERT", "0x2D", "INS key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_DELETE", "0x2E", "DEL key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_HELP", "0x2F", "HELP key" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "0", "0x30", "0 key" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "1", "0X31", "1 key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "2", "0X32", "2 key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "3", "0X33", "3 key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "4", "0X34", "4 key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "5", "0X35", "5 key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "6", "0X36", "6 key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "7", "0X37", "7 key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "8", "0X38", "8 key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "9", "0X39", "9 key", "-", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "", "0X3A-40", "Undefined", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "A", "0X41", "A key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "B", "0X42", "B key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "C", "0X43", "C key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "D", "0X44", "D key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "E", "0X45", "E key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "F", "0X46", "F key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "G", "0X47", "G key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "H", "0X48", "H key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "I", "0X49", "I key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "J", "0X4A", "J key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "K", "0X4B", "K key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "L", "0X4C", "L key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "M", "0X4D", "M key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "N", "0X4E", "N key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "O", "0X4F", "O key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "P", "0X50", "P key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "Q", "0X51", "Q key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "R", "0X52", "R key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "S", "0X53", "S key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "T", "0X54", "T key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "U", "0X55", "U key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "V", "0X56", "V key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "W", "0X57", "W key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "X", "0X58", "X key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "Y", "0X59", "Y key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "Z", "0X5A", "Z key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_LWIN", "0x5B", "Left Windows key (Natural keyboard) ", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_RWIN", "0x5C", "Right Windows key (Natural keyboard)", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_APPS", "0x5D", "Applications key (Natural keyboard)", "-", "0x5E", "Reserved", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_SLEEP", "0x5F", "Computer Sleep key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_NUMPAD0", "0x60", "Numeric keypad 0 key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_NUMPAD1", "0x61", "Numeric keypad 1 key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_NUMPAD2", "0x62", "Numeric keypad 2 key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_NUMPAD3", "0x63", "Numeric keypad 3 key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_NUMPAD4", "0x64", "Numeric keypad 4 key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_NUMPAD5", "0x65", "Numeric keypad 5 key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_NUMPAD6", "0x66", "Numeric keypad 6 key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_NUMPAD7", "0x67", "Numeric keypad 7 key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_NUMPAD8", "0x68", "Numeric keypad 8 key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_NUMPAD9", "0x69", "Numeric keypad 9 key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_MULTIPLY", "0x6A", "Multiply key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_ADD", "0x6B", "Add key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_SEPARATOR", "0x6C", "Separator key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_SUBTRACT", "0x6D", "Subtract key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_DECIMAL", "0x6E", "Decimal key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_DIVIDE", "0x6F", "Divide key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_F1", "0x70", "F1 key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_F2", "0x71", "F2 key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_F3", "0x72", "F3 key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_F4", "0x73", "F4 key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_F5", "0x74", "F5 key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_F6", "0x75", "F6 key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_F7", "0x76", "F7 key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_F8", "0x77", "F8 key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_F9", "0x78", "F9 key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_F10", "0x79", "F10 key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_F11", "0x7A", "F11 key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_F12", "0x7B", "F12 key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_F13", "0x7C", "F13 key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_F14", "0x7D", "F14 key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_F15", "0x7E", "F15 key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_F16", "0x7F", "F16 key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_F17", "0x80", "F17 key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_F18", "0x81", "F18 key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_F19", "0x82", "F19 key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_F20", "0x83", "F20 key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_F21", "0x84", "F21 key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_F22", "0x85", "F22 key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_F23", "0x86", "F23 key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_F24", "0x87", "F24 key" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "-", "0x88-8F", "Unassigned", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_NUMLOCK", "0x90", "NUM LOCK key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_SCROLL", "0x91", "SCROLL LOCK key", "0x92-96", "OEM specific" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "-", "0x97-9F", "Unassigned", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_LSHIFT", "0xA0", "Left SHIFT key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_RSHIFT", "0xA1", "Right SHIFT key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_LCONTROL", "0xA2", "Left CONTROL key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_RCONTROL", "0xA3", "Right CONTROL key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_LMENU", "0xA4", "Left MENU key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_RMENU", "0xA5", "Right MENU key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_BROWSER_BACK", "0xA6", "Browser Back key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_BROWSER_FORWARD", "0xA7", "Browser Forward key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_BROWSER_REFRESH", "0xA8", "Browser Refresh key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_BROWSER_STOP", "0xA9", "Browser Stop key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_BROWSER_SEARCH", "0xAA", "Browser Search key ", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_BROWSER_FAVORITES", "0xAB", "Browser Favorites key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_BROWSER_HOME", "0xAC", "Browser Start and Home key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_", "VOLUME_MUTE", "0xAD", "", "Volume Mute key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_VOLUME_DOWN", "0xAE", "", "Volume Down key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_VOLUME_UP", "0xAF", "", "Volume Up key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_MEDIA_NEXT_TRACK", "0xB0", "Next Track key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_MEDIA_PREV_TRACK", "0xB1", "Previous Track key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_MEDIA_STOP", "0xB2", "Stop Media key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_MEDIA_PLAY_PAUSE", "0xB3", "Play/Pause Media key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_LAUNCH_MAIL", "0xB4", "Start Mail key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_LAUNCH_MEDIA_SELECT", "0xB5", "Select Media key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_LAUNCH_APP1", "0xB6", "Start Application 1 key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_LAUNCH_APP2", "0xB7", "Start Application 2 key", "-", "0xB8-B9", "Reserved", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_OEM_1", "0xBA", "Used for miscellaneous characters; it can vary by keyboard.", "For the US standard keyboard, the ';:' key ", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_OEM_PLUS", "0xBB", "For any country/region, the '+' key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_OEM_COMMA", "0xBC", "For any country/region, the ',' key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_OEM_MINUS", "0xBD", "For any country/region, the '-' key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_OEM_PERIOD", "0xBE", "For any country/region, the '.' key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_OEM_2", "0xBF", "Used for miscellaneous characters; it can vary by keyboard.", "For the US standard keyboard, the '/?' key ", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_OEM_3", "0xC0", "Used for miscellaneous characters; it can vary by keyboard. ", "For the US standard keyboard, the '`~' key ", "-", "0xC1-D7", "Reserved", "-", "0xD8-DA", "Unassigned", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_OEM_4", "0xDB", "Used for miscellaneous characters; it can vary by keyboard. ", "For the US standard keyboard, the '[{' key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_OEM_5", "0xDC", "Used for miscellaneous characters; it can vary by keyboard. ", "For the US standard keyboard, the '\\|' key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_OEM_6", "0xDD", "Used for miscellaneous characters; it can vary by keyboard. ", "For the US standard keyboard, the ']}' key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_OEM_7", "0xDE", "Used for miscellaneous characters; it can vary by keyboard. ", "For the US standard keyboard, the 'single-quote/double-quote' key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_OEM_8", "0xDF", "Used for miscellaneous characters; it can vary by keyboard.", "-", "0xE0", "Reserved", "0xE1", "OEM specific", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_OEM_102", "0xE2", "Either the angle bracket key or the backslash key on the RT 102-key keyboard", "0xE3-E4", "OEM specific", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_PROCESSKEY", "0xE5", "IME PROCESS key", "0xE6", "OEM specific", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_PACKET", "0xE7", "Used to pass Unicode characters as if they were keystrokes. The VK_PACKET key is the low word of a 32-bit " }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_ATTN", "0xF6", "Attn key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_CRSEL", "0xF7", "CrSel key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_EXSEL", "0xF8", "ExSel key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_EREOF", "0xF9", "Erase EOF key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_PLAY", "0xFA", "Play key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_ZOOM", "0xFB", "Zoom key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_NONAME", "0xFC", "Reserved" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_PA1", "0xFD", "PA1 key", "" }));
            LV_VirtualKeys.Items.Add(new ListViewItem(new string[] { "VK_OEM_CLEAR", "0xFE", "Clear key" }));
            #endregion
        }

        private void DGV_Actions_SelectionChanged(object sender, EventArgs e)
        {
            if (DGV_Actions.SelectedRows.Count > 0)
            {
                if (DGV_Actions.SelectedRows[0].Index<=(Acts.Count-1))
                {
                    actnum = DGV_Actions.SelectedRows[0].Index;

                    Acts[LastActNum].Param1 = LastParam1();
                    Acts[LastActNum].Param2 = LastParam2();
                    Acts[LastActNum].URL = LastURL();

                    SetPanelNeeds(DGV_Actions.SelectedRows[0].Cells[0].Value.ToString());

                    BTN_DeleteActionFromList.Enabled = true;
                    LastActNum = actnum;
                }                
            }
            else { BTN_DeleteActionFromList.Enabled = false; }
        }

        private void DGV_Actions_UserAddedRow(object sender, DataGridViewRowEventArgs e)
        {
            DGV_Actions.Rows.Remove(e.Row);
            new NB(this.Icon.ToBitmap(), "Please only use the add button to add commands", "Input Error", null);
        }

        private void BTN_Step2_Click(object sender, EventArgs e)
        {
            //if(alternate has a command phrase that already exists)
            if (TB_CommandPhrase.Text == "")
            {
                Form1.Say("I need a command phrase for me to know when you want to execute the command");
            }
            else if (L_Taken.Visible&&!EditingForm)
            {
                Form1.Say("That Command Phrase is already set.");
            }
            else if (TB_MinConfidence.Text == "")
            {
                Form1.Say("Please set a minimum confidence percentage.");
            }
            else
            {
                TabControl.SelectedIndex = 1; 
            }
        }

        private void BTN_Step3_Click(object sender, EventArgs e)
        {
            TabControl.SelectedIndex = 2;
        }

        private void BTN_Step4_Click(object sender, EventArgs e)
        {
            TabControl.SelectedIndex = 3;
        }

        private void BTN_Clear_Click(object sender, EventArgs e)
        {
            LoadControls();
            TabControl.SelectedIndex = 0;
            this.Invalidate();
        }

        private void DGV_Alternative_Phrases_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 1 && DGV_Alternative_Phrases.Rows.Count != 1)
            {
                DGV_Alternative_Phrases.Rows.RemoveAt(e.RowIndex);
            }
        }

        private void TB_CommandPhrase_TextChanged(object sender, EventArgs e)
        {
            if (TB_CommandPhrase.Text.Contains("|"))
            {
                TB_CommandPhrase.Text = TB_CommandPhrase.Text.Replace("|", "/");
                new NB("I use the '|' to seperate my command alternatives, please use a '/' instead.", "Please use another Charecter");
            }

            if (TB_CommandPhrase.Text != "")
            {
                bool AlreadyThere = false;
                foreach (string op in Cmd.AllCommandPhrases)
                {
                    if (MusicLibrary.MakeLowerCase(op) == MusicLibrary.MakeLowerCase(TB_CommandPhrase.Text)) { AlreadyThere = true; }
                }

                if (AlreadyThere)
                { L_Taken.Visible = true; }
                else
                { L_Taken.Visible = false; }
            }
            else
            {
                L_Taken.Visible = false;
            }

            if (FileList.HasA(TB_CommandPhrase.Text, MusicLibrary.WordSeperators))
            { TB_MinConfidence.Text = Convert.ToString(65); }
            else
            { TB_MinConfidence.Text = Convert.ToString(96-(TB_CommandPhrase.Text.Length * 2)); }
        }

        private void TB_MinConfidence_TextChanged(object sender, EventArgs e)
        {
            if(TB_MinConfidence.Text != "")
            {
                bool badinput = false;
                for (int x = 0; x < TB_MinConfidence.Text.Length; x++)
                {
                    if (!FileList.HasA(TB_MinConfidence.Text.Substring(x, 1), Numbers))
                    {
                        badinput = true;
                    }
                }

                if (badinput) { TB_MinConfidence.Text = ""; new NB(this.Icon.ToBitmap(), "Please only enter numbers in the minimum confidence text box", "Input error", null); }
            }
        }
        
        string LastParam1()
        {
            if (TB_Param1_CommandLine.Text != "")
            { return TB_Param1_CommandLine.Text; }
            else if (TB_Param1_DateLayout.Text != "")
            { return  TB_Param1_DateLayout.Text; }
            else if (TB_Param1_SendKeysCode.Text != "")
            { return  TB_Param1_SendKeysCode.Text; }
            else if (TB_Param1_PX_VirtualKeys.Text != "")
            { return TB_Param1_PX_VirtualKeys.Text; }
            else if (TB_Variable.Text != "")
            { return TB_Variable.Text; }
            else
            { return ""; }
        }

        string LastParam2()
        {
            return Editing.Param2;
        }

        string LastURL()
        {
            if (TB_URL_Folder.Text != "")
            { return TB_URL_Folder.Text; }
            else if (TB_URL.Text != "")
            { return TB_URL.Text; }
            else
            { return ""; }
        }
        public void SetPanelNeeds(string acta)
        {
            PX_FolderBrowser.Visible = false;
            PX_CommandLine.Visible = false;
            PX_SendKeys.Visible = false;
            PX_URL.Visible = false;
            PX_DateLayout.Visible = false;
            PX_VirtualKeys.Visible = false;
            PX_Variable.Visible = false;

            P_CommandSettings.AutoScroll = true;

            TB_Param1_CommandLine.Text = "";
            TB_Param1_DateLayout.Text = "";
            TB_Param1_SendKeysCode.Text = "";
            TB_URL.Text = "";
            TB_Param1_PX_VirtualKeys.Text = "";
            TB_URL_Folder.Text = "";
            TB_Variable.Text = "";

            int y = 62;
            bool Used = false;

            if (Acts.Count != 0)
            {
                Used = false;
                foreach (string actid in Cmd.Actions.RequireURL)
                {
                    if (actid == acta) { Used = true; }
                }
                if (Used)
                {
                    PX_URL.Visible = true;
                    PX_URL.Location = new Point(0, y);
                    TB_URL.Text = Acts[actnum].URL;
                    y += PX_URL.Height + 5;
                }

                Used = false;
                foreach (string actid in Cmd.Actions.RequireCommandLine)
                {
                    if (actid == acta) { Used = true; }
                }
                if (Used)
                {
                    PX_CommandLine.Location = new Point(0, y);
                    PX_CommandLine.Visible = true;
                    TB_Param1_CommandLine.Text = Acts[actnum].Param1;
                    y += PX_CommandLine.Height + 5;
                }

                Used = false;
                foreach (string actid in Cmd.Actions.RequireDateLayout)
                {
                    if (actid == acta) { Used = true; }
                }
                if (Used)
                {
                    PX_DateLayout.Location = new Point(0, y);
                    PX_DateLayout.Visible = true;
                    TB_Param1_DateLayout.Text = Acts[actnum].Param1;
                    y += PX_DateLayout.Height + 5;
                }

                Used = false;
                foreach (string actid in Cmd.Actions.RequireSendKeysTable)
                {
                    if (actid == acta) { Used = true; }
                }
                if (Used)
                {
                    PX_SendKeys.Location = new Point(0, y);
                    PX_SendKeys.Visible = true;
                    TB_Param1_SendKeysCode.Text = Acts[actnum].Param1;
                    y += PX_SendKeys.Height + 5;
                }

                Used = false;
                foreach (string actid in Cmd.Actions.RequireVirtualKeysTable)
                {
                    if (actid == acta) { Used = true; }
                }
                if (Used)
                {
                    PX_VirtualKeys.Location = new Point(0, y);
                    PX_VirtualKeys.Visible = true;
                    TB_Param1_PX_VirtualKeys.Text = Acts[actnum].Param1;
                    y += PX_VirtualKeys.Height + 5;
                }

                Used = false;
                foreach (string actid in Cmd.Actions.RequireDirectory)
                {
                    if (actid == acta) { Used = true; }
                }
                if (Used)
                {
                    PX_FolderBrowser.Location = new Point(0, y);
                    PX_FolderBrowser.Visible = true;
                    TB_URL_Folder.Text = Acts[actnum].Param1;
                    y += PX_FolderBrowser.Height + 5;
                }

                Used = false;
                foreach (string actid in Cmd.Actions.RequireVariables)
                {
                    if (actid == acta) { Used = true; }
                }
                if (Used)
                {
                    PX_Variable.Location = new Point(0, y);
                    PX_Variable.Visible = true;
                    TB_Variable.Text = Acts[actnum].Param1;
                    y += PX_Variable.Height + 5;
                }
            }
                        
            P_CommandSettings.AutoScrollMinSize = new Size(373, y + 5);
        }

        public Cmd GetData()
        {
            Cmd Save = new Cmd
            {
                ID = Editing.ID
            };

            string CommandPhrase = TB_CommandPhrase.Text;

            Save.CommandPhrase = TB_CommandPhrase.Text;
            bool first = true;
            string other = "";
            for(int c = 0; c < DGV_Alternative_Phrases.Rows.Count-1; c++)
            {
                if (!FileList.IsAPartOf(DGV_Alternative_Phrases.Rows[c].Cells[0].Value.ToString(), Cmd.AllCommandPhrases.ToArray(), true))
                {
                    other += "|" + DGV_Alternative_Phrases.Rows[c].Cells[0].Value.ToString();
                }
                else if(!EditingForm){ TabControl.SelectedIndex = 0; Form1.Say("This Alternate command phrase is already taken"); DGV_Alternative_Phrases.Rows[c].Selected = true; return null; }
            }
            Save.CommandPhrase += other;

            Save.CommandAuther = Editing.CommandAuther;

            Save.CommandEnabled = CB_Enabled.Checked;
            
            Save.Desciption = TB_Description.Text;
            
            bool badinput = false;
            for (int x = 0; x < TB_MinConfidence.Text.Length; x++)
            {
                if (!FileList.HasA(TB_MinConfidence.Text, Numbers))
                {
                    badinput = true;
                }
            }

            if (badinput) { TB_MinConfidence.Text = ""; TabControl.SelectedIndex = 0; new NB(this.Icon.ToBitmap(), "Please only enter numbers in the minimum confidence text box", "Input error", null); return null; }

            if (TB_MinConfidence.Text != "")
            {
                Save.MinimumConfidence = Convert.ToDouble("0." + TB_MinConfidence.Text);
            }
            else { Form1.Say("You need to set a minimum confidence value"); TabControl.SelectedIndex = 0; return null; }

            if(Acts.Count == 1)
            {
                Save.URL = TB_URL.Text;
                Save.Param1 = LastParam1();
                Save.Param2 = LastParam2();

                if (FileList.HasA(DGV_Actions.Rows[0].Cells[0].Value.ToString(), Cmd.Actions.AllActions))
                {
                    Save.Action = DGV_Actions.Rows[0].Cells[0].Value.ToString();
                }
                else { new NB("You need to input a valid command action", "Invalid Command"); return null; }
            }
            else if(Acts.Count > 1)
            {
                Save.Action = Cmd.Actions.Multiple;
                Save.Param1 = Cmd.Sub_FromList(Acts);
                Save.Param2 = LastParam2();
                Save.URL = "";
            }
            else
            {
                new NB("You need atleast one command action", "Invalid Command"); return null;
            }

            Save.Require = Editing.Require;

            string suc = "";
            first = true;
            for (int d = 0; d < DGV_Responcs.Rows.Count-1; d++)
            {
                if(first)
                { suc = DGV_Responcs.Rows[d].Cells[0].Value.ToString();  first = false; }
                else
                { suc += "|" + DGV_Responcs.Rows[d].Cells[0].Value.ToString(); }
                
            }

            Save.SuccessResponce = suc;

            Save.Tags = Editing.Tags;

            if (CB_RequireConfirmation.Checked && !Save.Tags.Contains(Cmd.Tag.PromptAutherisation))
            {
                Save.Tags += Cmd.Tag.PromptAutherisation;
            }


            return Save;
        }

        private void BTN_Done_Click(object sender, EventArgs e)
        {
           Cmd Save = GetData();

            if (Save != null)
            {
                if (EditingForm)
                {
                    bool found = false;
                    for (int u = 0; u < Form1.OperationalCommands.Count; u++)
                    {
                        if (Form1.OperationalCommands[u].ID == Editing.ID)
                        {
                            Form1.OperationalCommands[u] = Save;
                            Form1.SaveOnShutDown = true;
                            found = true;
                            new NB(this.Icon.ToBitmap(), "Command Added", Save.CommandPhrase.Split("|".ToCharArray())[0] + " added to operational commands database. Update voice commands for immidate effect", ShowCmdList);
                        }
                    }

                    if (!found)
                    {
                        Form1.Say("The command we just edited is missing from the commands database, I will add the edited version.");
                        Form1.OperationalCommands.Add(Save);
                    }
                }
                else
                {
                    Form1.OperationalCommands.Add(Save);
                    new NB(this.Icon.ToBitmap(), "Command Added", Save.CommandPhrase.Split("|".ToCharArray())[0] + " added to operational commands database. Update voice commands for immidate effect", ShowCmdList);
                }
                

                CommandsListForm.SearchCleared = false;
                Form1.PromptUpdateCommands = true;

                this.Hide();
                this.Dispose();
            }
        }

        private void BTN_SetShell_Click(object sender, EventArgs e)
        {            
            if(OpenFile_URL_Shell.ShowDialog() == DialogResult.OK)
            {
                TB_URL.Text = OpenFile_URL_Shell.FileName;
            }
        }

        void ShowCmdList()
        {
            new CommandsListForm();
        }

        private void BTN_AddCommand_Click(object sender, EventArgs e)
        {
            Cmd Save = GetData();

            if (Save!=null)
            {
                Form1.OperationalCommands.Add(Save);
                new NB(this.Icon.ToBitmap(), "Command Added", Save.CommandPhrase.Split("|".ToCharArray())[0] + " added to operational commands database. Update voice commands for immidate effect", ShowCmdList);
                LoadControls();
                TabControl.SelectedIndex = 0;
                Editing = new Cmd
                {
                    ID = Cmd.NewUserCommandID(),
                    CommandAuther = Cmd.CommandAuthers.User
                };

                for (int b = 0; b<DGV_Actions.Rows.Count-1; b++)
                {
                    DGV_Actions.Rows[b].Selected = false;
                }
                if(DGV_Actions.Rows.Count!= 0)
                { DGV_Actions.Rows[DGV_Actions.Rows.Count - 1].Selected = true; }
                

                this.Invalidate();
            }
        }

        private void BTN_AddCmdToList_Click(object sender, EventArgs e)
        {
            Acts.Add(new Cmd()
            {
                Action = CB_Actions.Text
            }
            );

            DGV_Actions.Rows.Add(new string[] { CB_Actions.Text});

            CB_Actions.Text = "";
        }

        private void BTN_DeleteActionFromList_Click(object sender, EventArgs e)
        {
            if (DGV_Actions.SelectedRows.Count > 0)
            {
                Acts.RemoveAt(DGV_Actions.SelectedRows[0].Index);
                DGV_Actions.Rows.Remove(DGV_Actions.SelectedRows[0]);
            }
            else { BTN_DeleteActionFromList.Enabled = false; }
        }

        private void DGV_Responcs_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 1 && DGV_Responcs.Rows.Count != 1)
            {
                DGV_Responcs.Rows.RemoveAt(e.RowIndex);
            }
        }

        private void DGV_Alternative_Phrases_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            for(int x = 0; x<DGV_Alternative_Phrases.RowCount-1; x++)
            {
                DGV_Alternative_Phrases.Rows[x].Cells[1].Value = "Delete";
            }            
        }

        private void DGV_Responcs_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {            
            for (int x = 0; x < DGV_Responcs.RowCount - 1; x++)
            {
                DGV_Responcs.Rows[x].Cells[1].Value = "Delete";
            }
        }

        private void BTN_FolderBrowser_Click(object sender, EventArgs e)
        {
            if(OpenFolder_URL.ShowDialog() == DialogResult.OK)
            {
                TB_URL_Folder.Text = OpenFolder_URL.SelectedPath;
            }
        }
    }
}
