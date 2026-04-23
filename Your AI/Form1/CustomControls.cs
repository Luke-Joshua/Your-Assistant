using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;


namespace Your_AI
{

    #region Circular ProgressBar
    [Serializable]
    public class CircleSections
    {
        public Color Color1 { get; set; }
        public Color Color2 { get; set; }
        public string Text { get; set; }
        public Color TextColor { get; set; }
        public Font TextFont { get; set; }
        public Image Item { get; set; }
        public double StartAngle { get; set; }
        public double SweepAngle { get; set; }
        public int SweepThickness { get; set; }
        public float BrushAngle { get; set; }
        public bool IgnoreClick { get; set; }
        public EventHandler ClickHandler { get; set; }

        public CircleSections()
        {
            Color1 = Color.FromArgb(180, 255, 255, 255);
            Color2 = Color.FromArgb(180, 255, 255, 255);

            TextColor = Color.LightGray;
            Text = "";
            TextFont = new Font("Segoe UI", 11);

            Item = null;

            SweepAngle = 360;
            StartAngle = 0;
            SweepThickness = 45;
        }
    }

    public class CircleUI : Control
    {
        #region Variables
        private int _Value;
        private Color _ProgressColor1;
        private Color _ProgressColor2;
        private Color _CenterColor1;
        private Color _CenterColor2;
        private int _SectorCount;
        private int _LineThickness;
        private int _StartAngle;
        private int _CoreSize;
        private string _TopText;
        private string _BottomText;
        public List<CircleSections> Sections;
        public EventHandler CoreClickHandler { get; set; }

        #endregion
        #region Custom Properties
        public int Value
        {
            get { return _Value; }
            set
            {
                if (value > 100)
                    value = 100;
                _Value = value;
                Invalidate();
            }
        }
                
        public string TextTop
        {
            get { return _TopText; }
            set { _TopText = value; Invalidate(); }
        }

        public string TextBottom
        {
            get { return _BottomText; }
            set { _BottomText = value; Invalidate(); }
        }

        public Font ExtraFont { get; set; }
        public Color ExtraFontColor { get; set; }
        public float CoreBrushAngle { get; set; }
        public bool UseHighQualityRendering { get; set; }

        public Color CoreColor1
        {
            get { return _CenterColor1; }
            set { _CenterColor1 = value; Invalidate(); }
        }

        public Color CoreColor2
        {
            get { return _CenterColor2; }
            set { _CenterColor2 = value; Invalidate(); }
        }
        
        public int StartAngle
        {
            get { return _StartAngle; }
            set { _StartAngle = value; Invalidate(); }
        }
        public int SectorCount
        {
            get { return _SectorCount; }
            set { _SectorCount = value; Invalidate(); }
        }

        public int CoreSize
        {
            get { return _CoreSize; }
            set { _CoreSize = value; Invalidate(); }
        }

        public int LineThickness
        {
            get { return _LineThickness; }
            set { _LineThickness = value; Invalidate(); }
        }

        public Color ProgressColor1
        {
            get { return _ProgressColor1; }
            set
            {
                _ProgressColor1 = value;
                Invalidate();
            }
        }

        public Color ProgressColor2
        {
            get { return _ProgressColor2; }
            set
            {
                _ProgressColor2 = value;
                Invalidate();
            }
        }

        #endregion
        #region EventArgs

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            SetStandardSize();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            SetStandardSize();
        }

        protected override void OnPaintBackground(PaintEventArgs p)
        {
            base.OnPaintBackground(p);
        }

        #endregion

        public CircleUI()
        {
            Size = new Size(300, 300);
            Font = new Font("Segoe UI", 15);
            MinimumSize = new Size(50, 50);
            DoubleBuffered = true;

            _ProgressColor1 = Color.FromArgb(92, 92, 92);
            _ProgressColor2 = Color.FromArgb(92, 92, 92);
            _TopText = "";
            _BottomText = "";
            _CenterColor1 = Color.DarkGray;
            _CenterColor2 = Color.DarkGray;
            StartAngle = -90;
            Sections = new List<CircleSections>();
            CoreSize = 130;
            LineThickness = 15;
            _Value = 100;
            SectorCount = 0;
            UseHighQualityRendering = true;

            ExtraFont = new Font("Segoe UI", 9);
            ExtraFontColor = Color.LightGray;
        }

        private void SetStandardSize()
        {
            int _Size = Math.Max(Width, Height);
            Size = new Size(_Size, _Size);
        }

        public void Increment(int Val)
        {
            this._Value += Val;
            Invalidate();
        }

        public void Decrement(int Val)
        {
            this._Value -= Val;
            Invalidate();
        }
        
