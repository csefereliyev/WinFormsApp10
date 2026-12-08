using System.Drawing;
using System.Drawing.Imaging;
using System.Net;

namespace WinFormsApp10
{
    public partial class Form1 : Form
    {
        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            if (draw)
            {
                int x = Math.Min(startPoint.X, endPoint.X);
                int y = Math.Min(startPoint.Y, endPoint.Y);

                int w = Math.Abs(endPoint.X - startPoint.X);
                int h = Math.Abs(endPoint.Y - startPoint.Y);

                switch (comboBox1.Text)
                {
                    case "Rectangle":
                        e.Graphics.DrawRectangle(pen, x, y, w, h);
                        break;

                    case "Ellipse":
                        e.Graphics.DrawEllipse(pen, x, y, w, h);
                        break;

                    case "Line":
                        e.Graphics.DrawLine(pen, startPoint, endPoint);
                        break;

                    case "Triangle":
                        Point[] points =
                        {
                            new Point(x + w / 2, y),
                            new Point(x, y + h),
                            new Point(x + w, y + h)
                        };

                        e.Graphics.DrawPolygon(pen, points);
                        break;
                }
            }
        }

        public Form1()
        {
            InitializeComponent();
            bmp = new Bitmap(pictureBox1.Width, pictureBox1.Height);

            g = Graphics.FromImage(bmp);

            g.Clear(Color.White);

            pictureBox1.Image = bmp;
            comboBox1.SelectedIndex = 0;


        }
        Bitmap bmp;
        Graphics g;

        Point startPoint;
        Point endPoint;

        bool draw = false;

        Pen pen = new Pen(Color.Black, 3);
        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                draw = true;
                startPoint = e.Location;
                endPoint = e.Location;
            }
        }

        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            if (draw)
            {
                endPoint = e.Location;
                pictureBox1.Refresh();
            }
        }

        private void pictureBox1_MouseUp(object sender, MouseEventArgs e)
        {
            if (draw)
            {
                draw = false;

                endPoint = e.Location;

                DrawFigure();

                pictureBox1.Refresh();
            }
        }
        void DrawFigure()
        {
            int x = Math.Min(startPoint.X, endPoint.X);
            int y = Math.Min(startPoint.Y, endPoint.Y);

            int w = Math.Abs(endPoint.X - startPoint.X);
            int h = Math.Abs(endPoint.Y - startPoint.Y);

            switch (comboBox1.Text)
            {
                case "Rectangle":
                    g.DrawRectangle(pen, x, y, w, h);
                    break;

                case "Ellipse":
                    g.DrawEllipse(pen, x, y, w, h);
                    break;

                case "Line":
                    g.DrawLine(pen, startPoint, endPoint);
                    break;

                case "Triangle":
                    Point[] points =
                    {
                        new Point(x + w / 2, y),
                        new Point(x, y + h),
                        new Point(x + w, y + h)
                    };

                    g.DrawPolygon(pen, points);
                    break;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SaveFileDialog sv = new SaveFileDialog();

            sv.Filter = "PNG Image|*.png|JPEG Image|*.jpg";

            if (sv.ShowDialog() == DialogResult.OK)
            {
                ImageFormat format = ImageFormat.Png;

                if (sv.FilterIndex == 2)
                {
                    format = ImageFormat.Jpeg;
                }

                bmp.Save(sv.FileName, format);

                MessageBox.Show("Image saved successfully!");

            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboBox2.SelectedIndex)
            {
                case 0:
                    pen.Color = Color.Black;
                    break;

                case 1:
                    pen.Color = Color.Red;
                    break;

                case 2:
                    pen.Color = Color.Green;
                    break;

                case 3:
                    pen.Color = Color.Blue;
                    break;

                case 4:
                    pen.Color = Color.Yellow;
                    break;
            }
        }
    }
}
