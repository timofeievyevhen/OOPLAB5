using System.Drawing;
using System.Windows.Forms;

namespace ooplab5
{
    public class Square : Figure
    {
        private readonly int sideLen;

        public Square(Form form, int centerX, int centerY, int sideLen) : base(form, centerX, centerY)
        {
            this.sideLen = sideLen;
        }

        public override void DrawBlack()
        {
            Draw(Color.Black);
        }

        public override void HideDrawingBackGround()
        {
            Draw(form.BackColor);
        }

        private void Draw(Color color)
        {
            Graphics g = form.CreateGraphics();
            Pen pen = new Pen(color);
            g.DrawRectangle(pen, centerX - sideLen / 2, centerY - sideLen / 2, sideLen, sideLen);
        }
    }
}
