
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Lab5
{
    public class Lab5Form : Form
    {
        private Panel topPanel;
        private Panel drawPanel;
        private Button task1Button;
        private Button task2Button;
        private ComboBox hatchCombo;

        private int currentTask = 1;

        private string[] carNames =
        {
            "ГАЗель", "ГАЗ-3307", "ЗИЛ-130",
            "Урал-4320", "КрАЗ-255", "МАЗ-5335",
            "КамАЗ-5320"
        };

        //грузоподъёмность
        private float[] capacities =
        {
            1.5f, 4.5f, 5f, 5f, 7.5f, 8f, 8f
        };

        public Lab5Form()
        {
            Text = "Лабораторная работа №5 - Компьютерная графика";
            Size = new Size(1100, 700);
            MinimumSize = new Size(850, 550);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;

            topPanel = new Panel();
            topPanel.Dock = DockStyle.Top;
            topPanel.Height = 55;
            topPanel.BackColor = Color.FromArgb(235, 238, 243);

            task1Button = new Button();
            task1Button.Text = "Задание 1";
            task1Button.Location = new Point(10, 10);
            task1Button.Size = new Size(110, 35);
            task1Button.Click += (s, e) =>
            {
                currentTask = 1;
                drawPanel.Invalidate();
            };

            task2Button = new Button();
            task2Button.Text = "Задание 2";
            task2Button.Location = new Point(125, 10);
            task2Button.Size = new Size(110, 35);
            task2Button.Click += (s, e) =>
            {
                currentTask = 2;
                drawPanel.Invalidate();
            };

            hatchCombo = new ComboBox();
            hatchCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            hatchCombo.Location = new Point(250, 15);
            hatchCombo.Width = 180;

            hatchCombo.Items.AddRange(new object[]
            {
                "DiagonalCross",
                "Cross",
                "ForwardDiagonal",
                "BackwardDiagonal",
                "Horizontal",
                "Vertical",
                "LargeGrid",
                "SmallGrid",
                "Wave",
                "ZigZag"
            });

            hatchCombo.SelectedIndex = 0;
            hatchCombo.SelectedIndexChanged += (s, e) =>
            {
                drawPanel.Invalidate();
            };

            topPanel.Controls.Add(task1Button);
            topPanel.Controls.Add(task2Button);
            topPanel.Controls.Add(hatchCombo);

            drawPanel = new Panel();
            drawPanel.Dock = DockStyle.Fill;
            drawPanel.BackColor = Color.White;
            drawPanel.Paint += DrawPanel_Paint;

            Controls.Add(drawPanel);
            Controls.Add(topPanel);

        }

        private void DrawPanel_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint =
                System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            if (currentTask == 1)
                DrawTask1(g);
            else
                DrawTask2(g);
        }

        private void DrawTask1(Graphics g)
        {
            int w = drawPanel.Width;
            int h = drawPanel.Height;

            using (Font titleFont = new Font("Arial", 20, FontStyle.Bold))
            using (Font textFont = new Font("Arial", 15, FontStyle.Bold))
            using (Pen borderPen = new Pen(Color.FromArgb(35, 55, 85), 4))
            {
                string title = "Задание 1. Штриховая заливка";

                SizeF titleSize = g.MeasureString(title, titleFont);

                g.DrawString(title, titleFont, Brushes.Black,
                    (w - titleSize.Width) / 2, 25);

                float radius = Math.Min(w, h) * 0.31f;

                PointF center = new PointF(w / 2f, h / 2f + 30);

                PointF[] points = new PointF[10];

                for (int i = 0; i < 10; i++)
                {
                    double angle = -Math.PI / 2 +
                                   2 * Math.PI * i / 10;

                    points[i] = new PointF(
                        center.X + radius * (float)Math.Cos(angle),
                        center.Y + radius * (float)Math.Sin(angle)
                    );
                }

                HatchStyle style = HatchStyle.DiagonalCross;

                if (hatchCombo.SelectedItem != null)
                {
                    Enum.TryParse(
                        hatchCombo.SelectedItem.ToString(),
                        out style
                    );
                }

                using (HatchBrush brush = new HatchBrush(
                    style,
                    Color.DarkBlue,
                    Color.LightSkyBlue))
                {
                    g.FillPolygon(brush, points);
                }

                g.DrawPolygon(borderPen, points);

                string text = "Грузоподъёмность\nавтомобилей\n\nВариант 10";

                SizeF textSize = g.MeasureString(text, textFont);

                float textX = center.X - textSize.Width / 2;
                float textY = center.Y - textSize.Height / 2;

                using (SolidBrush background =
                    new SolidBrush(Color.FromArgb(220, Color.White)))
                {
                    g.FillRectangle(
                        background,
                        textX - 12,
                        textY - 8,
                        textSize.Width + 24,
                        textSize.Height + 16
                    );
                }

                g.DrawString(text, textFont, Brushes.Black,
                    textX, textY);
            }
        }


        // Столбчатая диаграмма с тремя видами кистей
        private void DrawTask2(Graphics g)
        {
            int w = drawPanel.Width;
            int h = drawPanel.Height;

            using (Font titleFont = new Font("Arial", 19, FontStyle.Bold))
            using (Font labelFont = new Font("Arial", 10))
            using (Font valueFont = new Font("Arial", 10, FontStyle.Bold))
            using (Pen axisPen = new Pen(Color.Black, 2))
            using (Pen gridPen = new Pen(Color.LightGray, 1))
            using (Pen dashedPen = new Pen(Color.Gray, 1))
            {
                dashedPen.DashStyle = DashStyle.Dash;

                string title = "Грузоподъёмность семи марок автомобилей";

                SizeF titleSize = g.MeasureString(title, titleFont);

                g.DrawString(title, titleFont, Brushes.Black,
                    (w - titleSize.Width) / 2, 15);

                float left = 85;
                float right = w - 35;
                float top = 100;
                float bottom = h - 105;

                float chartHeight = bottom - top;
                float chartWidth = right - left;

                float maxValue = 10f;
                float step = 2f;

                for (float value = 0; value <= maxValue; value += step)
                {
                    float y = bottom -
                        (value / maxValue) * chartHeight;

                    g.DrawLine(gridPen, left, y, right, y);

                    g.DrawString(value.ToString("0"),
                        labelFont, Brushes.Black,
                        48, y - 8);

                    if (value > 0)
                        g.DrawLine(dashedPen, left, y, right, y);
                }

                g.DrawLine(axisPen, left, top, left, bottom);
                g.DrawLine(axisPen, left, bottom, right, bottom);

                g.DrawString("Тонны", labelFont, Brushes.Black,
                    15, top - 20);

                g.DrawString("Марки автомобилей",
                    labelFont, Brushes.Black,
                    right - 125, bottom + 65);

                float columnWidth = chartWidth / carNames.Length * 0.55f;
                float distance = chartWidth / carNames.Length;

                using (Bitmap texture = new Bitmap(12, 12))
                {
                    using (Graphics tg = Graphics.FromImage(texture))
                    {
                        tg.Clear(Color.LightYellow);

                        using (Pen p = new Pen(Color.DarkOrange, 2))
                        {
                            tg.DrawLine(p, 0, 0, 12, 12);
                            tg.DrawLine(p, 0, 6, 6, 12);
                            tg.DrawLine(p, 6, 0, 12, 6);
                        }
                    }

                    using (TextureBrush textureBrush =
                        new TextureBrush(texture))
                    using (SolidBrush solidBrush =
                        new SolidBrush(Color.SteelBlue))
                    using (HatchBrush hatchBrush =
                        new HatchBrush(
                            HatchStyle.DiagonalCross,
                            Color.DarkGreen,
                            Color.LightGreen))
                    using (Pen barPen = new Pen(Color.Black, 1))
                    {
                        for (int i = 0; i < carNames.Length; i++)
                        {
                            float x = left + distance * i +
                                      (distance - columnWidth) / 2;

                            float barHeight =
                                capacities[i] / maxValue * chartHeight;

                            float y = bottom - barHeight;

                            if (i % 3 == 0)
                                g.FillRectangle(solidBrush,
                                    x, y, columnWidth, barHeight);

                            else if (i % 3 == 1)
                                g.FillRectangle(hatchBrush,
                                    x, y, columnWidth, barHeight);

                            else
                                g.FillRectangle(textureBrush,
                                    x, y, columnWidth, barHeight);

                            g.DrawRectangle(barPen,
                                x, y, columnWidth, barHeight);

                            string valueText =
                                capacities[i].ToString("0.0");

                            SizeF valueSize =
                                g.MeasureString(valueText, valueFont);

                            g.DrawString(valueText, valueFont,
                                Brushes.Black,
                                x + columnWidth / 2 - valueSize.Width / 2,
                                y - 23);

                            SizeF nameSize =
                                g.MeasureString(carNames[i], labelFont);

                            g.DrawString(carNames[i], labelFont,
                                Brushes.Black,
                                x + columnWidth / 2 - nameSize.Width / 2,
                                bottom + 10);
                        }
                    }
                }

                int legendY = h - 48;

                g.FillRectangle(Brushes.SteelBlue,
                    100, legendY, 18, 14);
                g.DrawString("SolidBrush", labelFont,
                    Brushes.Black, 123, legendY - 2);

                using (HatchBrush hb = new HatchBrush(
                    HatchStyle.DiagonalCross,
                    Color.DarkGreen, Color.LightGreen))
                {
                    g.FillRectangle(hb, 260, legendY, 18, 14);
                }

                g.DrawString("HatchBrush", labelFont,
                    Brushes.Black, 283, legendY - 2);

                using (Bitmap texture = new Bitmap(12, 12))
                {
                    using (Graphics tg = Graphics.FromImage(texture))
                    {
                        tg.Clear(Color.LightYellow);
                        using (Pen p = new Pen(Color.DarkOrange, 2))
                            tg.DrawLine(p, 0, 0, 12, 12);
                    }

                    using (TextureBrush tb = new TextureBrush(texture))
                    {
                        g.FillRectangle(tb, 420, legendY, 18, 14);
                    }
                }

                g.DrawString("TextureBrush", labelFont,
                    Brushes.Black, 443, legendY - 2);
            }
        }
    }
}
