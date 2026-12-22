using System.Drawing;
using System.Windows.Forms;

namespace ooplab5
{
    public class Rhomb : Figure
    {
        private readonly int horLen;
        private readonly int vertLen;

        public Rhomb(Form form, int centerX, int centerY, int horLen, int vertLen) : base(form, centerX, centerY)
        {
            this.horLen = horLen;
            this.vertLen = vertLen;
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
            Point[] points =
            {
                new Point(centerX, centerY - vertLen / 2),
                new Point(centerX + horLen / 2, centerY),
                new Point(centerX, centerY + vertLen / 2),
                new Point(centerX - horLen / 2, centerY)
            };

            Graphics g = form.CreateGraphics();
            Pen pen = new Pen(color);
            g.DrawPolygon(pen, points);

        }
    }
}
