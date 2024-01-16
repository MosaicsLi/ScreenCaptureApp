using System;
using System.Drawing;
using System.Windows.Forms;

namespace ScreenCaptureApp
{
    public partial class ScreenSelectionForm : Form
    {
        private Point startPoint;
        private Rectangle selectedRegion;

        public Rectangle SelectedRegion => selectedRegion;

        public ScreenSelectionForm()
        {
            InitializeComponent();
            this.TransparencyKey = Color.Red;
            this.BackColor = Color.Red;
            this.Opacity = 0.5;
            this.WindowState = FormWindowState.Maximized;
            this.TopMost = true;
            //SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            //this.BackColor = Color.FromArgb(0, 0, 0, 0);
            //TransparencyKey = Color.Transparent;
            ////this.FormBorderStyle = FormBorderStyle.None;  // 使窗体无边框
            //this.StartPosition = FormStartPosition.Manual;
            //this.Location = Screen.AllScreens[0].Bounds.Location;  // 设置窗体位置为第一个屏幕的左上角
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            // 在绘图事件中实时绘制虚线框
            using (Pen pen = new Pen(Color.Black))
            {
                pen.Color = Color.White;
                pen.Width = 10;
                pen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                e.Graphics.DrawRectangle(pen, selectedRegion);
            }
        }

        private void ScreenSelectionForm_MouseDown(object sender, MouseEventArgs e)
        {
            // 记录鼠标按下时的起始点
            startPoint = e.Location;
        }

        private void ScreenSelectionForm_MouseMove(object sender, MouseEventArgs e)
        {
            // 更新选取的区域并实时刷新窗体
            if (e.Button == MouseButtons.Left)
            {
                selectedRegion = GetRect(startPoint, e.Location);
                Invalidate();
            }
        }

        private void ScreenSelectionForm_MouseUp(object sender, MouseEventArgs e)
        {
            // 计算选择的区域
            if (e.Button == MouseButtons.Left)
            {
                selectedRegion = GetRect(startPoint, e.Location);

                // 关闭窗体
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private Rectangle GetRect(Point start, Point current)
        {
            int x = Math.Min(start.X, current.X);
            int y = Math.Min(start.Y, current.Y);
            int width = Math.Abs(start.X - current.X);
            int height = Math.Abs(start.Y - current.Y);

            return new Rectangle(x, y, width, height);
        }
    }
}
