using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Threading;
using System.Drawing;

namespace Your_AI
{
    public class FF_ItemTypes
    {
        public const int Paragram = 1;
        public const int TextInShort = 2;
        public const int TextInLong = 3;
        public const int Bool = 4;
        public const int RadioSelection = 5;
        public const int URLText = 6;
        public const int DGV = 7;
        public const int List = 8;

        public const int Title = 9;
        public const int ComboBox = 10;
        public const int TextInParagraph = 11;
        public const int TrackBar = 12;
        public const int Button = 13;
        public const int LinkLable = 14;
        public const int ListBool = 15;
        public const int MiniDescription = 16;
        public const int Picture = 17;
    }

    public class FF_Item
    {
        public int Type = 0;
        public string Label = "";
        public string Text = "";
        public string Caption = "";
        public bool Checked = false;

        public LinkLabelLinkClickedEventHandler LinkClicked = null;
        public EventArgs ButtonClicked = null;

        public Image Picture = null;

        public Color ForeColor = Color.Transparent;
        public Color BackColor = Color.Transparent;

        public Font Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));

        public List<string[]> Rows = new List<string[]>();

        public FF_Item() { }
    }
}
