//namespace LaboratoryWork6
//{
//    partial class Game1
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
//            button1.Location = new Point(313, 207);
//            button1.Name = "button1";
//            button1.Size = new Size(94, 29);
//            button1.TabIndex = 0;
//            button1.Text = "button1";
//            button1.UseVisualStyleBackColor = true;
//            button1.Click += button1_Click;
//            // 
//            // textBox1
//            // 
//            textBox1.Location = new Point(313, 86);
//            textBox1.Name = "textBox1";
//            textBox1.Size = new Size(125, 27);
//            textBox1.TabIndex = 1;
//            textBox1.Text = "This Form2";
//            // 
//            // Form2
//            // 
//            AutoScaleDimensions = new SizeF(8F, 20F);
//            AutoScaleMode = AutoScaleMode.Font;
//            ClientSize = new Size(800, 450);
//            Controls.Add(textBox1);
//            Controls.Add(button1);
//            Name = "Form2";
//            Text = "Form2";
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
    partial class Game1
    {
        private System.ComponentModel.IContainer components = null;

        // Объявление элементов управления
        private System.Windows.Forms.Label lblFormula;
        private System.Windows.Forms.Label lblInputA;
        private System.Windows.Forms.Label lblInputB;
        private System.Windows.Forms.Label lblAttempts;
        private System.Windows.Forms.TextBox txtA;
        private System.Windows.Forms.TextBox txtB;
        private System.Windows.Forms.NumericUpDown numAttempts;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.GroupBox grpGame;
        private System.Windows.Forms.TextBox txtGuess;
        private System.Windows.Forms.Button btnCheck;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ProgressBar progressBarTime;
        private System.Windows.Forms.Timer gameTimer;
        private System.Windows.Forms.Label lblTimer;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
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
            this.components = new System.ComponentModel.Container();
            this.lblFormula = new System.Windows.Forms.Label();
            this.lblInputA = new System.Windows.Forms.Label();
            this.txtA = new System.Windows.Forms.TextBox();
            this.lblInputB = new System.Windows.Forms.Label();
            this.txtB = new System.Windows.Forms.TextBox();
            this.lblAttempts = new System.Windows.Forms.Label();
            this.numAttempts = new System.Windows.Forms.NumericUpDown();
            this.btnStart = new System.Windows.Forms.Button();
            this.grpGame = new System.Windows.Forms.GroupBox();
            this.txtGuess = new System.Windows.Forms.TextBox();
            this.btnCheck = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.progressBarTime = new System.Windows.Forms.ProgressBar();
            this.lblTimer = new System.Windows.Forms.Label();
            this.gameTimer = new System.Windows.Forms.Timer(this.components);

            ((System.ComponentModel.ISupportInitialize)(this.numAttempts)).BeginInit();
            this.grpGame.SuspendLayout();
            this.SuspendLayout();

            // 
            // lblFormula (Отображение формулы)
            // 
            this.lblFormula.AutoSize = true;
            this.lblFormula.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblFormula.Location = new System.Drawing.Point(20, 20);
            this.lblFormula.Name = "lblFormula";
            this.lblFormula.Size = new System.Drawing.Size(350, 23);
            this.lblFormula.Text = "Формула: F = sin²( log₅(b) / √cos(2a) )";

            // 
            // Подписи и поля ввода параметров
            // 
            this.lblInputA.Location = new System.Drawing.Point(20, 60);
            this.lblInputA.Text = "Параметр a (°):";

            this.txtA.Location = new System.Drawing.Point(140, 57);
            this.txtA.Size = new System.Drawing.Size(60, 27);

            this.lblInputB.Location = new System.Drawing.Point(20, 100);
            this.lblInputB.Text = "Параметр b (b>0):";

            this.txtB.Location = new System.Drawing.Point(140, 97);
            this.txtB.Size = new System.Drawing.Size(60, 27);

            // 
            // Настройка попыток
            // 
            this.lblAttempts.Location = new System.Drawing.Point(220, 60);
            this.lblAttempts.Text = "Попыток:";

            this.numAttempts.Size = new System.Drawing.Size(60, 27);
            this.numAttempts.Location = new System.Drawing.Point(300, 58);
            this.numAttempts.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numAttempts.Value = new decimal(new int[] { 3, 0, 0, 0 });

            // 
            // Кнопка Старт
            // 
            this.btnStart.Location = new System.Drawing.Point(220, 95);
            this.btnStart.Size = new System.Drawing.Size(200, 30);
            this.btnStart.Text = "Начать игру";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);

            // 
            // grpGame (Контейнер для игрового процесса)
            // 
            this.grpGame.Controls.Add(this.txtGuess);
            this.grpGame.Controls.Add(this.btnCheck);
            this.grpGame.Controls.Add(this.lblStatus);
            this.grpGame.Controls.Add(this.progressBarTime);
            this.grpGame.Controls.Add(this.lblTimer);
            this.grpGame.Enabled = false;
            this.grpGame.Location = new System.Drawing.Point(20, 150);
            this.grpGame.Size = new System.Drawing.Size(440, 160);
            this.grpGame.Text = "Угадывание (2 знака после запятой)";

            this.txtGuess.Location = new System.Drawing.Point(20, 40);
            this.txtGuess.Size = new System.Drawing.Size(100, 27);

            this.btnCheck.Location = new System.Drawing.Point(130, 39);
            this.btnCheck.Size = new System.Drawing.Size(100, 30);
            this.btnCheck.Text = "Проверить";
            this.btnCheck.Click += new System.EventHandler(this.btnCheck_Click);

            this.lblStatus.Location = new System.Drawing.Point(20, 80);
            this.lblStatus.Size = new System.Drawing.Size(400, 20);
            this.lblStatus.Text = "Введите ответ и нажмите Проверить";

            this.progressBarTime.Location = new System.Drawing.Point(20, 115);
            this.progressBarTime.Size = new System.Drawing.Size(320, 23);

            this.lblTimer.Location = new System.Drawing.Point(350, 117);
            this.lblTimer.Size = new System.Drawing.Size(50, 20);
            this.lblTimer.Text = "30s";

            // 
            // gameTimer
            // 
            this.gameTimer.Interval = 1000;
            this.gameTimer.Tick += new System.EventHandler(this.gameTimer_Tick);

            // 
            // Настройка формы Game1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(482, 333);
            this.Controls.Add(this.lblFormula);
            this.Controls.Add(this.lblInputA);
            this.Controls.Add(this.txtA);
            this.Controls.Add(this.lblInputB);
            this.Controls.Add(this.txtB);
            this.Controls.Add(this.lblAttempts);
            this.Controls.Add(this.numAttempts);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.grpGame);
            this.Name = "Game1";
            this.Text = "Математическая Игра: Угадай значение";
            ((System.ComponentModel.ISupportInitialize)(this.numAttempts)).EndInit();
            this.grpGame.ResumeLayout(false);
            this.grpGame.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}