        private void MakeSectors()
        {
            Random r = new Random();
            for (int b = 0; b < SectorCount; b++)
            {
                int sweepangle = (360 - SectorCount) / SectorCount;
                int startangle = ((360 / SectorCount) * b);


                CircleSections s = new CircleSections()
                {
                    SweepAngle = sweepangle,
                    StartAngle = startangle,
                    SweepThickness = LineThickness*3,
                    Color1 = Color.FromArgb(180, 20, 20, b * (255 / SectorCount)),
                    Color2 = Color.FromArgb(180, r.Next(0, 250), r.Next(10, 255), r.Next(5, 245)),
                    Text = r.Next(0, 250).ToString(),
                };
                Sections.Add(s);
            }
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            //Get mouse position according to centre
            double Xval = e.X +  - (this.Width / 2);
            double Yval = e.Y + - (this.Width / 2);

            //Find the distance from the mouse to the centre
            double Radious = Math.Sqrt(Math.Pow(0-Xval,2) + Math.Pow(0-Yval, 2));

            //Undo the radious calc
            double Xafter = Xval / Radious;
            double Yafter = Yval / Radious;

            //Get the radions to later turn into x and y angles from the centre
            double Xradion = Math.Acos(Xafter);
            double Yradion = Math.Asin(Yafter);

            //Turn the radions into X and Y angles from the centre
            double XCirAngle = Xradion * (180/Math.PI);
            double YCirAngle = Yradion * (180/Math.PI);//57.296

            //Deduce the degrees from the X and Y angles, Might not be the best way todo this
            double degree;
            if (YCirAngle >= 0)
            {
                degree = XCirAngle;
            }
            else if (YCirAngle < 0 && XCirAngle <=0)
            {
                degree = XCirAngle + (Math.Abs(YCirAngle)*2);
            }
            else
            {
                degree = 360 - XCirAngle;
            }

            //degree = degree + 15;
            if (Radious <= ( (CoreSize / 2) + (LineThickness / 2)))
            {
                if (CoreClickHandler!=null)
                {
                    CoreClickHandler.BeginInvoke(this, e, null, this);
                }                
            }
            else
            {
                ///Use degrees to get the sector and use the radius to find out if it is valid or in the core
                try
                {
                    if (degree < 361 || degree >= 0)
                    {
                        bool handled = false;
                        for (int r = 0; r < Sections.Count; r++)
                        {
                            CircleSections sec = Sections[r];

                            if (!handled && !sec.IgnoreClick && degree >= sec.StartAngle && degree <= sec.StartAngle + sec.SweepAngle && sec.ClickHandler != null)
                            {
                                handled = true;

                                Color Was1 = sec.Color1;
                                Color Was2 = sec.Color2;

                                sec.Color1 = Color.LightGray;
                                sec.Color2 = Color.LightGray;

                                sec.ClickHandler.Invoke(null, e);
                                Update();

                                sec.Color1 = Was1;
                                sec.Color2 = Was2;
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Angel was beyond 360 or bellow 0");
                    }
                }
                catch (InvalidOperationException tex)
                {
                    if (tex.Message != "Collection was modified; enumeration operation may not execute.")
                    {
                        new ExHandle(tex, true);
                    }
                }
                catch (Exception ex)
                {
                    if (ex.Message != "Collection was modified; enumeration operation may not execute.")
                    {
                        new ExHandle(ex, true);
                    }
                }
            }            
            Invalidate();
        }

        protected override void OnMouseHover(EventArgs e)
        {
            base.OnMouseHover(e);
            //Manage hover event
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (Bitmap bitmap = new Bitmap(this.Width, this.Height))
            {
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    if (SectorCount > 0)
                    {
                        Sections.Clear();
                        MakeSectors();
                    }
                    if(UseHighQualityRendering)
                    { graphics.SmoothingMode = SmoothingMode.HighQuality; }
                    else
                    { graphics.SmoothingMode = SmoothingMode.Default; }
                    
                    graphics.Clear(this.BackColor);

                    //Get a rect for the core so that other factors can be set, remember this control is always perfectly square
                    Rectangle Core = new Rectangle((Width / 2) - (CoreSize / 2), (Height / 2) - (CoreSize / 2), CoreSize, CoreSize);

                    for (int n = 0; n < Sections.Count; n++)
                    {
                        CircleSections cur = Sections[n];

                        using (LinearGradientBrush brush = new LinearGradientBrush(this.ClientRectangle, cur.Color1, cur.Color2, cur.BrushAngle))
                        {
                            using (Pen pen = new Pen(new LinearGradientBrush(this.ClientRectangle, cur.Color1, cur.Color2,cur.BrushAngle),cur.SweepThickness+(LineThickness)))
                            {
                                //Draw Sectors
                                pen.StartCap = LineCap.Flat;
                                pen.EndCap = LineCap.Flat;
                                graphics.DrawArc(pen,
                                    (cur.SweepThickness + ( LineThickness)) / 2,
                                    (cur.SweepThickness + ( LineThickness)) / 2,
                                    (this.Height) - (cur.SweepThickness + ( LineThickness)),
                                    (this.Height) - (cur.SweepThickness + ( LineThickness)),
                                    (float)cur.StartAngle,
                                    (float)cur.SweepAngle);

                                int Radius = ((this.Height - (cur.SweepThickness)) / 2);
                                double CentreArchAngle = (cur.StartAngle + (cur.SweepAngle / 2));

                                if (cur.Item != null)
                                {
                                    Bitmap Bmp = new Bitmap(cur.Item);

                                    Point Loc = new Point(
                                        (cur.SweepThickness / 2) + (int)(Radius * Math.Cos(Math.PI * (CentreArchAngle / 180))) + Radius - (int)(Bmp.Width*0.5),
                                        (cur.SweepThickness / 2) + (int)(Radius * Math.Sin(Math.PI * (CentreArchAngle / 180))) + Radius - (int)(Bmp.Height*0.5));
                                    graphics.DrawImage(Bmp, Loc);

                                    if (cur.Text != "" && cur.Item != null)
                                    {
                                        SizeF Sl = graphics.MeasureString(cur.Text, ExtraFont);

                                        Point LocB = new Point(
                                            ((cur.SweepThickness / 2) + (int)(Radius * Math.Cos(Math.PI * (CentreArchAngle / 180))) + Radius - (int)(Sl.Width / 2)),
                                            ((cur.SweepThickness / 2) + (int)(Radius * Math.Sin(Math.PI * (CentreArchAngle / 180))) + Radius - (int)(Sl.Height / 2)) + (int)(Bmp.Height*0.67));
                                        graphics.DrawString(cur.Text, cur.TextFont, new SolidBrush(cur.TextColor), LocB);
                                    }

                                    Thread.Sleep(5);
                                    Bmp.Dispose();
                                }                               
                                else if (cur.Text != "")
                                {
                                    SizeF Sl = graphics.MeasureString(cur.Text, ExtraFont);

                                    Point Loc = new Point(
                                        (cur.SweepThickness / 2) + (int)(Radius * Math.Cos(Math.PI * (CentreArchAngle / 180))) + Radius - (int)(Sl.Width / 2),
                                        (cur.SweepThickness / 2) + (int)(Radius * Math.Sin(Math.PI * (CentreArchAngle / 180))) + Radius - (int)(Sl.Height / 2));
                                    graphics.DrawString(cur.Text, cur.TextFont, new SolidBrush(cur.TextColor), Loc);
                                }
                            }
                        }
                    }

                    using (LinearGradientBrush brush2 = new LinearGradientBrush(this.ClientRectangle, _CenterColor1, _CenterColor2, CoreBrushAngle))
                    {
                        //Drawing the core
                        graphics.FillEllipse(brush2, Core);
                    }

                    using (LinearGradientBrush brush = new LinearGradientBrush(this.ClientRectangle, this._ProgressColor1, this._ProgressColor2, (float)0))
                    {
                        //Draw main arch
                        using (Pen pen2 = new Pen(brush, LineThickness))
                        {
                            pen2.StartCap = LineCap.Round;
                            pen2.EndCap = LineCap.Round;
                            graphics.DrawArc(pen2,
                                Core.X - (LineThickness / 2),
                                Core.Y - (LineThickness / 2),
                                CoreSize + LineThickness,
                                CoreSize + LineThickness,
                                StartAngle,
                                (int)Math.Round((double)((360.0 / 100) * _Value)));
                        }
                    }

                    //Centre Text
                    SizeF MS = graphics.MeasureString(Text, Font);
                    graphics.DrawString(Text, Font, new SolidBrush(this.ForeColor), Convert.ToInt32(Width / 2 - MS.Width / 2), Convert.ToInt32(Height / 2 - MS.Height / 2));

                    //Top Text
                    MS = graphics.MeasureString(TextTop, ExtraFont);
                    graphics.DrawString(TextTop, ExtraFont, new SolidBrush(ExtraFontColor), (this.Width/2) - (MS.Width/2), Core.Y + (int)(Core.Height*0.25) - (MS.Height/2));

                    //Bottom Text
                    MS = graphics.MeasureString(TextBottom, ExtraFont);
                    graphics.DrawString(TextBottom, ExtraFont, new SolidBrush(ExtraFontColor), (this.Width / 2) - (MS.Width / 2), Core.Y + (int)(Core.Height * 0.75) - (MS.Height / 2));

                    //Draw outline
                    graphics.DrawPath(new Pen(Color.Black, 1), new GraphicsPath(FillMode.Winding));

                    e.Graphics.DrawImage(bitmap, 0, 0);

                    graphics.Dispose();
                    bitmap.Dispose();
                }
            }
        }
    }

    #endregion
}
