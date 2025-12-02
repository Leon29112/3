namespace _3
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.mainSplitContainer = new System.Windows.Forms.SplitContainer();
            this.resultsListBox = new System.Windows.Forms.ListBox();
            this.velocityPanel = new System.Windows.Forms.Panel();
            this.stepTextBox = new System.Windows.Forms.TextBox();
            this.infoLabel2 = new System.Windows.Forms.Label();
            this.minMassTextBox = new System.Windows.Forms.TextBox();
            this.maxMassTextBox = new System.Windows.Forms.TextBox();
            this.calculateButton = new System.Windows.Forms.Button();
            this.infoLabel1 = new System.Windows.Forms.Label();
            this.toLabel = new System.Windows.Forms.Label();
            this.stepLabel = new System.Windows.Forms.Label();
            this.massLabel = new System.Windows.Forms.Label();
            this.controlPanel = new System.Windows.Forms.Panel();
            this.graphPanel = new System.Windows.Forms.Panel();
            this.formulaLabel = new System.Windows.Forms.Label();
            this.formulaPanel = new System.Windows.Forms.Panel();
            this.resultsTitleLabel = new System.Windows.Forms.Label();
            this.velocityTitleLabel = new System.Windows.Forms.Label();
            this.velocityValueLabel = new System.Windows.Forms.Label();
            this.velocityFormulaLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.mainSplitContainer)).BeginInit();
            this.mainSplitContainer.Panel1.SuspendLayout();
            this.mainSplitContainer.Panel2.SuspendLayout();
            this.mainSplitContainer.SuspendLayout();
            this.velocityPanel.SuspendLayout();
            this.controlPanel.SuspendLayout();
            this.formulaPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // mainSplitContainer
            // 
            this.mainSplitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainSplitContainer.Location = new System.Drawing.Point(0, 0);
            this.mainSplitContainer.Name = "mainSplitContainer";
            // 
            // mainSplitContainer.Panel1
            // 
            this.mainSplitContainer.Panel1.Controls.Add(this.graphPanel);
            this.mainSplitContainer.Panel1.Controls.Add(this.controlPanel);
            // 
            // mainSplitContainer.Panel2
            // 
            this.mainSplitContainer.Panel2.BackColor = System.Drawing.Color.White;
            this.mainSplitContainer.Panel2.Controls.Add(this.resultsTitleLabel);
            this.mainSplitContainer.Panel2.Controls.Add(this.resultsListBox);
            this.mainSplitContainer.Panel2.Controls.Add(this.velocityPanel);
            this.mainSplitContainer.Size = new System.Drawing.Size(1123, 695);
            this.mainSplitContainer.SplitterDistance = 666;
            this.mainSplitContainer.TabIndex = 0;
            // 
            // resultsListBox
            // 
            this.resultsListBox.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.resultsListBox.FormattingEnabled = true;
            this.resultsListBox.ItemHeight = 18;
            this.resultsListBox.Location = new System.Drawing.Point(4, 27);
            this.resultsListBox.Name = "resultsListBox";
            this.resultsListBox.Size = new System.Drawing.Size(446, 580);
            this.resultsListBox.TabIndex = 0;
            // 
            // velocityPanel
            // 
            this.velocityPanel.BackColor = System.Drawing.Color.LightBlue;
            this.velocityPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.velocityPanel.Controls.Add(this.velocityTitleLabel);
            this.velocityPanel.Controls.Add(this.velocityFormulaLabel);
            this.velocityPanel.Controls.Add(this.velocityValueLabel);
            this.velocityPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.velocityPanel.Location = new System.Drawing.Point(0, 613);
            this.velocityPanel.Name = "velocityPanel";
            this.velocityPanel.Size = new System.Drawing.Size(453, 82);
            this.velocityPanel.TabIndex = 0;
            // 
            // stepTextBox
            // 
            this.stepTextBox.Location = new System.Drawing.Point(364, 15);
            this.stepTextBox.Name = "stepTextBox";
            this.stepTextBox.Size = new System.Drawing.Size(50, 22);
            this.stepTextBox.TabIndex = 3;
            this.stepTextBox.Text = "5";
            // 
            // infoLabel2
            // 
            this.infoLabel2.AutoSize = true;
            this.infoLabel2.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.infoLabel2.Location = new System.Drawing.Point(12, 71);
            this.infoLabel2.Name = "infoLabel2";
            this.infoLabel2.Size = new System.Drawing.Size(137, 16);
            this.infoLabel2.TabIndex = 7;
            this.infoLabel2.Text = "Высота падения:  м";
            // 
            // minMassTextBox
            // 
            this.minMassTextBox.Location = new System.Drawing.Point(158, 15);
            this.minMassTextBox.Name = "minMassTextBox";
            this.minMassTextBox.Size = new System.Drawing.Size(50, 22);
            this.minMassTextBox.TabIndex = 2;
            this.minMassTextBox.Text = "1";
            // 
            // maxMassTextBox
            // 
            this.maxMassTextBox.Location = new System.Drawing.Point(243, 15);
            this.maxMassTextBox.Name = "maxMassTextBox";
            this.maxMassTextBox.Size = new System.Drawing.Size(50, 22);
            this.maxMassTextBox.TabIndex = 1;
            this.maxMassTextBox.Text = "100";
            // 
            // calculateButton
            // 
            this.calculateButton.Location = new System.Drawing.Point(434, 14);
            this.calculateButton.Name = "calculateButton";
            this.calculateButton.Size = new System.Drawing.Size(111, 23);
            this.calculateButton.TabIndex = 8;
            this.calculateButton.Text = "Рассчитать";
            this.calculateButton.UseVisualStyleBackColor = true;
            this.calculateButton.Click += new System.EventHandler(this.CalculateButton_Click);
            // 
            // infoLabel1
            // 
            this.infoLabel1.AutoSize = true;
            this.infoLabel1.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.infoLabel1.Location = new System.Drawing.Point(12, 48);
            this.infoLabel1.Name = "infoLabel1";
            this.infoLabel1.Size = new System.Drawing.Size(312, 16);
            this.infoLabel1.TabIndex = 6;
            this.infoLabel1.Text = "\"Время падения:  с, Начальная скорость: м/с\"";
            // 
            // toLabel
            // 
            this.toLabel.AutoSize = true;
            this.toLabel.Location = new System.Drawing.Point(214, 18);
            this.toLabel.Name = "toLabel";
            this.toLabel.Size = new System.Drawing.Size(23, 16);
            this.toLabel.TabIndex = 4;
            this.toLabel.Text = "до";
            // 
            // stepLabel
            // 
            this.stepLabel.AutoSize = true;
            this.stepLabel.Location = new System.Drawing.Point(299, 18);
            this.stepLabel.Name = "stepLabel";
            this.stepLabel.Size = new System.Drawing.Size(59, 16);
            this.stepLabel.TabIndex = 5;
            this.stepLabel.Text = "Шаг (кг):";
            // 
            // massLabel
            // 
            this.massLabel.AutoSize = true;
            this.massLabel.Location = new System.Drawing.Point(12, 18);
            this.massLabel.Name = "massLabel";
            this.massLabel.Size = new System.Drawing.Size(133, 16);
            this.massLabel.TabIndex = 3;
            this.massLabel.Text = "Диапазон масс (кг):";
            // 
            // controlPanel
            // 
            this.controlPanel.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.controlPanel.Controls.Add(this.formulaPanel);
            this.controlPanel.Controls.Add(this.calculateButton);
            this.controlPanel.Controls.Add(this.infoLabel2);
            this.controlPanel.Controls.Add(this.stepTextBox);
            this.controlPanel.Controls.Add(this.minMassTextBox);
            this.controlPanel.Controls.Add(this.infoLabel1);
            this.controlPanel.Controls.Add(this.maxMassTextBox);
            this.controlPanel.Controls.Add(this.stepLabel);
            this.controlPanel.Controls.Add(this.massLabel);
            this.controlPanel.Controls.Add(this.toLabel);
            this.controlPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.controlPanel.Location = new System.Drawing.Point(0, 0);
            this.controlPanel.Name = "controlPanel";
            this.controlPanel.Size = new System.Drawing.Size(666, 133);
            this.controlPanel.TabIndex = 0;
            // 
            // graphPanel
            // 
            this.graphPanel.BackColor = System.Drawing.Color.White;
            this.graphPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.graphPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.graphPanel.Location = new System.Drawing.Point(0, 133);
            this.graphPanel.Name = "graphPanel";
            this.graphPanel.Size = new System.Drawing.Size(666, 562);
            this.graphPanel.TabIndex = 1;
            this.graphPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.GraphPanel_Paint);
            // 
            // formulaLabel
            // 
            this.formulaLabel.AutoSize = true;
            this.formulaLabel.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.formulaLabel.Location = new System.Drawing.Point(3, 5);
            this.formulaLabel.Name = "formulaLabel";
            this.formulaLabel.Size = new System.Drawing.Size(336, 16);
            this.formulaLabel.TabIndex = 8;
            this.formulaLabel.Text = "Формулы: h = v₀·t + (g·t²)/2 | v = v₀ + g·t | E = (m·v²)/2";
            this.formulaLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // formulaPanel
            // 
            this.formulaPanel.BackColor = System.Drawing.Color.LightYellow;
            this.formulaPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.formulaPanel.Controls.Add(this.formulaLabel);
            this.formulaPanel.Location = new System.Drawing.Point(15, 94);
            this.formulaPanel.Name = "formulaPanel";
            this.formulaPanel.Size = new System.Drawing.Size(450, 25);
            this.formulaPanel.TabIndex = 2;
            // 
            // resultsTitleLabel
            // 
            this.resultsTitleLabel.AutoSize = true;
            this.resultsTitleLabel.BackColor = System.Drawing.Color.SteelBlue;
            this.resultsTitleLabel.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.resultsTitleLabel.ForeColor = System.Drawing.Color.White;
            this.resultsTitleLabel.Location = new System.Drawing.Point(144, 5);
            this.resultsTitleLabel.Name = "resultsTitleLabel";
            this.resultsTitleLabel.Size = new System.Drawing.Size(185, 19);
            this.resultsTitleLabel.TabIndex = 1;
            this.resultsTitleLabel.Text = "Результаты расчетов";
            this.resultsTitleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // velocityTitleLabel
            // 
            this.velocityTitleLabel.AutoSize = true;
            this.velocityTitleLabel.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.velocityTitleLabel.Location = new System.Drawing.Point(10, 8);
            this.velocityTitleLabel.Name = "velocityTitleLabel";
            this.velocityTitleLabel.Size = new System.Drawing.Size(153, 18);
            this.velocityTitleLabel.TabIndex = 2;
            this.velocityTitleLabel.Text = "Конечная скорость:";
            // 
            // velocityValueLabel
            // 
            this.velocityValueLabel.AutoSize = true;
            this.velocityValueLabel.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.velocityValueLabel.Location = new System.Drawing.Point(10, 25);
            this.velocityValueLabel.Name = "velocityValueLabel";
            this.velocityValueLabel.Size = new System.Drawing.Size(73, 19);
            this.velocityValueLabel.TabIndex = 3;
            this.velocityValueLabel.Text = "0.00 м/с";
            // 
            // velocityFormulaLabel
            // 
            this.velocityFormulaLabel.AutoSize = true;
            this.velocityFormulaLabel.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.velocityFormulaLabel.Location = new System.Drawing.Point(120, 28);
            this.velocityFormulaLabel.Name = "velocityFormulaLabel";
            this.velocityFormulaLabel.Size = new System.Drawing.Size(68, 16);
            this.velocityFormulaLabel.TabIndex = 4;
            this.velocityFormulaLabel.Text = "v = v₀ + g·t";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1123, 695);
            this.Controls.Add(this.mainSplitContainer);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.mainSplitContainer.Panel1.ResumeLayout(false);
            this.mainSplitContainer.Panel2.ResumeLayout(false);
            this.mainSplitContainer.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.mainSplitContainer)).EndInit();
            this.mainSplitContainer.ResumeLayout(false);
            this.velocityPanel.ResumeLayout(false);
            this.velocityPanel.PerformLayout();
            this.controlPanel.ResumeLayout(false);
            this.controlPanel.PerformLayout();
            this.formulaPanel.ResumeLayout(false);
            this.formulaPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer mainSplitContainer;
        private System.Windows.Forms.TextBox stepTextBox;
        private System.Windows.Forms.TextBox minMassTextBox;
        private System.Windows.Forms.TextBox maxMassTextBox;
        private System.Windows.Forms.ListBox resultsListBox;
        private System.Windows.Forms.Button calculateButton;
        private System.Windows.Forms.Label infoLabel2;
        private System.Windows.Forms.Label infoLabel1;
        private System.Windows.Forms.Label stepLabel;
        private System.Windows.Forms.Label toLabel;
        private System.Windows.Forms.Label massLabel;
        private System.Windows.Forms.Panel velocityPanel;
        private System.Windows.Forms.Panel graphPanel;
        private System.Windows.Forms.Panel controlPanel;
        private System.Windows.Forms.Label formulaLabel;
        private System.Windows.Forms.Panel formulaPanel;
        private System.Windows.Forms.Label velocityFormulaLabel;
        private System.Windows.Forms.Label velocityValueLabel;
        private System.Windows.Forms.Label velocityTitleLabel;
        private System.Windows.Forms.Label resultsTitleLabel;
    }
}

