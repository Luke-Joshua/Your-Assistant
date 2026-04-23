using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Your_AI
{
    public class FF_ItemTypes
    {
        public const int TextBox = 1;
        public const int Button = 2;
        public const int Label = 3;
        public const int Panel = 4;
        public const int LinkLabel = 5;
        public const int CheckBox = 6;
        public const int PictureBox = 7;
        public const int List = 8;
        public const int EditableComboBox = 9;
        public const int NonEditableComboBox = 10;
        public const int Space = 11;
        public const int PageSetting = 12;
    }

    public class FF_Item
    {
        public int Type;
        public string Label;
        public string Text;
        public string Caption;
        public Size ElementSize;
        public Point Position;
        public Padding Pads;
        public bool Checked;
        public int LineThickness;

        public LinkLabelLinkClickedEventHandler LinkClicked;
        public EventArgs ControlClicked;
        public string OnClick;
        public string Src;

        public Color ForeColor;
        public Color BackColor;

        public Font Font;

        public List<string[]> Rows;
        public List<string> Columns;
        public int ColumnCount;

        public FF_Item(int _Type, Font _Font, Padding _Padding)
        {
            Type = _Type;
            Label = "";
            ForeColor = Color.Transparent;
            ForeColor = Color.Transparent;
            Font = _Font;
            Rows = new List<string[]>();
            Columns = new List<string>();
            ColumnCount = int.MaxValue;
            Pads = _Padding;
            Src = "";
            Position = new Point(int.MaxValue, int.MaxValue);
            ElementSize = new Size(int.MaxValue, int.MaxValue);

            /*if (_Type == FF_ItemTypes.TextBox) { ElementSize = new Size(200, 27); }
            else if(_Type == FF_ItemTypes.Button) { ElementSize = new Size(120, 33); }
            else if(_Type == FF_ItemTypes.Label) { ElementSize = new Size(0, 0); }
            else if(_Type == FF_ItemTypes.Panel) { ElementSize = new Size(1, 40); }
            else if(_Type == FF_ItemTypes.LinkLabel) { ElementSize = new Size(0, 0); }
            else if(_Type == FF_ItemTypes.CheckBox) { ElementSize = new Size(0, 0); }
            else if(_Type == FF_ItemTypes.PictureBox) { ElementSize = new Size(100, 100); }
            else if(_Type == FF_ItemTypes.List) { ElementSize = new Size(300, 284); }
            else if(_Type == FF_ItemTypes.EditableComboBox) { ElementSize = new Size(200, 28); }
            else if(_Type == FF_ItemTypes.NonEditableComboBox) { ElementSize = new Size(200, 28); }
            else if(_Type == FF_ItemTypes.Space) { ElementSize = new Size(20, 40); }
            else if(_Type == FF_ItemTypes.PageSetting) { ElementSize = new Size(530, 560); }
            else { Form2.Cw("Unexpected outcome, unknown element type"); ElementSize = new Size(200, 28); }*/
        }
    }
}
