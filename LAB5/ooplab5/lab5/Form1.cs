using System;
using System.Windows.Forms;

namespace ooplab5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonCircle_Click(object sender, EventArgs e)
        {
            Figure figure = new Circle(this, 90, 100, 60);
            figure.MoveRight();
        }

        private void buttonRhomb_Click(object sender, EventArgs e)
        {
            Figure figure = new Rhomb(this, 90, 100, 140, 80);
            figure.MoveRight();
        }

        private void buttonSquare_Click(object sender, EventArgs e)
        {
            Figure figure = new Square(this, 90, 100, 120);
            figure.MoveRight();
        }
    }
}
