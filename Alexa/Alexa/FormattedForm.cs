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

    public partial class FormattedForm : Form
    {
        List<FF_Tab> Tabs = new List<FF_Tab>();
        int LabelCount = 0;
        int ButtonCount = 0;
        int CheckBoxCount = 0;
        int LinkLabelCount = 0;


        public FormattedForm(string Title, Icon ico, List<FF_Tab> tabs)
        {
            InitializeComponent();

            Text = Title;
            Icon = ico;

            Tabs = tabs;
            for(int t = 0; t < tabs.Count; t++)
            {
                TabPage curT = new TabPage(tabs[t].Title);

                if(tabs[t].BackColor != Color.Transparent)
                { curT.BackColor = tabs[t].BackColor; }
                else
                { curT.BackColor = Color.FromArgb(64, 64, 64); }
                
                if(Color.Transparent == tabs[t].ForeColor)
                { curT.ForeColor = tabs[t].ForeColor; }
                else
                { curT.ForeColor = Color.White; }

                int level = 0, Tabcount = 1;
                for (int c = 0; c < tabs[t].Contents.Count; c++)
                {                    
                    switch(tabs[t].Contents[c].Type)
                    {
                        case FF_ItemTypes.Bool:
                            
                            break;

                    }

                    level += 15;
                }

                curT.Location = new System.Drawing.Point(139, 4);
                curT.Name = tabs[t].Title;
                curT.Padding = new System.Windows.Forms.Padding(3);
                curT.Size = new System.Drawing.Size(499, 419);
                curT.TabIndex = t;
                curT.Text = tabs[t].Title;

                TabControl1.TabPages.Add(curT);
            }
        }

        private void LinkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            
        }
        
        private void Button1_Click(object sender, EventArgs e)
        {
            
        }

        Label MakeLabel(string text, Font font, Color ForeColor, int Tabindex, int Y)
        {
            LabelCount += 1;
            Label ret = new Label();

            ret.Size = new System.Drawing.Size(50, 20);
            ret.AutoSize = true;
            ret.Location = new System.Drawing.Point(0, Y);
            ret.Name = "Label" + LabelCount;
            ret.TabIndex = Tabindex;
            ret.Text = text;
            if(ForeColor != Color.Transparent)
            {
                ret.ForeColor = ForeColor;
            }
            else
            {
                ret.ForeColor = Color.White;
            }
            
            return ret;
        }

        CheckBox MakeCheckBox(string Text, Font f, Color ForeColor, bool checkstate, int Tabindex, int Y)
        {
            CheckBox ret = new CheckBox();
            CheckBoxCount ++;
                        
            ret.Location = new System.Drawing.Point(0, Y);
            ret.Name = "CheckBox" + CheckBoxCount;            
            ret.Size = new System.Drawing.Size(98, 24) ;
            ret.AutoSize = true;
            ret.TabIndex = Tabindex;
            ret.Text = Text;
            ret.Checked = checkstate;
            ret.UseVisualStyleBackColor = true;
            if (ForeColor != Color.Transparent)
            {
                ret.ForeColor = ForeColor;
            }
            else
            {
                ret.ForeColor = Color.White;
            }

            return ret;
        }

        LinkLabel MakeLinkLabel(string Text, Font f, int Tabindex, int Y, LinkLabelLinkClickedEventHandler act)
        {
            LinkLabel ret = new LinkLabel();
            LinkLabelCount++;

            ret.Size = new System.Drawing.Size(76, 20);
            ret.AutoSize = true;
            ret.Location = new System.Drawing.Point(0, Y);
            ret.Name = "LinkLabel" + LinkLabelCount;
            ret.TabIndex = Tabindex;
            ret.TabStop = true;
            ret.Text = Text;
            ret.LinkClicked += act;
            if (ForeColor != Color.Transparent)
            {
                ret.ForeColor = ForeColor;
            }
            else
            {
                ret.ForeColor = Color.White;
            }

            return ret;
        }

        Button MakeButton(string Text, Font f, Color ForeColor, Color BackColor, int Tabindex, int X, int Y, EventHandler Act)
        {
            Button ret = new Button();
            ButtonCount++;

            ret.Size = new System.Drawing.Size(109, 33);
            ret.AutoSize = true;
            ret.BackColor = BackColor;
            ret.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            ret.Location = new System.Drawing.Point(X, Y);
            ret.Name = "Button" + ButtonCount;
            ret.TabIndex = Tabindex;
            ret.TabStop = true;
            ret.Text = Text;
            ret.UseVisualStyleBackColor = false;
            ret.Click += Act;
            if (ForeColor != Color.Transparent)
            {
                ret.ForeColor = ForeColor;
            }
            else
            {
                ret.ForeColor = Color.White;
            }

            return ret;
        }



    }
}
