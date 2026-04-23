using System;
using System.Collections.Generic;
using System.IO;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Your_AI
{
    public partial class EIS_Viewer : Form
    {
        public List<Bug> Bugs;
        public List<Control> ScriptControls;
        public List<FF_Item> ScriptItems;
        string path;
        string SourceData;
        Padding StandardPadding;
        public const string Sep_Element = "\r\n<<";
        public const string Sep_FirstElement = "<<";
        public const string Sep_Data = ">>";
        public const string Sep_Attribures = ";";
        public const string Sep_AttribData = "=";

        public EIS_Viewer(string ScriptOrPath)
        {
            Bugs = new List<Bug>();
            ScriptControls = new List<Control>();
            ScriptItems = new List<FF_Item>();
            StandardPadding = new Padding(0, 0, 0, 0);

            try
            {
                SourceData = ScriptOrPath;
                InitializeComponent();
                this.Padding = new Padding(25, 5, 25, 5);
                Font = new Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                
                if (File.Exists(ScriptOrPath))
                {
                    path = ScriptOrPath;
                    TextInterpreter(File.ReadAllText(ScriptOrPath).Split(new string[] { Sep_Element }, StringSplitOptions.None));
                }
                else
                {
                    path = "Current Document";
                    TextInterpreter(ScriptOrPath.Split(new string[] { Sep_Element }, StringSplitOptions.None));
                }

                int yx = 0;
                for (int e = 0; e < ScriptControls.Count; e++) 
                {
                    Controls.Add(ScriptControls[e]);
                    
                    if (Controls[Controls.Count-1].Location == new Point(int.MaxValue, int.MaxValue) || 
                        Controls[Controls.Count - 1].Location == new Point(32764, 32741))//Need to work out why this happens
                    {
                        Controls[Controls.Count - 1].Location = new Point(this.Padding.Left, yx + this.Padding.Top);
                        yx = yx + this.Padding.Top + Controls[Controls.Count - 1].Height;
                    }
                    else
                    {
                        Form2.Cw("Element '" + Controls[Controls.Count - 1].Name + "' @ " + Controls[Controls.Count - 1].Location.X + " " + Controls[Controls.Count - 1].Location.Y);
                    }
                    if (Controls[Controls.Count - 1].Width > this.Width - (this.Padding.Right + this.Padding.Left) || Controls[Controls.Count - 1].Height > this.Height - (this.Padding.Top + this.Padding.Bottom))
                    {
                        Form2.Cw("Element '" + Controls[Controls.Count - 1].Name + "' size = " + Controls[Controls.Count - 1].Width + " x " + Controls[Controls.Count - 1].Height);
                    }
                }
                this.Show();

            }
            catch(Exception ex)
            {
                new ExHandle(ex, "I failed to display a script interface code form. ", true, true);
            }            
        }

        private FF_Item DefineElementType(string ElementName, int line)
        {
            FF_Item ret;

            switch (ElementName.Replace(" ", "").ToLower())
            {
                case "textbox":
                    ret = new FF_Item(FF_ItemTypes.TextBox, Font, StandardPadding);
                    break;
                case "singleshorttextbox":
                    ret = new FF_Item(FF_ItemTypes.TextBox, Font, StandardPadding);
                    ret.ElementSize = new Size(100, 24);
                    break;
                case "singlewidetextbox":
                    ret = new FF_Item(FF_ItemTypes.TextBox, Font, StandardPadding);
                    ret.ElementSize = new Size(300, 24);
                    break;
                case "doublewidetextbox":
                    ret = new FF_Item(FF_ItemTypes.TextBox, Font, StandardPadding);
                    ret.ElementSize = new Size(300, 50);
                    break;
                case "tallthintextbox":
                    ret = new FF_Item(FF_ItemTypes.TextBox, Font, StandardPadding);
                    ret.ElementSize = new Size(140, 300);
                    break;
                case "tallthicktextbox":
                    ret = new FF_Item(FF_ItemTypes.TextBox, Font, StandardPadding);
                    ret.ElementSize = new Size(300, 300);
                    break;
                case "button":
                    ret = new FF_Item(FF_ItemTypes.Button, Font, StandardPadding);
                    break;
                case "slimbutton":
                    ret = new FF_Item(FF_ItemTypes.Button, Font, StandardPadding);
                    ret.ElementSize = new Size(70, 24);
                    break;
                case "thickbutton":
                    ret = new FF_Item(FF_ItemTypes.Button, Font, StandardPadding);
                    ret.ElementSize = new Size(70, 35);
                    break;
                case "widebutton":
                    ret = new FF_Item(FF_ItemTypes.Button, Font, StandardPadding);
                    ret.ElementSize = new Size(140, 35);
                    break;
                case "doublethinbutton":
                    ret = new FF_Item(FF_ItemTypes.Button, Font, StandardPadding);
                    ret.ElementSize = new Size(140, 35);
                    break;
                case "doublewidebutton":
                    ret = new FF_Item(FF_ItemTypes.Button, Font, StandardPadding);
                    ret.ElementSize = new Size(140, 50);
                    break;
                case "label":
                    ret = new FF_Item(FF_ItemTypes.Label, Font, new Padding(0, 0, 0, 0));
                    ret.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                    break;
                case "h1":
                    ret = new FF_Item(FF_ItemTypes.Label, Font, new Padding(0, 0, 0, 0));
                    ret.Font = new System.Drawing.Font("Segoe UI", 24.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                    break;
                case "h2":
                    ret = new FF_Item(FF_ItemTypes.Label, Font, new Padding(0, 0, 0, 0));
                    ret.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                    break;
                case "h3":
                    ret = new FF_Item(FF_ItemTypes.Label, Font, new Padding(0, 0, 0, 0));
                    ret.Font = new System.Drawing.Font("Segoe UI", 18.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                    break;
                case "h6":
                    ret = new FF_Item(FF_ItemTypes.Label, Font, new Padding(0, 0, 0, 0));
                    ret.Font = new System.Drawing.Font("Segoe UI", 15.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                    break;
                case "caption":
                    ret = new FF_Item(FF_ItemTypes.Label, Font, new Padding(0, 0, 0, 0));
                    ret.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                    break;
                case "p":
                    ret = new FF_Item(FF_ItemTypes.Label, Font, new Padding(0, 0, 0, 0));
                    ret.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                    break;
                case "panel":
                    ret = new FF_Item(FF_ItemTypes.Panel, Font, StandardPadding);
                    break;
                case "linklabel":
                    ret = new FF_Item(FF_ItemTypes.LinkLabel, Font, StandardPadding);
                    break;
                case "checkbox":
                    ret = new FF_Item(FF_ItemTypes.CheckBox, Font, StandardPadding);
                    break;
                case "picturebox":
                    ret = new FF_Item(FF_ItemTypes.PictureBox, Font, new Padding(0, 0, 0, 0));
                    break;
                case "list":
                    ret = new FF_Item(FF_ItemTypes.List, Font, new Padding(1, 1, 1, 1));
                    ret.ForeColor = Color.White;
                    ret.BackColor = this.BackColor;
                    break;
                case "largetextbox":
                    ret = new FF_Item(FF_ItemTypes.TextBox, Font, StandardPadding);
                    ret.ElementSize = new Size((int)(this.Height * 0.6), 1);
                    break;
                case "combobox":
                case "noneditablecombobox":
                case "fixedcombobox":
                case "limitedcombobox":
                    ret = new FF_Item(FF_ItemTypes.NonEditableComboBox, Font, StandardPadding);
                    ret.ForeColor = this.ForeColor;
                    ret.BackColor = this.BackColor;
                    break;
                case "enabledcombobox":
                case "editablecombobox":
                case "searchbar":
                    ret = new FF_Item(FF_ItemTypes.EditableComboBox, Font, StandardPadding);
                    break;
                case "pagesetting":
                    ret = new FF_Item(FF_ItemTypes.PageSetting, Font, this.Padding);
                    break;
                case "space":
                case "br":
                case "newline":
                    ret = new FF_Item(FF_ItemTypes.Space, Font, StandardPadding);
                    break;
                default:
                    Bugs.Add (new Bug("Unrecognised element type '" + ElementName + "', are you using the right version of this software?", line, path));
                    return null;
                    break;
            }
            return ret;
        }

        private FF_Item DefineElementAttributes(string AttribName, string AttribData, int line, FF_Item source)
        {
            FF_Item ret = source;

            switch (AttribName.Replace(" ", "").ToLower())
            {
                case "bugtrip":
                    break;
                case "height":
                case "x":
                    try
                    {
                        ret.ElementSize = new Size(ret.ElementSize.Width, Convert.ToInt32(AttribData.Replace(" ", "")));
                    }
                    catch (Exception ex)
                    {
                        Bugs.Add(new Bug("Error decoding " + AttribName + " attribute. Did you type a number? No units are needed and values are in whole pixels, " + ex.Message, line, path));
                    }
                    break;
                case "width":
                case "y":
                    try
                    {
                        ret.ElementSize = new Size(Convert.ToInt32(AttribData.Replace(" ", "")), ret.ElementSize.Height);
                    }
                    catch (Exception ex)
                    {
                        Bugs.Add(new Bug(AttribData.Replace(" ", "") + "}Error decoding " + AttribName + " attribute. No units are needed and values are in whole pixels. " + ex.Message, line, path));
                    }
                    break;
                case "position":
                case "location":
                    try
                    {
                        if (AttribData.Contains(","))
                        {
                            string[] xy = AttribData.Replace(" ", "").Split(new string[] { "," }, StringSplitOptions.None); ;

                            if (xy.Length == 2)
                            {
                                ret.Position = new Point(Convert.ToInt32(xy[0]), Convert.ToInt32(xy[1]));
                            }
                            else
                            {
                                Bugs.Add(new Bug("Error decoding " + AttribName + " attribute. 2 parameters expected", line, path));
                            }
                        }
                        else
                        {
                            Bugs.Add(new Bug("Error decoding " + AttribName + " attribute, parameter seperator ',' missing. 2 parameters are expected", line, path));
                        }
                    }
                    catch (Exception ex)
                    {
                        Bugs.Add(new Bug("Error decoding " + AttribName + " attribute. Did you type a number? No units are needed and values are in whole pixels, " + ex.Message, line, path));
                    }
                    break;
                case "size":
                case "xy":
                    try
                    {
                        if (AttribData.Contains(","))
                        {
                            string[] xy = AttribData.Replace(" ", "").Split(new string[] { "," }, StringSplitOptions.None); ;

                            if (xy.Length == 2)
                            {
                                ret.ElementSize = new Size(Convert.ToInt32(xy[0]), Convert.ToInt32(xy[1]));
                            }
                            else
                            {
                                Bugs.Add(new Bug("Error decoding " + AttribName + " attribute. 2 parameters expected", line, path));
                            }
                        }
                        else
                        {
                            Bugs.Add(new Bug("Error decoding " + AttribName + " attribute, parameter seperator ',' missing. 2 parameters are expected", line, path));
                        }
                    }
                    catch (Exception ex)
                    {
                        Bugs.Add(new Bug("Exception decoding " + AttribName + " attribute. " + ex.Message + " Please only type whole numbers and no unit", line, path));
                    }
                    break;
                case "padding":
                case "boarders":
                    try
                    {
                        if (AttribData.Contains(","))
                        {
                            string[] TBLR = AttribData.Replace(" ", "").Split(new string[] { "," }, StringSplitOptions.None); ;

                            if (TBLR.Length == 4)
                            {
                                ret.Pads = new Padding(Convert.ToInt32(TBLR[0]), Convert.ToInt32(TBLR[1]), Convert.ToInt32(TBLR[2]), Convert.ToInt32(TBLR[3]));
                            }
                            else
                            {
                                Bugs.Add(new Bug("Error decoding " + AttribName + " attribute. 4 parameters expected", line, path));
                            }
                        }
                        else
                        {
                            Bugs.Add(new Bug("Error decoding " + AttribName + " attribute, parameter seperator ',' missing. 4 parameters are expected", line, path));
                        }
                    }
                    catch (Exception ex)
                    {
                        Bugs.Add(new Bug("Exception decoding " + AttribName + " attribute. Did you type a number? No units are needed and values are in whole pixels, " + ex.Message, line, path));
                    }
                    break;
                case "font-family":
                case "font-name":
                case "fontfamily":
                    try
                    {
                        ret.Font = new System.Drawing.Font(AttribData, ret.Font.Size, ret.Font.Style, ret.Font.Unit, ((byte)(0)));
                    }
                    catch (Exception ex)
                    {
                        Bugs.Add(new Bug("Exception when setting the font attribute, " + ex.Message, line, path));
                    }
                    break;
                case "font-size":
                case "fontsize":
                    try
                    {
                        ret.Font = new System.Drawing.Font(ret.Font.FontFamily, Convert.ToInt32(AttribData), ret.Font.Style, ret.Font.Unit, ((byte)(0)));
                    }
                    catch
                    {
                        Bugs.Add(new Bug("Failed to decode font size, please only use whole numbers and don't use units.", line, path));
                    }
                    break;
                case "boarderline":
                case "boarderline-thickness":
                case "linethickness":
                case "outlinesize":
                case "outlinethickness":
                case "outline":
                case "outline-width":
                case "outline-thickness":
                    try
                    {
                        ret.LineThickness = Convert.ToInt32(AttribData);
                    }
                    catch
                    {
                        Bugs.Add(new Bug("Failed to decode line thickness, please only use whole numbers and don't use units.", line, path));
                    }
                    break;
                case "text-style":
                case "textstyle":
                case "style-text":
                case "effects":
                case "style":
                case "fontstyle":
                case "font-style":
                    try
                    {
                        string fontstyle = AttribData.Replace(" ", "").Replace("-", "").ToLower();

                        if (fontstyle == "underlined" || fontstyle == "underline")
                        {
                            ret.Font = new System.Drawing.Font(ret.Font.FontFamily, ret.Font.Size, System.Drawing.FontStyle.Underline, ret.Font.Unit, ((byte)(0)));
                        }
                        else if (fontstyle == "strikeout")
                        {
                            ret.Font = new System.Drawing.Font(ret.Font.FontFamily, ret.Font.Size, System.Drawing.FontStyle.Strikeout, ret.Font.Unit, ((byte)(0)));
                        }
                        else if (fontstyle == "regular")
                        {
                            ret.Font = new System.Drawing.Font(ret.Font.FontFamily, ret.Font.Size, System.Drawing.FontStyle.Regular, ret.Font.Unit, ((byte)(0)));
                        }
                        else if (fontstyle == "italic")
                        {
                            ret.Font = new System.Drawing.Font(ret.Font.FontFamily, ret.Font.Size, System.Drawing.FontStyle.Italic, ret.Font.Unit, ((byte)(0)));
                        }
                        else if (fontstyle == "bold")
                        {
                            ret.Font = new System.Drawing.Font(ret.Font.FontFamily, ret.Font.Size, System.Drawing.FontStyle.Bold, ret.Font.Unit, ((byte)(0)));
                        }
                        else
                        {
                            Bugs.Add(new Bug("Font Style not recognised, did you enter more then one font style?", line, path));
                        }
                    }
                    catch(Exception ex)
                    {
                        Bugs.Add(new Bug("Exception while setting font family, " + ex.Message, line, path));
                    }
                    break;
                case "eventargs":
                case "onclick":
                case "on-click":
                case "event-args":
                    try
                    {
                        if (AttribData.EndsWith("()"))
                        {
                            ret.OnClick = AttribData;
                        }
                        else if (File.Exists(AttribData))
                        {
                            ret.OnClick = AttribData;
                        }
                        else
                        {
                            //Handle event selector
                        }
                    }
                    catch (Exception ex)
                    {
                        Bugs.Add(new Bug("Exception decoding event args, " + ex.Message, line, path));
                    }
                    break;
                case "forecolor":
                case "textcolor":
                case "text-color":
                case "color":
                case "color-text":
                case "colortext":
                case "forecolour":
                case "textcolour":
                case "text-colour":
                case "colour":
                case "colour-text":
                case "colourtext":
                    try
                    {
                        string[] vars = AttribData.Split(new string[] { "," }, StringSplitOptions.None);
                        ret.ForeColor = Color.FromArgb(
                            Convert.ToInt32(vars[0].Replace(" ", "")),
                            Convert.ToInt32(vars[1].Replace(" ", "")),
                            Convert.ToInt32(vars[2].Replace(" ", "")));
                    }
                    catch (Exception ex)
                    {
                        Bugs.Add(new Bug("Exception setting forecolor, format:'RRR,GGG,BBB', or did you forget the ','? " + ex.Message, line, path));
                    }
                    break;
                case "backcolor":
                case "backgroundcolor":
                case "textbackcolor":
                case "text-backcolor":
                case "text-back-color":
                case "textbackgroundcolor":
                case "backcolour":
                case "backgroundcolour":
                case "back-colour":
                case "textbackcolour":
                case "text-backcolour":
                case "text-back-colour":
                    try
                    {
                        string[] vars = AttribData.Split(new string[] { "," }, StringSplitOptions.None);
                        ret.BackColor = Color.FromArgb(
                            Convert.ToInt32(vars[0].Replace(" ", "")),
                            Convert.ToInt32(vars[1].Replace(" ", "")),
                            Convert.ToInt32(vars[2].Replace(" ", "")));
                    }
                    catch (Exception ex)
                    {
                        Bugs.Add(new Bug("Exception setting forecolor, format: 'RRR,GGG,BBB', or did you forget the ','? " + ex.Message, line, path));
                    }
                    break;
                case "image":
                case "picture":
                case "src":
                case "path":
                case "url":
                case "ref":
                    try
                    {
                        if (File.Exists(AttribData))
                        {
                            ret.Src = AttribData;
                        }
                        else
                        {
                            Bugs.Add(new Bug("Could not find file '" + AttribData + "'", line, path));
                        }
                    }
                    catch (Exception ex)
                    {
                        Bugs.Add(new Bug("Exception loading file, " + ex.Message, line, path));
                    }
                    break;
                case "label":
                case "identifier":
                case "id":
                    try
                    {
                        ret.Label = AttribData;
                    }
                    catch (Exception ex)
                    {
                        Bugs.Add(new Bug("Exception assigning label, " + ex.Message, line, path));
                    }
                    break;
                case "caption":
                case "description":
                case "summary":
                case "meaning":
                case "hint":
                    try
                    {
                        ret.Caption = AttribData;
                    }
                    catch (Exception ex)
                    {
                        Bugs.Add(new Bug("Exception assigining caption" + ex.Message, line, path));
                    }
                    break;
                case "checked":
                case "state":
                case "selected":
                case "on":
                case "toggled":
                case "engaged":
                    try
                    {
                        string com = AttribData.Replace(" ", "").ToLower();
                        if (com == "yes" ||
                            com == "true" ||
                            com == "y" ||
                            com == "on" ||
                            com == "engaged" ||
                            com == "checked")
                        {
                            ret.Checked = true;
                        }
                        else if (com == "no" ||
                            com == "false" ||
                            com == "y" ||
                            com == "off" ||
                            com == "disengaged" ||
                            com == "unchecked")
                        {
                            ret.Checked = false;
                        }
                        else
                        {
                            Bugs.Add(new Bug("Unrecognised specification for attribute " + AttribName, line, path));
                        }
                    }
                    catch (Exception ex)
                    {
                        Bugs.Add(new Bug("Exception while assigning " + AttribName + " attribute, " + ex.Message, line, path));
                    }
                    break;
                case "columns":
                case "headers":
                case "numberofheaders":
                case "number-of-headers":
                    try
                    {
                        ret.ColumnCount = Convert.ToInt32(AttribData.Replace(" ", ""));
                    }
                    catch (Exception ex)
                    {
                        Bugs.Add(new Bug("Exception setting column number attribute, " + ex.Message, line, path));
                    }
                    break;
                default:
                    Bugs.Add(new Bug("Unrecognised attribute name '" + AttribName + "'", line, path));
                    break;
            }

            return ret;
        }

        private FF_Item DefineElement(string elementdata, int line)
        {
            string data = elementdata;
            FF_Item ret = null;

            try
            {
                if (data.StartsWith(Sep_Element)) { data = data.Substring(3); }
                if (data.EndsWith(Sep_Element)) { data = data.Substring(0, data.Length - 3); }
                if (string.IsNullOrEmpty(data) || data.Contains(Sep_Element)) { Bugs.Add(new Bug("Element cannot be blank (Null Or Empty)", line, path)); return null; }
                if (!data.Contains(Sep_Data)) { Bugs.Add(new Bug("Element seperator '" + Sep_Data + "' missing", line, path)); return null; }
            }
            catch (Exception ex)
            {
                Bugs.Add(new Bug("Could not check element, exception: " + ex.Message, line, path));
            }

            string[] parts;
            try
            {
                parts = data.Split(new string[] { Sep_Data }, StringSplitOptions.None);
                
                if (parts.Length > 2)
                {
                    List<string> correction = new List<string>();
                    string attriba = "";

                    for (int t = 1; t < parts.Length; t++)
                    {
                        attriba += parts;
                    }
                    correction.Add(parts[0]);
                    correction.Add(attriba);
                    parts = correction.ToArray();
                }
            }
            catch (Exception ex)
            {
                Bugs.Add(new Bug("Exception splitting element or Format error, is '" + Sep_Data + "' missing? " + ex.Message, line, path));
                return null;
            }

            string[] attributes;
            try
            {
                if (!parts[0].Contains(Sep_Attribures))
                {
                    ret = DefineElementType(parts[0], line);

                    if (ret == null)
                    {
                        return null;
                    }
                }
                else
                {
                    attributes = parts[0].Split(new string[] { Sep_Attribures }, StringSplitOptions.None);

                    ret = DefineElementType(attributes[0], line);

                    int v = 1;
                    bool errors = false;
                    while (v < attributes.Count() && !errors)
                    {
                        string[] AttributeParts;
                        try
                        {
                            if (attributes[v].Contains(Sep_AttribData))
                            {
                                AttributeParts = attributes[v].Split(new string[] { Sep_AttribData }, StringSplitOptions.None);

                                if (AttributeParts.Length > 2)
                                {
                                    List<string> correction = new List<string>();
                                    string attriba = "";

                                    for (int t = 1; t < AttributeParts.Length; t++)
                                    {
                                        attriba += AttributeParts;
                                    }
                                    correction.Add(AttributeParts[0]);
                                    correction.Add(attriba);
                                    AttributeParts = correction.ToArray();
                                }
                            }
                            else if (attributes[v] == "" || attributes[v] == " ")
                            {
                                Bugs.Add(new Bug("Attribute cannot be blank", line, path));
                                AttributeParts = new string[] { "BugTrip", "0" };
                            }
                            else
                            {
                                Bugs.Add(new Bug("'" + Sep_AttribData + "'missing. Attribute not declared.", line, path));
                                AttributeParts = new string[] { "BugTrip", "0" };
                            }

                        }
                        catch (Exception ex)
                        {
                            Bugs.Add(new Bug("Exception decoding element attribute " + v + ", " + ex.Message, line, path));
                            errors = true;
                            AttributeParts = new string[] { "BugTrip", "0" };
                        }

                        ret = DefineElementAttributes(AttributeParts[0], AttributeParts[1], line, ret);

                        v++;
                    }
                }                
            }
            catch (Exception ex)
            {
                Bugs.Add(new Bug("Exception decoding element, " + ex.Message, line, path));
                new ExHandle(false, ex);
            }

            try
            {
                ret.Text = Cmd.RemoveVars(parts[1]);

                if (ret.Type == FF_ItemTypes.List)
                {
                    bool UseFirstRowAsHeader = false;
                    if(ret.ColumnCount == int.MaxValue) { UseFirstRowAsHeader = true; }

                    if (File.Exists(ret.Src))
                    {
                        string[] Lines = File.ReadAllLines(ret.Src);
                        foreach (string row in Lines)
                        {
                            if (UseFirstRowAsHeader)
                            {
                                string[] cells = row.Split(new string[] { "," }, StringSplitOptions.None);
                                foreach (string cell in cells) { ret.Columns.Add(cell); }
                            }
                            else
                            {
                                ret.Rows.Add(row.Split(new string[] { "," }, StringSplitOptions.None));
                            }
                            UseFirstRowAsHeader = false;
                        }
                    }
                    else if (ret.Text.Contains(","))
                    {
                        Form2.Cw(ret.Text);
                        string[] Cells = ret.Text.Split(new string[] { "," }, StringSplitOptions.None);

                        if (ret.ColumnCount != int.MaxValue)
                        {
                            if (ret.Text.Contains("\n"))
                            {
                                string[] Rows = ret.Text.Split(new string[] { "\n" }, StringSplitOptions.None);
                                foreach (string Row in Rows)
                                {
                                    if (UseFirstRowAsHeader && ret.ColumnCount > 0)
                                    {
                                        ret.Columns.AddRange(Row.Split(new string[] { "," }, StringSplitOptions.None));
                                        UseFirstRowAsHeader = false;
                                    }
                                    else
                                    {
                                        ret.Rows.Add(Row.Split(new string[] { "," }, StringSplitOptions.None));
                                    }                     
                                }
                            }
                            else
                            {
                                if (ret.ColumnCount < int.MaxValue && ret.ColumnCount > 0)
                                {
                                    List<string> CellsS = new List<string>();

                                    for(int i = 0; i < Cells.Length; i++)
                                    {
                                        if (i < ret.ColumnCount)
                                        {
                                            ret.Columns.Add(Cells[i]);
                                        }
                                        else if(CellsS.Count == ret.ColumnCount)
                                        {
                                            ret.Rows.Add(CellsS.ToArray());
                                            CellsS = new List<string>();
                                        }
                                        if (i > ret.ColumnCount)
                                        {
                                            CellsS.Add(Cells[i]);
                                        }                                        
                                    }
                                    if (CellsS.Count > 0) { ret.Rows.Add(CellsS.ToArray()); }
                                }
                                else
                                {
                                    foreach (string Cell in Cells)
                                    {
                                        ret.Rows.Add(new string[] { Cell });
                                    }
                                    for (int u = 0; u < ret.ColumnCount; u++) { ret.Columns.Add(""); }
                                }                                
                            }
                        }
                        else
                        {
                            foreach (string Cell in Cells)
                            {
                                ret.Rows.Add(new string[] { Cell });
                            }
                            ret.Columns.Add(ret.Label);
                        }
                        if (ret.Columns.Count == 0)
                        {
                            Form2.Cw("No Columns detected");
                            if (ret.ColumnCount > 0 && ret.ColumnCount < int.MaxValue) { for (int u = 0; u < ret.ColumnCount; u++) { ret.Columns.Add(""); } }
                            else { ret.Columns.Add(""); }
                        }
                    }
                    else
                    {
                        if(ret.ColumnCount > 0 && ret.ColumnCount != int.MaxValue)
                        { ret.Columns.Add(ret.Text); }
                        else
                        { ret.Rows.Add(new string[] { ret.Text }); ret.Columns.Add(ret.Label); }
                    }

                    Form2.Cw("List data, ColumnsCount = " + ret.ColumnCount + ". Rows("+ ret.Rows.Count + "). Coloumns(" + ret.Columns.Count + ")");
                }
                else if (ret.Type == FF_ItemTypes.EditableComboBox)
                {
                    ret.Text = parts[1].Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries)[0];
                }
                else
                {
                    ret.Text = parts[1].ToString();
                }
            }
            catch (Exception ex) { Bugs.Add(new Bug("Exception setting element text, " + ex.Message, line, path)); }

            return ret;
        }

        void SetPageControlAttribures(FF_Item item, int line)
        {
            #region Location and Padding
            if (item.Pads != null)
            {
                this.Padding = item.Pads;
            }
            else
            {
                this.Padding = StandardPadding;
                item.Pads = StandardPadding;
            }

            if (item.Position == null)
            {
                this.Location = new Point(int.MaxValue, int.MaxValue);
                item.Position = new Point(int.MaxValue, int.MaxValue);
            }
            else
            {
                this.Location = item.Position;
            }
            #endregion

            #region Size
            if (item.ElementSize != new Size(int.MaxValue, int.MaxValue))
            {
                if (item.ElementSize != null)
                {
                    this.Size = item.ElementSize;
                }
                if (item.ElementSize.Width == 1)
                {
                    this.Size = new System.Drawing.Size(this.Width, item.ElementSize.Height);
                    item.ElementSize = new System.Drawing.Size(this.Width, item.ElementSize.Height);
                }
                if (item.ElementSize.Height == 1)
                {
                    this.Size = new System.Drawing.Size(item.ElementSize.Width, this.Height);
                    item.ElementSize = new System.Drawing.Size(item.ElementSize.Width, this.Height);
                }
                if (item.ElementSize.Width == 0)
                {
                    this.Size = new System.Drawing.Size(76, item.ElementSize.Height);
                    item.ElementSize = new System.Drawing.Size(76, item.ElementSize.Height);
                }
                if (item.ElementSize.Height == 0)
                {
                    this.Size = new System.Drawing.Size(item.ElementSize.Width, 50);
                    item.ElementSize = new System.Drawing.Size(item.ElementSize.Width, 30);
                }
                if (item.ElementSize.Width == int.MaxValue)
                {
                    this.Size = new System.Drawing.Size(this.Width, item.ElementSize.Height);
                    item.ElementSize = new System.Drawing.Size(this.Width, item.ElementSize.Height);
                }
                if (item.ElementSize.Height == int.MaxValue)
                {
                    this.Size = new System.Drawing.Size(item.ElementSize.Width, this.Height);
                    item.ElementSize = new System.Drawing.Size(item.ElementSize.Width, this.Height);
                }
            }
            #endregion

            #region Name, Color
            if (item.ForeColor != Color.Transparent)
            { this.ForeColor = item.ForeColor; }
            else
            {
                this.ForeColor = this.ForeColor;
                if (item.Type == FF_ItemTypes.TextBox ||
                item.Type == FF_ItemTypes.EditableComboBox ||
                item.Type == FF_ItemTypes.NonEditableComboBox)
                { this.ForeColor = Color.Black; }
            }

            if (item.BackColor != Color.Transparent)
            { this.BackColor = item.BackColor; }
            else
            {
                this.BackColor = this.BackColor;
                if (item.Type == FF_ItemTypes.TextBox ||
                item.Type == FF_ItemTypes.EditableComboBox ||
                item.Type == FF_ItemTypes.NonEditableComboBox)
                { this.BackColor = Color.Silver; }
            }
            #endregion

            #region Text
            try
            {
                if (!string.IsNullOrEmpty(item.Text)) { this.Text = item.Text; }
                
            }
            catch (Exception ex)
            {
                new ExHandle(false, ex);
            }
            #endregion

            #region Font
            this.Font = item.Font;
            #endregion

            if (item.Src.EndsWith(".ico") && File.Exists(item.Src))
            {
                this.Icon = new Icon(item.Src);
            }            
        }

        Control AssignGeneralControlAttributes(FF_Item item, Control cur, int line)
        {

            #region Location and Padding
            if (item.Pads != null)
            {
                cur.Padding = item.Pads;
            }
            else
            {
                cur.Padding = StandardPadding;
                item.Pads = StandardPadding;
            }

            if (item.Position == null)
            {
                cur.Location = new Point(int.MaxValue, int.MaxValue);
                item.Position = new Point(int.MaxValue, int.MaxValue);
            }
            else
            {
                cur.Location = item.Position;
            }
            #endregion

            #region Size
            if (item.ElementSize != new Size(int.MaxValue, int.MaxValue))
            {
                if (item.ElementSize != null)
                {
                    cur.Size = item.ElementSize;
                }
                else
                {
                    cur.MaximumSize = new Size(this.Width - (this.Padding.Left + this.Padding.Right), int.MaxValue);
                }
                if (item.ElementSize.Width == 1)
                {
                    cur.Size = new System.Drawing.Size(this.Width - (this.Padding.Left + this.Padding.Right), item.ElementSize.Height);
                    item.ElementSize = new System.Drawing.Size(this.Width - (this.Padding.Left + this.Padding.Right), item.ElementSize.Height);
                }
                if (item.ElementSize.Height == 1)
                {
                    cur.Size = new System.Drawing.Size(item.ElementSize.Width, this.Height - (this.Padding.Top + this.Padding.Bottom));
                    item.ElementSize = new System.Drawing.Size(item.ElementSize.Width, this.Height - (this.Padding.Top + this.Padding.Bottom));
                }
                if (item.ElementSize.Width == 2)
                {
                    cur.Size = new System.Drawing.Size(this.Width, item.ElementSize.Height);
                    item.ElementSize = new System.Drawing.Size(this.Width, item.ElementSize.Height);
                }
                if (item.ElementSize.Height == 2)
                {
                    cur.Size = new System.Drawing.Size(item.ElementSize.Width, this.Height);
                    item.ElementSize = new System.Drawing.Size(item.ElementSize.Width, this.Height);
                }
                if (item.ElementSize.Width == 0)
                {
                    cur.Size = new System.Drawing.Size(76, item.ElementSize.Height);
                    item.ElementSize = new System.Drawing.Size(76, item.ElementSize.Height);
                }
                if (item.ElementSize.Height == 0)
                {
                    cur.Size = new System.Drawing.Size(item.ElementSize.Width, 50);
                    item.ElementSize = new System.Drawing.Size(item.ElementSize.Width, 30);
                }
                if (item.ElementSize.Width == int.MaxValue)
                {
                    cur.Size = new System.Drawing.Size(cur.Width, item.ElementSize.Height);
                    item.ElementSize = new System.Drawing.Size(cur.Width, item.ElementSize.Height);
                }
                if (item.ElementSize.Height == int.MaxValue)
                {
                    cur.Size = new System.Drawing.Size(item.ElementSize.Width, cur.Height);
                    item.ElementSize = new System.Drawing.Size(item.ElementSize.Width, cur.Height);
                }
            }
            if (cur.Size.Width == int.MaxValue || cur.Size.Width == 65535)
            {
                cur.Width = this.Width - (Padding.Left + Padding.Right);
                item.ElementSize.Width = this.Width - (Padding.Left + Padding.Right);
            }
            if (cur.Size.Height == int.MaxValue || cur.Size.Height == 65535)
            {
                cur.Height = this.Height - (Padding.Left + Padding.Right);
                item.ElementSize.Height = this.Height - (Padding.Left + Padding.Right);
            }
            #endregion

            #region Name, Color
            cur.Name = cur.GetType().ToString() + line.ToString();
            cur.AccessibleDescription = "Element " + line.ToString();
            item.Label = cur.Name;
            cur.TabIndex = line;
            cur.Click += new System.EventHandler(this.Button1_Click);

            if (item.ForeColor != Color.Transparent)
            { cur.ForeColor = item.ForeColor; }
            else
            {
                cur.ForeColor = this.ForeColor;
                if (item.Type == FF_ItemTypes.TextBox ||
                item.Type == FF_ItemTypes.EditableComboBox ||
                item.Type == FF_ItemTypes.NonEditableComboBox)
                { cur.ForeColor = Color.Black; }
            }

            if (item.BackColor != Color.Transparent)
            { cur.BackColor = item.BackColor; }
            else
            {
                cur.BackColor = this.BackColor;
                if (item.Type == FF_ItemTypes.TextBox ||
                item.Type == FF_ItemTypes.EditableComboBox ||
                item.Type == FF_ItemTypes.NonEditableComboBox)
                { cur.BackColor = Color.Silver; }
            }
            #endregion
            
            #region Text
            try
            {
                if (item.Type != FF_ItemTypes.PictureBox &&
                    item.Type != FF_ItemTypes.List &&
                    item.Type != FF_ItemTypes.Panel &&
                    item.Type != FF_ItemTypes.Space)
                {
                    cur.Text = item.Text;
                }
                else if(item.Type == FF_ItemTypes.EditableComboBox || item.Type == FF_ItemTypes.EditableComboBox)
                {
                    if (item.Text.Contains(","))
                    {
                        cur.Text = item.Text.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries)[0];
                    }
                }
            }
            catch (Exception ex)
            {
                new ExHandle(false, ex);
            }
            #endregion

            #region Font
            cur.Font = item.Font;
            #endregion

            return cur;
        }

        Control MakeElement(FF_Item item, int line)
        {             
            try
            {
                switch (item.Type)
                {
                    case FF_ItemTypes.TextBox:
                        TextBox tb = new TextBox();
                        tb.Multiline = true;
                        tb.BorderStyle = BorderStyle.FixedSingle;
                        tb.ForeColor = Color.Black;
                        tb.BackColor = Color.Silver;
                        tb.Size = new Size(200, 27);
                        return AssignGeneralControlAttributes(item, tb, line);
                        break;
                    case FF_ItemTypes.Button:
                        Button b = new System.Windows.Forms.Button();
                        b.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                        b.UseVisualStyleBackColor = true;
                        b.FlatAppearance.BorderSize = item.LineThickness;
                        b.Size = new Size(120, 33);
                        return AssignGeneralControlAttributes(item, b, line);
                        break;
                    case FF_ItemTypes.Label:
                        Label L = new Label();
                        SizeF dmx = TextRenderer.MeasureText(item.Text, item.Font, new Size(this.Width - (this.Padding.Right + this.Padding.Left), this.Height), TextFormatFlags.NoPadding);
                        L.Size = new Size((int)(dmx.Width + 25), (int)(dmx.Height + 10));
                        L.AutoSize = true;
                        return AssignGeneralControlAttributes(item, L, line);
                        break;
                    case FF_ItemTypes.Panel:
                        return AssignGeneralControlAttributes(item, new Panel() { Size = new Size(150, 150)}, line);
                        break;
                    case FF_ItemTypes.LinkLabel:
                        LinkLabel l = new LinkLabel();
                        l.ActiveLinkColor = System.Drawing.Color.Yellow;
                        l.AutoSize = true;
                        if (item.ForeColor != Color.Transparent)
                        {
                            l.LinkColor = item.ForeColor;
                        }
                        else
                        {
                            l.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
                        }
                        l.TabStop = true;
                        l.VisitedLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
                        l.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.LinkLabel1_LinkClicked);
                        SizeF dmsx = TextRenderer.MeasureText(item.Text, item.Font, new Size(this.Width - (this.Padding.Right + this.Padding.Left), this.Height), TextFormatFlags.NoPadding);
                        l.Size = new Size((int)(dmsx.Width + 25), (int)(dmsx.Height + 10));
                        return AssignGeneralControlAttributes(item, l, line);
                        break;
                    case FF_ItemTypes.CheckBox:
                        CheckBox cb = new CheckBox();
                        cb.UseVisualStyleBackColor = true;
                        if (item.Checked)
                        {
                            cb.Checked = true;
                            cb.CheckState = System.Windows.Forms.CheckState.Checked;
                        }
                        else
                        {
                            cb.Checked = false;
                            cb.CheckState = System.Windows.Forms.CheckState.Unchecked;
                        }
                        cb.Size = new Size(this.Width - (this.Padding.Right + this.Padding.Left), 40);
                        return AssignGeneralControlAttributes(item, cb, line);
                        break;
                    case FF_ItemTypes.PictureBox:
                        PictureBox pb = new PictureBox();
                        try
                        {
                            if (File.Exists(item.Src))
                            {
                                Image img = Image.FromFile(item.Src);
                                pb.Image = img;
                                if (img.Width < this.Width/2)
                                {
                                    pb.Size = new Size(img.Width, img.Height);
                                }
                                else
                                {
                                    pb.Size = new Size(this.Width / 2, this.Width / 2);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Bugs.Add(new Bug("Exception while loading image, " + ex.Message, line, path));
                        }
                        pb.BackgroundImageLayout = ImageLayout.Zoom;
                        pb.TabStop = false;
                        pb.Visible = true;
                        pb.ErrorImage = this.Icon.ToBitmap();
                        pb.WaitOnLoad = false;
                        pb.BackColor = Color.OrangeRed;
                        return AssignGeneralControlAttributes(item, new Label(), line);
                        break;
                    case FF_ItemTypes.List:
                        ListView lv = new ListView();
                        lv.HideSelection = false;
                        lv.UseCompatibleStateImageBehavior = true;
                        lv.View = System.Windows.Forms.View.Details;
                        lv.FullRowSelect = true;
                        int ColSize = 150;
                        if(item.Columns.Count > 0 && item.ColumnCount < int.MaxValue)
                        {
                            if (item.ElementSize.Width > 5)
                            {
                                ColSize = item.ElementSize.Width / item.Columns.Count;
                            }
                            else
                            {
                                ColSize = this.Width / item.Columns.Count;
                            }
                        }             
                        foreach(string header in item.Columns)
                        {
                            var columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
                            columnHeader1.Text = header;
                            columnHeader1.Width = ColSize;
                            lv.Columns.Add(columnHeader1);
                        }
                        foreach (string[] Row in item.Rows)
                        {
                            lv.Items.Add(new ListViewItem(Row, -1));
                        }
                        lv.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize);
                        lv.View = System.Windows.Forms.View.Details;
                        lv.Size = new Size(this.Width - (Padding.Left + Padding.Right + 40), 250);

                        return AssignGeneralControlAttributes(item, lv, line);
                        break;
                    case FF_ItemTypes.EditableComboBox:
                        var ecB = new ComboBox();
                        ecB.Items.AddRange(item.Text.Split(new string[] { "," }, StringSplitOptions.None));
                        ecB.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                        ecB.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
                        ecB.FormattingEnabled = false;
                        ecB.BackColor = Color.Silver;
                        ecB.ForeColor = Color.Black;
                        ecB.AutoCompleteCustomSource.AddRange(item.Text.Split(new string[] { "," }, StringSplitOptions.None));
                        ecB.Size = new Size(200, 28);
                        return AssignGeneralControlAttributes(item, ecB, line);
                        break;
                    case FF_ItemTypes.NonEditableComboBox:
                        var cB = new ComboBox();
                        cB.Items.AddRange(item.Text.Split(new string[] { "," }, StringSplitOptions.None));
                        cB.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                        cB.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
                        cB.BackColor = Color.Silver;
                        cB.ForeColor = Color.Black;
                        cB.FormattingEnabled = false;
                        cB.Size = new Size(200, 28);
                        return AssignGeneralControlAttributes(item, cB, line);
                        break;
                    case FF_ItemTypes.Space:
                        var pn = new Panel();
                        pn.Size = new Size(20, 20);
                        return AssignGeneralControlAttributes(item, pn, line);
                        return null;
                        break;
                    case FF_ItemTypes.PageSetting:
                        SetPageControlAttribures(item, line);
                        return null;
                        break;
                    default:
                        Bugs.Add(new Bug("Unrecognised control type to create", line, path));
                        new LogEvent(LogEventTypes.UnexpectedProblem, "EasyInterfaceScriptInterface> MakeElement> switch for item.Type return default. item.Type value is '" + item.Type + "'.");
                        return null;
                        break;
                }

            }
            catch (Exception ex)
            {
                Bugs.Add(new Bug("Exception creating control, " + ex.Message, line, path));
                new ExHandle(false, ex);
                return null;
            }            
        }

        void TextInterpreter(string[] elements)
        {
            
            if (elements.Length == 1 && elements[0].Contains(Sep_Element.Substring(1)))
            {
                new LogEvent(LogEventTypes.UnexpectedProblem, "EIS_Viewer.cs> TextInterpreter([" + elements.Length + " elements])> Possible encoding error in script. ");
                elements = elements[0].Split(new string[] { Sep_Element.Substring(1) }, StringSplitOptions.None);
            }

            for (int l = 0; l < elements.Length; l++)
            {
                if (l == 0 && !elements[0].StartsWith(Sep_FirstElement))
                { Bugs.Add(new Bug("First Element did not contain " + Sep_FirstElement, l+1, path)); }
                else if(l == 0)
                { elements[l] = elements[l].Substring(Sep_FirstElement.Length); }

                FF_Item curElement = DefineElement(elements[l], l+1);

                if (curElement != null)
                {
                    try
                    {
                        Control c = MakeElement(curElement, l + 1);
                        if (c != null)
                        {
                            ScriptControls.Add(c);
                            if (curElement != null) { ScriptItems.Add(curElement); }
                            else
                            {
                                new LogEvent(LogEventTypes.UnexpectedProblem, "EIS_Viewer.cs> TextInterpreter> Control loaded and successful while curElement was null");
                                Bugs.Add(new Bug("Control loaded and successful while element reference was null, the control will not be able to respond to input", l + 1, path));
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        new ExHandle(true, ex);
                        Bugs.Add(new Bug("Exception while creating control, " + ex.Message, l+1, path));
                    }
                }
                else
                {
                    Form2.Cw("Invalid Element: " + elements[l]);
                }
            }
        }
        
        public static Control FindFocusedControl(Control control)
        {
            var container = control as IContainerControl;
            while (container != null)
            {
                control = container.ActiveControl;
                container = control as IContainerControl;
            }
            return control;
        }

        void HandleClick()
        {
            try
            {
                bool matched = false;
                Control cur = FindFocusedControl(this);
                if (cur!=null)
                {
                    for (int c = 0; c < Controls.Count; c++)
                    {
                        if (cur.Name == Controls[c].Name)
                        {
                            matched = true;
                            //MessageBox.Show("Click came from " + cur.Name + " [" + cur.AccessibleDescription + "]");
                            Form2.Cw("Click came from " + cur.Name + " [" + cur.AccessibleDescription + "]");
                        }
                    }
                }

                if (matched == false)
                {
                    new NB("Could not match element with action, Control identifier unrecognised. " + cur.AccessibleDescription);
                    new LogEvent(LogEventTypes.UnexpectedProblem, "EasyInterfaceScriptViewer.cs>Button1_Click> Control could not be identified. " + Controls.Count + " controls loaded, " + cur.AccessibleDescription + " id could not be found.");
                }

            }
            catch (Exception ex)
            {
                new ExHandle(ex, "Could not handle click event, ", false, true);
            }
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            HandleClick();
        }

        private void LinkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            HandleClick();
        }
        
        private void EIS_Viewer_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                new EIS_Editor(SourceData);
            }
        }
    }

}