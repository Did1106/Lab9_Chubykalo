using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab9_Chubykalo
{
    public partial class Form1 : Form
    {
        private float paramA = 50f; // Коефіцієнт розміру графіка
        private float centerX, centerY;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnDraw_Click(object sender, EventArgs e)
        {
            if (float.TryParse(txtA.Text.Replace('.', ','), out float aVal))
            {
                paramA = aVal;
                pictureBox1.Invalidate();
            }
            else
            {
                MessageBox.Show("Будь ласка, введіть коректне число.");
            }
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            centerX = pictureBox1.Width / 2f;
            centerY = pictureBox1.Height / 2f;

            DrawAxes(g);
            DrawGraph(g);
        }

        private void DrawAxes(Graphics g)
        {
            Pen axisPen = new Pen(Color.Black, 2);
            Font font = new Font("Arial", 10);
            Brush brush = Brushes.Black;

            g.DrawLine(axisPen, 0, centerY, pictureBox1.Width, centerY);
            g.DrawLine(axisPen, centerX, 0, centerX, pictureBox1.Height);

            g.DrawLine(axisPen, pictureBox1.Width - 15, centerY - 5, pictureBox1.Width, centerY);
            g.DrawLine(axisPen, pictureBox1.Width - 15, centerY + 5, pictureBox1.Width, centerY);
            g.DrawLine(axisPen, centerX - 5, 15, centerX, 0);
            g.DrawLine(axisPen, centerX + 5, 15, centerX, 0);

            g.DrawString("X", font, brush, pictureBox1.Width - 25, centerY + 10);
            g.DrawString("Y", font, brush, centerX + 10, 5);
            g.DrawString("0", font, brush, centerX + 5, centerY + 5);

            for (int i = 50; i < Math.Max(pictureBox1.Width, pictureBox1.Height); i += 50)
            {
                g.DrawLine(axisPen, centerX + i, centerY - 3, centerX + i, centerY + 3);
                g.DrawLine(axisPen, centerX - i, centerY - 3, centerX - i, centerY + 3);
                g.DrawString(i.ToString(), font, brush, centerX + i - 15, centerY + 5);
                g.DrawString((-i).ToString(), font, brush, centerX - i - 20, centerY + 5);

                g.DrawLine(axisPen, centerX - 3, centerY + i, centerX + 3, centerY + i);
                g.DrawLine(axisPen, centerX - 3, centerY - i, centerX + 3, centerY - i);
            }
        }

        private void DrawGraph(Graphics g)
        {
            Pen graphPen = new Pen(Color.Red, 2);

            float tMin = -30f;
            float tMax = 30f;
            float step = 0.05f;

            PointF? prevPoint = null;

            for (float t = tMin; t <= tMax; t += step)
            {
                // Захист від ділення на нуль (асимптота при t = -1)
                if (Math.Abs(t + 1.0f) < 0.1f)
                {
                    prevPoint = null; // Розриваємо лінію
                    continue;
                }

                // ВАРІАНТ 25: Декартів лист
                // x = (3 * a * t) / (1 + t^3)
                // y = (3 * a * t^2) / (1 + t^3)
                float denominator = 1f + (t * t * t);
                float mathX = (3f * paramA * t) / denominator;
                float mathY = (3f * paramA * t * t) / denominator;

                float screenX = centerX + mathX;
                float screenY = centerY - mathY;

                PointF currentPoint = new PointF(screenX, screenY);

                // Малюємо лінію, якщо точки не розлітаються в нескінченність
                if (prevPoint.HasValue && Math.Abs(screenX - prevPoint.Value.X) < 150 && Math.Abs(screenY - prevPoint.Value.Y) < 150)
                {
                    g.DrawLine(graphPen, prevPoint.Value, currentPoint);
                }

                prevPoint = currentPoint;
            }
        }
    }
}