using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.ComponentModel;
using System.Data;

namespace _3_2
{
    public partial class Form1 : Form
    {
        // Параметры по умолчанию для варианта 5
        private double v0 = 70.0;           // начальная скорость, м/с
        private double alpha = Math.PI / 4; // угол, рад
        private double dt = 0.05;           // шаг времени, с
        private const double g = 9.81;      // ускорение свободного падения, м/с²

        public Form1()
        {
            InitializeComponent();
            InitializeComponents();
        }

        private void InitializeComponents()
        {

            // Настройка DataGridView
            SetupDataGridView();

            this.ResumeLayout();
        }

        private void SetupDataGridView()
        {
            dataGridView1.Columns.Clear();
            dataGridView1.Columns.Add("i", "i");
            dataGridView1.Columns.Add("t", "tᵢ, с");
            dataGridView1.Columns.Add("x", "xᵢ, м");
            dataGridView1.Columns.Add("y", "yᵢ, м");

            foreach (DataGridViewColumn column in dataGridView1.Columns)
            {
                column.Width = 90;
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }


        private bool GetUserInput()
        {
            // Проверка и получение начальной скорости
            if (!double.TryParse(textBoxV0.Text, out v0) || v0 <= 0)
            {
                MessageBox.Show("Пожалуйста, введите корректное положительное значение для начальной скорости.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBoxV0.Focus();
                return false;
            }

            // Проверка и получение шага времени
            if (!double.TryParse(textBoxDt.Text, out dt) || dt <= 0)
            {
                MessageBox.Show("Пожалуйста, введите корректное положительное значение для шага времени.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBoxDt.Focus();
                return false;
            }

            // Получение угла из ComboBox
            switch (comboBoxAlpha.SelectedIndex)
            {
                case 0: alpha = Math.PI / 6; break;    // 30°
                case 1: alpha = Math.PI / 4; break;    // 45°
                case 2: alpha = Math.PI / 3; break;    // 60°
                case 3: alpha = Math.PI / 8; break;    // 22.5°
                case 4: alpha = Math.PI / 12; break;   // 15°
                case 5: alpha = Math.PI / 2; break;    // 90°
                default: alpha = Math.PI / 4; break;   // по умолчанию 45°
            }

            return true;
        }

        private void SimulateFlight()
        {
            // Очистка предыдущих данных
            dataGridView1.Rows.Clear();

            // Расчет компонент начальной скорости
            double v0x = v0 * Math.Cos(alpha);
            double v0y = v0 * Math.Sin(alpha);

            // Время полета
            double totalTime = 2 * v0 * Math.Sin(alpha) / g;

            // Дальность полета
            double maxRange = v0x * totalTime;

            // Максимальная высота
            double maxHeight = (v0 * v0 * Math.Sin(alpha) * Math.Sin(alpha)) / (2 * g);

            List<PointData> points = new List<PointData>();
            double t = 0;
            int i = 1;

            // Моделирование движения
            while (t <= totalTime)
            {
                double x = v0x * t;
                double y = v0y * t - (g * t * t) / 2;

                if (y < 0) y = 0; // Не позволяем y быть отрицательным

                points.Add(new PointData { Index = i, Time = t, X = x, Y = y });

                // Добавление в таблицу каждые 5 точек для читаемости
                if (i % 5 == 1 || i == 1 || t + dt > totalTime)
                {
                    dataGridView1.Rows.Add(
                        i.ToString(),
                        Math.Round(t, 3).ToString("F3"),
                        Math.Round(x, 3).ToString("F3"),
                        Math.Round(y, 3).ToString("F3")
                    );
                }

                t += dt;
                i++;
            }

            // Добавление конечной точки (если не попала в цикл)
            if (points.Count > 0 && points[points.Count - 1].Y > 0)
            {
                double finalX = v0x * totalTime;
                points.Add(new PointData
                {
                    Index = i,
                    Time = totalTime,
                    X = finalX,
                    Y = 0
                });

                dataGridView1.Rows.Add(
                    i.ToString(),
                    Math.Round(totalTime, 3).ToString("F3"),
                    Math.Round(finalX, 3).ToString("F3"),
                    "0.000"
                );
            }

            // Вывод информации о полете
            label1.Text = $"Параметры моделирования: v₀ = {v0} м/с, α = {comboBoxAlpha.SelectedItem}, Δt = {dt} с";

            label2.Text = $"Время полета: {Math.Round(totalTime, 3)} с\n" +
                         $"Дальность полета: {Math.Round(maxRange, 3)} м\n" +
                         $"Максимальная высота: {Math.Round(maxHeight, 3)} м\n" +
                         $"Угол: {Math.Round(alpha * 180 / Math.PI)}°";

            label3.Text = $"Количество точек расчета: {points.Count}\n" +
                         $"Шаг времени: {dt} с\n" +
                         $"Компоненты скорости: Vx = {Math.Round(v0x, 2)} м/с, Vy = {Math.Round(v0y, 2)} м/с\n" +
                         $"Угол в радианах: {Math.Round(alpha, 4)} рад";

            // Построение графика
            DrawTrajectory(points, maxRange, maxHeight);
        }

        private void DrawTrajectory(List<PointData> points, double maxRange, double maxHeight)
        {
            if (points.Count == 0) return;

            Bitmap bmp = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                // Определение масштаба
                double scaleX = (pictureBox1.Width - 100) / (maxRange * 1.1);
                double scaleY = (pictureBox1.Height - 100) / (maxHeight * 1.3);

                // Используем одинаковый масштаб по обеим осям для правильного отображения
                double scale = Math.Min(scaleX, scaleY);

                // Смещение для центрирования
                float offsetX = 60;
                float offsetY = pictureBox1.Height - 60;

                // Рисование осей
                Pen axisPen = new Pen(Color.Black, 2);
                g.DrawLine(axisPen, offsetX, offsetY, offsetX + (float)(maxRange * 1.1 * scale), offsetY); // ось X
                g.DrawLine(axisPen, offsetX, offsetY, offsetX, offsetY - (float)(maxHeight * 1.3 * scale)); // ось Y

                // Стрелки для осей
                DrawArrow(g, axisPen, new PointF(offsetX + (float)(maxRange * 1.1 * scale), offsetY), 0, 8);
                DrawArrow(g, axisPen, new PointF(offsetX, offsetY - (float)(maxHeight * 1.3 * scale)), 90, 8);

                // Подписи осей
                Font font = new Font("Arial", 10);
                g.DrawString("x, м", font, Brushes.Black, offsetX + (float)(maxRange * 1.1 * scale) - 20, offsetY + 5);
                g.DrawString("y, м", font, Brushes.Black, offsetX - 25, offsetY - (float)(maxHeight * 1.3 * scale));

                // Разметка осей
                DrawAxisMarkings(g, font, offsetX, offsetY, maxRange, maxHeight, scale);

                // Рисование траектории
                Pen trajectoryPen = new Pen(Color.Red, 3);
                PointF[] trajectoryPoints = new PointF[points.Count];

                for (int i = 0; i < points.Count; i++)
                {
                    float x = offsetX + (float)(points[i].X * scale);
                    float y = offsetY - (float)(points[i].Y * scale);
                    trajectoryPoints[i] = new PointF(x, y);
                }

                g.DrawLines(trajectoryPen, trajectoryPoints);

                // Рисование точек (каждую 10-ю точку для наглядности)
                for (int i = 0; i < points.Count; i += 10)
                {
                    float x = offsetX + (float)(points[i].X * scale);
                    float y = offsetY - (float)(points[i].Y * scale);
                    g.FillEllipse(Brushes.Blue, x - 3, y - 3, 6, 6);

                    // Подпись для некоторых ключевых точек
                    if (i == 0 || i == points.Count - 1 || Math.Abs(points[i].Y - maxHeight) < 0.1)
                    {
                        string label = $"(x={Math.Round(points[i].X, 1)}, y={Math.Round(points[i].Y, 1)})";
                        g.DrawString(label, font, Brushes.DarkBlue, x + 5, y - 15);
                    }
                }

                // Подпись начальной и конечной точек
                if (points.Count > 0)
                {
                    // Начальная точка
                    float startX = offsetX;
                    float startY = offsetY;
                    g.FillEllipse(Brushes.Green, startX - 4, startY - 4, 8, 8);
                    g.DrawString("Старт (0,0)", font, Brushes.Green, startX + 5, startY - 15);

                    // Конечная точка
                    float endX = offsetX + (float)(points[points.Count - 1].X * scale);
                    float endY = offsetY - (float)(points[points.Count - 1].Y * scale);
                    g.FillEllipse(Brushes.DarkRed, endX - 4, endY - 4, 8, 8);
                    g.DrawString($"Финиш ({Math.Round(points[points.Count - 1].X, 1)},0)",
                                font, Brushes.DarkRed, endX + 5, endY - 15);
                }

                // Заголовок
                string title = $"Траектория полета тела (v₀ = {v0} м/с, α = {Math.Round(alpha * 180 / Math.PI)}°)";
                Font titleFont = new Font("Arial", 12, FontStyle.Bold);
                SizeF titleSize = g.MeasureString(title, titleFont);
                g.DrawString(title, titleFont, Brushes.DarkBlue,
                           (pictureBox1.Width - titleSize.Width) / 2, 10);

                // Сетка
                DrawGrid(g, offsetX, offsetY, maxRange, maxHeight, scale);
            }

            pictureBox1.Image = bmp;
        }

        private void DrawArrow(Graphics g, Pen pen, PointF point, float angle, float size)
        {
            float angleRad = angle * (float)Math.PI / 180;
            PointF[] arrowPoints = new PointF[3];

            arrowPoints[0] = point;
            arrowPoints[1] = new PointF(
                point.X - size * (float)Math.Cos(angleRad - Math.PI / 6),
                point.Y - size * (float)Math.Sin(angleRad - Math.PI / 6)
            );
            arrowPoints[2] = new PointF(
                point.X - size * (float)Math.Cos(angleRad + Math.PI / 6),
                point.Y - size * (float)Math.Sin(angleRad + Math.PI / 6)
            );

            g.DrawLines(pen, arrowPoints);
            g.FillPolygon(Brushes.Black, arrowPoints);
        }

        private void DrawAxisMarkings(Graphics g, Font font, float offsetX, float offsetY,
                                    double maxRange, double maxHeight, double scale)
        {
            // Метки по оси X
            for (double x = 0; x <= maxRange; x += 50)
            {
                float screenX = offsetX + (float)(x * scale);
                g.DrawLine(Pens.Black, screenX, offsetY - 3, screenX, offsetY + 3);
                g.DrawString(x.ToString(), font, Brushes.Black, screenX - 10, offsetY + 5);
            }

            // Метки по оси Y
            for (double y = 0; y <= maxHeight; y += 25)
            {
                float screenY = offsetY - (float)(y * scale);
                g.DrawLine(Pens.Black, offsetX - 3, screenY, offsetX + 3, screenY);
                g.DrawString(y.ToString(), font, Brushes.Black, offsetX - 25, screenY - 8);
            }
        }

        private void DrawGrid(Graphics g, float offsetX, float offsetY,
                            double maxRange, double maxHeight, double scale)
        {
            Pen gridPen = new Pen(Color.LightGray, 1) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dot };

            // Вертикальные линии сетки
            for (double x = 0; x <= maxRange; x += 50)
            {
                float screenX = offsetX + (float)(x * scale);
                g.DrawLine(gridPen, screenX, offsetY, screenX, offsetY - (float)(maxHeight * 1.3 * scale));
            }

            // Горизонтальные линии сетки
            for (double y = 0; y <= maxHeight; y += 25)
            {
                float screenY = offsetY - (float)(y * scale);
                g.DrawLine(gridPen, offsetX, screenY, offsetX + (float)(maxRange * 1.1 * scale), screenY);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.SuspendLayout();
            comboBoxAlpha.SelectedIndex = 1; // Выбираем π/4 по умолчанию
        }

        private void buttonSimulate_Click_1(object sender, EventArgs e)
        {
            if (!GetUserInput())
            {
                return;
            }
            SimulateFlight();
        }
    }

    // Вспомогательный класс для хранения данных точек
    public class PointData
    {
        public int Index { get; set; }
        public double Time { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
    }
}