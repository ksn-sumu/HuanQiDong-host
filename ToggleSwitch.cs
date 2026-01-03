using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace HuanQiDongHost.Controls
{
    public class ToggleSwitch : Control
    {
        private bool _checked;

        public ToggleSwitch()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.UserPaint, true);

            Size = new Size(54, 26);
            Cursor = Cursors.Hand;
        }

        [DefaultValue(false)]
        public bool Checked
        {
            get => _checked;
            set
            {
                if (_checked == value) return;
                _checked = value;
                Invalidate();
                CheckedChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public event EventHandler? CheckedChanged;

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            Checked = !Checked;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int w = Width;
            int h = Height;
            int radius = h - 2;
            int trackX = 1, trackY = 1, trackW = w - 2, trackH = h - 2;

            // 轨道颜色：开=绿色系，关=灰色系（你也可以改成项目主题色）
            Color trackColor = Checked ? Color.FromArgb(80, 170, 80) : Color.FromArgb(170, 170, 170);
            using (var trackBrush = new SolidBrush(trackColor))
            {
                FillRoundRect(g, trackBrush, new Rectangle(trackX, trackY, trackW, trackH), radius);
            }

            // 滑块
            int knobSize = h - 6;
            int knobY = 3;
            int knobX = Checked ? (w - knobSize - 3) : 3;

            using (var knobBrush = new SolidBrush(Color.White))
            using (var knobPen = new Pen(Color.FromArgb(160, 160, 160)))
            {
                g.FillEllipse(knobBrush, knobX, knobY, knobSize, knobSize);
                g.DrawEllipse(knobPen, knobX, knobY, knobSize, knobSize);
            }
        }

        private static void FillRoundRect(Graphics g, Brush b, Rectangle r, int diameter)
        {
            using var path = new System.Drawing.Drawing2D.GraphicsPath();
            int d = diameter;

            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();

            g.FillPath(b, path);
        }
    }
}
