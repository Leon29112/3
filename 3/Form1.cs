using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace _3
{
    public partial class Form1 : Form
    {
        private const double g = 9.81;
        private const double time = 30.0;
        private const double initialVelocity = 0.0;

        private List<(double mass, double height, double velocity, double energy)> dataPoints =
            new List<(double, double, double, double)>();

        public Form1()
        {
            InitializeComponent();
        }

        private double CalculateHeight()
        {
            return initialVelocity * time + (g * time * time) / 2;
        }

        private double CalculateFinalVelocity()
        {
            return initialVelocity + g * time;
        }

        private double CalculateKineticEnergy(double mass)
        {
            double finalVelocity = CalculateFinalVelocity();
            return (mass * finalVelocity * finalVelocity) / 2;
        }

        private bool ValidateInput()
        {
            if (!double.TryParse(minMassTextBox.Text, out double minMass) || minMass <= 0)
            {
                MessageBox.Show("Минимальная масса должна быть положительным числом!", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                minMassTextBox.Focus();
                return false;
            }

            if (!double.TryParse(maxMassTextBox.Text, out double maxMass) || maxMass <= 0)
            {
                MessageBox.Show("Максимальная масса должна быть положительным числом!", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                maxMassTextBox.Focus();
                return false;
            }

            if (!double.TryParse(stepTextBox.Text, out double step) || step <= 0)
            {
                MessageBox.Show("Шаг должен быть положительным числом!", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                stepTextBox.Focus();
                return false;
            }

            if (minMass >= maxMass)
            {
                MessageBox.Show("Минимальная масса должна быть меньше максимальной!", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                minMassTextBox.Focus();
                return false;
            }

            if (step > (maxMass - minMass))
            {
                MessageBox.Show("Шаг не может быть больше диапазона масс!", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                stepTextBox.Focus();
                return false;
            }

            return true;
        }

        private void CalculateButton_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            CalculateData(
                double.Parse(minMassTextBox.Text),
                double.Parse(maxMassTextBox.Text),
                double.Parse(stepTextBox.Text));
        }

        private void CalculateData(double minMass, double maxMass, double step)
        {
            dataPoints.Clear();
            resultsListBox.Items.Clear();

            double height = CalculateHeight();
            double finalVelocity = CalculateFinalVelocity();

            // Заголовок таблицы
            resultsListBox.Items.Add(" Масса      Высота      Скорость     Энергия");
            resultsListBox.Items.Add(" (кг)       (м)         (м/с)        (Дж)");
            resultsListBox.Items.Add(new string('=', 55));

            // Заполнение данных
            for (double mass = minMass; mass <= maxMass; mass += step)
            {
                double kineticEnergy = CalculateKineticEnergy(mass);
                dataPoints.Add((mass, height, finalVelocity, kineticEnergy));

                // Форматированный вывод
                string massStr = mass.ToString("F1").PadLeft(6);
                string heightStr = height.ToString("F0").PadLeft(8);
                string velocityStr = finalVelocity.ToString("F1").PadLeft(9);
                string energyStr = kineticEnergy.ToString("F0").PadLeft(12);

                resultsListBox.Items.Add($"{massStr}    {heightStr}    {velocityStr}    {energyStr}");
            }

            // Обновляем график
            graphPanel.Invalidate();

            // Вывод информации
            resultsListBox.Items.Add("");
            resultsListBox.Items.Add("=== ФИЗИЧЕСКИЙ ВЫВОД ===");
            resultsListBox.Items.Add($"При времени падения {time} с:");
            resultsListBox.Items.Add($"- Высота падения: {height:F0} м");
            resultsListBox.Items.Add($"- Конечная скорость: {finalVelocity:F1} м/с");
            resultsListBox.Items.Add($"- Кинетическая энергия пропорциональна массе");
            resultsListBox.Items.Add($"- Масса не влияет на скорость и высоту падения");

            // Обновляем значение скорости в интерфейсе
            velocityValueLabel.Text = $"{finalVelocity:F2} м/с";
        }
        private void GraphPanel_Paint(object sender, PaintEventArgs e)
        {
            if (dataPoints.Count == 0) return;

            Graphics g = e.Graphics;
            Rectangle clientRect = graphPanel.ClientRectangle;

            // Увеличиваем отступы для подписей
            int leftPadding = 70;    // Увеличили для подписи оси Y
            int rightPadding = 20;
            int topPadding = 50;     // Увеличили для заголовка
            int bottomPadding = 70;  // Увеличили для подписи оси X и значений

            int graphWidth = clientRect.Width - leftPadding - rightPadding;
            int graphHeight = clientRect.Height - topPadding - bottomPadding;

            // Проверка на минимальный размер
            if (graphWidth <= 10 || graphHeight <= 10)
            {
                g.DrawString("Увеличьте размер окна для отображения графика",
                    new Font("Arial", 10), Brushes.Red, 10, 10);
                return;
            }

            // Очистка области
            g.Clear(Color.White);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Заголовок (выше, чтобы не накладывался)
            string title = $"Падение тела (t = {time} с)";
            using (Font titleFont = new Font("Arial", 12, FontStyle.Bold))
            {
                float titleWidth = g.MeasureString(title, titleFont).Width;
                g.DrawString(title, titleFont, Brushes.Black,
                    (clientRect.Width - titleWidth) / 2, 10);
            }

            // Подзаголовок с формулами (ниже заголовка)
            string subtitle = "h = v₀·t + (g·t²)/2 = const   |   E = (m·v²)/2 ~ m";
            using (Font subtitleFont = new Font("Arial", 9, FontStyle.Italic))
            {
                float subtitleWidth = g.MeasureString(subtitle, subtitleFont).Width;
                g.DrawString(subtitle, subtitleFont, Brushes.DarkBlue,
                    (clientRect.Width - subtitleWidth) / 2, 35);
            }

            // Получаем данные для масштабирования
            double minMass = dataPoints[0].mass;
            double maxMass = dataPoints[dataPoints.Count - 1].mass;
            double maxEnergy = dataPoints.Max(p => p.energy);
            double minEnergy = dataPoints.Min(p => p.energy);

            // Добавляем запас для графика энергии
            maxEnergy *= 1.05;

            // Рисуем оси
            using (Pen axisPen = new Pen(Color.Black, 2))
            {
                // Ось X (масса) - выше, чтобы освободить место для подписей
                int xAxisY = clientRect.Height - bottomPadding + 20; // Подняли ось X
                Point xStart = new Point(leftPadding, xAxisY);
                Point xEnd = new Point(clientRect.Width - rightPadding, xAxisY);
                g.DrawLine(axisPen, xStart, xEnd);

                // Ось Y (энергия)
                Point yStart = new Point(leftPadding, topPadding);
                Point yEnd = new Point(leftPadding, xAxisY); // Используем ту же Y-координату, что и ось X
                g.DrawLine(axisPen, yStart, yEnd);

                // Стрелки на осях
                // Стрелка оси X
                g.DrawLine(axisPen, xEnd, new Point(xEnd.X - 8, xEnd.Y - 4));
                g.DrawLine(axisPen, xEnd, new Point(xEnd.X - 8, xEnd.Y + 4));

                // Стрелка оси Y
                g.DrawLine(axisPen, yStart, new Point(yStart.X - 4, yStart.Y + 8));
                g.DrawLine(axisPen, yStart, new Point(yStart.X + 4, yStart.Y + 8));
            }

            // Подписи осей (размещаем с отступом от значений)
            using (Font axisFont = new Font("Arial", 10, FontStyle.Bold))
            {
                // Ось X - Масса (под осью, с отступом)
                string xAxisLabel = "Масса, кг";
                float xLabelWidth = g.MeasureString(xAxisLabel, axisFont).Width;
                int xAxisY = clientRect.Height - bottomPadding + 20;
                g.DrawString(xAxisLabel, axisFont, Brushes.Black,
                    (clientRect.Width - xLabelWidth) / 2, xAxisY + 25);

                // Ось Y - Энергия (слева от оси, вертикально)
                string yAxisLabel = "Кинетическая энергия, Дж";
                Font verticalFont = new Font("Arial", 10, FontStyle.Bold);
                SizeF yLabelSize = g.MeasureString(yAxisLabel, verticalFont);

                // Сохраняем состояние Graphics для поворота текста
                System.Drawing.Drawing2D.GraphicsState state = g.Save();
                g.TranslateTransform(25, clientRect.Height / 2);
                g.RotateTransform(-90);
                g.DrawString(yAxisLabel, verticalFont, Brushes.Black, 0, 0);
                g.Restore(state);
                verticalFont.Dispose();
            }

            // Рисуем сетку, деления и подписи значений
            using (Pen gridPen = new Pen(Color.LightGray, 1))
            using (Pen tickPen = new Pen(Color.Black, 1))
            using (Font tickFont = new Font("Arial", 8))
            {
                int xAxisY = clientRect.Height - bottomPadding + 20; // Координата оси X

                // Деления на оси X (масса) - РИСУЕМ ПОД ОСЬЮ
                int xTicks = Math.Min(8, dataPoints.Count); // Уменьшили количество делений
                for (int i = 0; i <= xTicks; i++)
                {
                    double massValue = minMass + (maxMass - minMass) * i / xTicks;
                    int x = leftPadding + (int)(graphWidth * i / xTicks);

                    // Деление НАД осью (вверх от оси)
                    g.DrawLine(tickPen, x, xAxisY - 5, x, xAxisY + 5);

                    // Подпись значения ПОД делением (ниже оси)
                    string label = massValue.ToString("F0");
                    SizeF labelSize = g.MeasureString(label, tickFont);
                    g.DrawString(label, tickFont, Brushes.Black,
                        x - labelSize.Width / 2, xAxisY + 10); // +10 от оси вниз

                    // Вертикальная линия сетки (только до оси, не ниже)
                    g.DrawLine(gridPen, x, topPadding, x, xAxisY);
                }

                // Деления на оси Y (энергия) - РИСУЕМ СЛЕВА ОТ ОСИ
                int yTicks = 8; // Уменьшили количество делений
                for (int i = 0; i <= yTicks; i++)
                {
                    double energyValue = minEnergy + (maxEnergy - minEnergy) * i / yTicks;
                    // Y-координата от верхнего края графика
                    int y = topPadding + (int)(graphHeight * (yTicks - i) / yTicks);

                    // Деление СПРАВА от оси (горизонтальная черточка)
                    g.DrawLine(tickPen, leftPadding - 5, y, leftPadding + 5, y);

                    // Горизонтальная линия сетки (только справа от оси)
                    g.DrawLine(gridPen, leftPadding, y, clientRect.Width - rightPadding, y);

                    // Подпись значения СЛЕВА от деления
                    string label;
                    if (energyValue >= 1000000)
                        label = (energyValue / 1000000).ToString("F1") + "M";
                    else if (energyValue >= 1000)
                        label = (energyValue / 1000).ToString("F0") + "k";
                    else
                        label = energyValue.ToString("F0");

                    SizeF labelSize = g.MeasureString(label, tickFont);
                    g.DrawString(label, tickFont, Brushes.Black,
                        leftPadding - 10 - labelSize.Width, y - tickFont.Height / 2);
                }
            }

            // Рисуем постоянную линию высоты (синяя горизонтальная линия)
            double height = dataPoints[0].height;
            // Размещаем линию высоты в верхней трети графика
            int yHeight = topPadding + graphHeight / 3;

            using (Pen heightPen = new Pen(Color.Blue, 2))
            {
                // Линия через весь график
                g.DrawLine(heightPen, leftPadding, yHeight,
                    clientRect.Width - rightPadding, yHeight);

                // Подпись высоты СЛЕВА от линии (чтобы не накладывалась на график энергии)
                string heightText = $"h = {height:F0} м";
                SizeF textSize = g.MeasureString(heightText, new Font("Arial", 9, FontStyle.Bold));
                g.DrawString(heightText, new Font("Arial", 9, FontStyle.Bold),
                    Brushes.Blue, leftPadding + 5, yHeight - textSize.Height - 5);
            }

            // Рисуем график энергии (красная линия)
            if (dataPoints.Count > 1 && maxEnergy - minEnergy > 0)
            {
                List<Point> energyPoints = new List<Point>();

                foreach (var point in dataPoints)
                {
                    // Преобразуем массу в координату X
                    double xRatio = (point.mass - minMass) / (maxMass - minMass);
                    int x = leftPadding + (int)(graphWidth * xRatio);

                    // Преобразуем энергию в координату Y
                    double yRatio = (point.energy - minEnergy) / (maxEnergy - minEnergy);
                    // Инвертируем Y (0 - внизу, 1 - вверху)
                    int y = topPadding + (int)(graphHeight * (1 - yRatio));

                    // Защита от выхода за границы
                    y = Math.Max(topPadding, Math.Min(topPadding + graphHeight, y));

                    energyPoints.Add(new Point(x, y));
                }

                // Рисуем линии между точками
                using (Pen energyPen = new Pen(Color.Red, 2))
                {
                    for (int i = 0; i < energyPoints.Count - 1; i++)
                    {
                        g.DrawLine(energyPen, energyPoints[i], energyPoints[i + 1]);
                    }
                }

                // Рисуем точки (только каждую 3-ю для читаемости)
                int pointStep = Math.Max(1, dataPoints.Count / 10);
                for (int i = 0; i < energyPoints.Count; i += pointStep)
                {
                    Point p = energyPoints[i];
                    g.FillEllipse(Brushes.Red, p.X - 3, p.Y - 3, 6, 6);
                    g.DrawEllipse(Pens.DarkRed, p.X - 3, p.Y - 3, 6, 6);
                }
            }

            // Рисуем легенду (в правом верхнем углу)
            DrawLegend(g, clientRect, leftPadding, topPadding, graphWidth);
        }
        private void DrawLegend(Graphics g, Rectangle clientRect, int leftPadding, int topPadding, int graphWidth)
        {
            int legendWidth = 160;
            int legendHeight = 65;
            int legendX = leftPadding + graphWidth - legendWidth - 10; // Справа с отступом
            int legendY = topPadding + 10; // Вверху с небольшим отступом

            Rectangle legendRect = new Rectangle(legendX, legendY, legendWidth, legendHeight);

            // Фон легенды
            using (Brush legendBrush = new SolidBrush(Color.FromArgb(220, Color.White)))
            {
                g.FillRectangle(legendBrush, legendRect);
            }
            g.DrawRectangle(Pens.Gray, legendRect);

            // Заголовок легенды
            g.DrawString("Легенда:", new Font("Arial", 9, FontStyle.Bold),
                Brushes.Black, legendRect.X + 5, legendRect.Y + 5);

            // Линия высоты
            int lineY = legendRect.Y + 25;
            g.DrawLine(new Pen(Color.Blue, 2),
                legendRect.X + 10, lineY,
                legendRect.X + 30, lineY);
            g.DrawString("Высота (const)", new Font("Arial", 8),
                Brushes.Blue, legendRect.X + 35, lineY - 8);

            // Линия энергии
            lineY = legendRect.Y + 45;
            g.DrawLine(new Pen(Color.Red, 2),
                legendRect.X + 10, lineY,
                legendRect.X + 30, lineY);
            g.DrawString("Кинетическая энергия", new Font("Arial", 8),
                Brushes.Red, legendRect.X + 35, lineY - 8);
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            // Устанавливаем начальные значения
            velocityValueLabel.Text = $"{CalculateFinalVelocity():F2} м/с";

            // Обновляем информационные метки
            infoLabel1.Text = $"Время падения: {time} с, Начальная скорость: {initialVelocity} м/с";

            double height = CalculateHeight();
            infoLabel2.Text = $"Высота падения: {height:F2} м";

            // Рассчитываем начальные данные для отображения графика
            CalculateData(1, 100, 5);
        }
    }
}