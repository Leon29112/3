namespace _3_2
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
            this.labelV0 = new System.Windows.Forms.Label();
            this.labelAlpha = new System.Windows.Forms.Label();
            this.labelDt = new System.Windows.Forms.Label();
            this.buttonSimulate = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.textBoxV0 = new System.Windows.Forms.TextBox();
            this.comboBoxAlpha = new System.Windows.Forms.ComboBox();
            this.textBoxDt = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // labelV0
            // 
            this.labelV0.AutoSize = true;
            this.labelV0.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelV0.Location = new System.Drawing.Point(62, 20);
            this.labelV0.Name = "labelV0";
            this.labelV0.Size = new System.Drawing.Size(167, 17);
            this.labelV0.TabIndex = 0;
            this.labelV0.Text = "Начальная скорость v₀:";
            // 
            // labelAlpha
            // 
            this.labelAlpha.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelAlpha.Location = new System.Drawing.Point(331, 20);
            this.labelAlpha.Name = "labelAlpha";
            this.labelAlpha.Size = new System.Drawing.Size(80, 20);
            this.labelAlpha.TabIndex = 1;
            this.labelAlpha.Text = "Угол α:";
            // 
            // labelDt
            // 
            this.labelDt.AutoSize = true;
            this.labelDt.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelDt.Location = new System.Drawing.Point(535, 20);
            this.labelDt.Name = "labelDt";
            this.labelDt.Size = new System.Drawing.Size(57, 17);
            this.labelDt.TabIndex = 2;
            this.labelDt.Text = "Шаг Δt:";
            // 
            // buttonSimulate
            // 
            this.buttonSimulate.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonSimulate.Location = new System.Drawing.Point(723, 13);
            this.buttonSimulate.Name = "buttonSimulate";
            this.buttonSimulate.Size = new System.Drawing.Size(207, 30);
            this.buttonSimulate.TabIndex = 3;
            this.buttonSimulate.Text = "Запустить моделирование";
            this.buttonSimulate.UseVisualStyleBackColor = true;
            this.buttonSimulate.Click += new System.EventHandler(this.buttonSimulate_Click_1);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.White;
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Location = new System.Drawing.Point(450, 60);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(520, 500);
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(20, 60);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dataGridView1.Size = new System.Drawing.Size(424, 500);
            this.dataGridView1.TabIndex = 5;
            // 
            // textBoxV0
            // 
            this.textBoxV0.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxV0.Location = new System.Drawing.Point(243, 17);
            this.textBoxV0.Name = "textBoxV0";
            this.textBoxV0.Size = new System.Drawing.Size(80, 25);
            this.textBoxV0.TabIndex = 6;
            this.textBoxV0.Text = "70";
            // 
            // comboBoxAlpha
            // 
            this.comboBoxAlpha.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxAlpha.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.comboBoxAlpha.FormattingEnabled = true;
            this.comboBoxAlpha.Items.AddRange(new object[] {
            "π/6 (30°)",
            "π/4 (45°)",
            "π/3 (60°)",
            "π/8 (22.5°)",
            "π/12 (15°)",
            "π/2 (90°)"});
            this.comboBoxAlpha.Location = new System.Drawing.Point(403, 16);
            this.comboBoxAlpha.Name = "comboBoxAlpha";
            this.comboBoxAlpha.Size = new System.Drawing.Size(121, 25);
            this.comboBoxAlpha.TabIndex = 7;
            // 
            // textBoxDt
            // 
            this.textBoxDt.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBoxDt.Location = new System.Drawing.Point(600, 15);
            this.textBoxDt.Name = "textBoxDt";
            this.textBoxDt.Size = new System.Drawing.Size(100, 25);
            this.textBoxDt.TabIndex = 8;
            this.textBoxDt.Text = "0,05";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(197, 563);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(503, 19);
            this.label1.TabIndex = 10;
            this.label1.Text = "Введите параметры и нажмите кнопку для моделирования";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(535, 590);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(0, 17);
            this.label3.TabIndex = 11;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(20, 590);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(0, 17);
            this.label2.TabIndex = 12;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(982, 703);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBoxDt);
            this.Controls.Add(this.comboBoxAlpha);
            this.Controls.Add(this.textBoxV0);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.buttonSimulate);
            this.Controls.Add(this.labelDt);
            this.Controls.Add(this.labelAlpha);
            this.Controls.Add(this.labelV0);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Моделирование полета тела";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelV0;
        private System.Windows.Forms.Label labelAlpha;
        private System.Windows.Forms.Label labelDt;
        private System.Windows.Forms.Button buttonSimulate;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox textBoxV0;
        private System.Windows.Forms.ComboBox comboBoxAlpha;
        private System.Windows.Forms.TextBox textBoxDt;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
    }
}

