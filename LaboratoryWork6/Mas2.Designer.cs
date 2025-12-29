//namespace LaboratoryWork6
//{
//    partial class Mas2
//    {
//        /// <summary>
//        /// Required designer variable.
//        /// </summary>
//        private System.ComponentModel.IContainer components = null;

//        /// <summary>
//        /// Clean up any resources being used.
//        /// </summary>
//        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
//        protected override void Dispose(bool disposing)
//        {
//            if (disposing && (components != null))
//            {
//                components.Dispose();
//            }
//            base.Dispose(disposing);
//        }

//        #region Windows Form Designer generated code

//        /// <summary>
//        /// Required method for Designer support - do not modify
//        /// the contents of this method with the code editor.
//        /// </summary>
//        private void InitializeComponent()
//        {
//            button1 = new Button();
//            textBox1 = new TextBox();
//            SuspendLayout();
//            // 
//            // button1
//            // 
//            button1.Location = new Point(338, 171);
//            button1.Name = "button1";
//            button1.Size = new Size(94, 29);
//            button1.TabIndex = 0;
//            button1.Text = "button1";
//            button1.UseVisualStyleBackColor = true;
//            button1.Click += btnBlack_Click;
//            // 
//            // textBox1
//            // 
//            textBox1.Location = new Point(319, 88);
//            textBox1.Name = "textBox1";
//            textBox1.Size = new Size(125, 27);
//            textBox1.TabIndex = 1;
//            textBox1.Text = "This Form3";
//            textBox1.TextChanged += textBox1_TextChanged;
//            // 
//            // Form3
//            // 
//            AutoScaleDimensions = new SizeF(8F, 20F);
//            AutoScaleMode = AutoScaleMode.Font;
//            ClientSize = new Size(800, 450);
//            Controls.Add(textBox1);
//            Controls.Add(button1);
//            Name = "Form3";
//            Text = "Form3";
//            ResumeLayout(false);
//            PerformLayout();
//        }

//        #endregion

//        private Button button1;
//        private TextBox textBox1;
//    }
//}


namespace LaboratoryWork6
{
    partial class Mas2
    {
        private System.ComponentModel.IContainer components = null;

        // Объявление компонентов
        private System.Windows.Forms.DataGridView dgvArray;
        private System.Windows.Forms.NumericUpDown numSize;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.Button btnDefault;
        private System.Windows.Forms.Button btnRandom;
        private System.Windows.Forms.Button btnSort;
        private System.Windows.Forms.Button btnStats;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Label lblSizePrompt;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.dgvArray = new System.Windows.Forms.DataGridView();
            this.numSize = new System.Windows.Forms.NumericUpDown();
            this.btnCreate = new System.Windows.Forms.Button();
            this.btnDefault = new System.Windows.Forms.Button();
            this.btnRandom = new System.Windows.Forms.Button();
            this.btnSort = new System.Windows.Forms.Button();
            this.btnStats = new System.Windows.Forms.Button();
            this.lblInfo = new System.Windows.Forms.Label();
            this.lblSizePrompt = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvArray)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSize)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvArray (Таблица для массива)
            // 
            this.dgvArray.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvArray.Location = new System.Drawing.Point(20, 110);
            this.dgvArray.Name = "dgvArray";
            this.dgvArray.RowHeadersWidth = 51;
            this.dgvArray.Size = new System.Drawing.Size(740, 80);
            this.dgvArray.TabIndex = 0;
            this.dgvArray.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvArray_CellValueChanged);
            // 
            // lblSizePrompt (Подпись к вводу)
            // 
            this.lblSizePrompt.AutoSize = true;
            this.lblSizePrompt.Location = new System.Drawing.Point(20, 25);
            this.lblSizePrompt.Name = "lblSizePrompt";
            this.lblSizePrompt.Size = new System.Drawing.Size(125, 20);
            this.lblSizePrompt.TabIndex = 8;
            this.lblSizePrompt.Text = "Размер массива:";
            // 
            // numSize (Поле ввода размера)
            // 
            this.numSize.Location = new System.Drawing.Point(150, 23);
            this.numSize.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            this.numSize.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numSize.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // btnCreate (Создать свой)
            // 
            this.btnCreate.Location = new System.Drawing.Point(280, 20);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(150, 30);
            this.btnCreate.Text = "Создать (заданный)";
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            // 
            // btnDefault (Длина 10)
            // 
            this.btnDefault.Location = new System.Drawing.Point(440, 20);
            this.btnDefault.Name = "btnDefault";
            this.btnDefault.Size = new System.Drawing.Size(150, 30);
            this.btnDefault.Text = "Длина по умолчанию";
            this.btnDefault.Click += new System.EventHandler(this.btnDefault_Click);
            // 
            // btnRandom (Случайные числа)
            // 
            this.btnRandom.Location = new System.Drawing.Point(20, 70);
            this.btnRandom.Name = "btnRandom";
            this.btnRandom.Size = new System.Drawing.Size(150, 30);
            this.btnRandom.Text = "Заполнить Random";
            this.btnRandom.Click += new System.EventHandler(this.btnRandom_Click);
            // 
            // btnSort (Сортировка)
            // 
            this.btnSort.Location = new System.Drawing.Point(180, 70);
            this.btnSort.Name = "btnSort";
            this.btnSort.Size = new System.Drawing.Size(150, 30);
            this.btnSort.Text = "Сортировать";
            this.btnSort.Click += new System.EventHandler(this.btnSort_Click);
            // 
            // btnStats (Расчеты)
            // 
            this.btnStats.Location = new System.Drawing.Point(340, 70);
            this.btnStats.Name = "btnStats";
            this.btnStats.Size = new System.Drawing.Size(180, 30);
            this.btnStats.Text = "Мин/Макс/Среднее";
            this.btnStats.Click += new System.EventHandler(this.btnStats_Click);
            // 
            // lblInfo (Вывод результата)
            // 
            this.lblInfo.AutoSize = true;
            this.lblInfo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblInfo.Location = new System.Drawing.Point(20, 210);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(200, 23);
            this.lblInfo.Text = "Результаты появятся здесь";
            // 
            // Mas2 (Form Настройки)
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 300);
            this.Controls.Add(this.lblSizePrompt);
            this.Controls.Add(this.numSize);
            this.Controls.Add(this.btnCreate);
            this.Controls.Add(this.btnDefault);
            this.Controls.Add(this.btnRandom);
            this.Controls.Add(this.btnSort);
            this.Controls.Add(this.btnStats);
            this.Controls.Add(this.dgvArray);
            this.Controls.Add(this.lblInfo);
            this.Name = "Mas2";
            this.Text = "Работа с одномерными массивами";
            ((System.ComponentModel.ISupportInitialize)(this.dgvArray)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSize)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}