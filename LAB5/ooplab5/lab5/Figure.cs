using System.Drawing;
using System.Windows.Forms;

namespace ooplab5
{
    public abstract class Figure
    {
        protected int centerX;
        protected int centerY;
        protected readonly Form form;

        protected Figure(Form form, int centerX, int centerY)
        {
            this.form = form;
            this.centerX = centerX;
            this.centerY = centerY;
        }

        public abstract void DrawBlack();
        public abstract void HideDrawingBackGround();
        public void MoveRight()
        {
            for (int i = 0; i < 60; i++)
            {
                DrawBlack();
                System.Threading.Thread.Sleep(100);
                HideDrawingBackGround();
                centerX++;
            }
        }
    }
}
