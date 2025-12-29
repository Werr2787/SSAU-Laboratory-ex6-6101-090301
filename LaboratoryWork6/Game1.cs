//namespace LaboratoryWork6
//{
//    public partial class Game1 : Form
//    {
//        public Game1()
//        {
//            InitializeComponent();
//        }


//        private void button1_Click(object sender, EventArgs e)
//        {
//            this.Close();
//        }
//    }
//}

using System;
using System.Drawing;
using System.Windows.Forms;

namespace LaboratoryWork6
{
    public partial class Game1 : Form
    {
        private double _targetAnswer; // Правильный ответ
        private int _remainingAttempts; // Оставшиеся попытки
        private int _timeLeft; // Оставшееся время
        private const int MaxTime = 30; // Лимит времени в секундах


        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // 1. Останавливаем таймер игры, чтобы время не шло во время показа окна
            bool wasTimerRunning = gameTimer.Enabled;
            if (wasTimerRunning) gameTimer.Stop();

            // 2. Показываем стандартный диалог подтверждения
            DialogResult result = MessageBox.Show(
                "Вы уверены, что хотите выйти из игры?",
                "Подтверждение выхода",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            // 3. Если пользователь нажал "Нет", отменяем закрытие
            if (result == DialogResult.No)
            {
                e.Cancel = true;
                // Если игра была активна, запускаем таймер обратно
                if (wasTimerRunning) gameTimer.Start();
            }
            else
            {
                // Если пользователь согласен на выход, освобождаем ресурсы
                gameTimer.Dispose();
                base.OnFormClosing(e);
            }
        }

        public Game1()
        {
            InitializeComponent();
            progressBarTime.Maximum = MaxTime;

            // Гарантируем видимость текста
            numAttempts.AutoSize = false; // Отключаем авторазмер
            numAttempts.Width = 70;       // Устанавливаем достаточную ширину
            numAttempts.TextAlign = HorizontalAlignment.Center; // Центрируем число
        }

        // Кнопка Старт: инициализация игры и вычисление формулы
        private void btnStart_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtA.Text, out double a) && double.TryParse(txtB.Text, out double b))
            {
                // Проверка условий b > 0 и cos(2a) > 0 (как в исходном Game.cs)
                double cosVal = Math.Cos(2 * a * Math.PI / 180);
                if (b <= 0 || cosVal <= 0)
                {
                    MessageBox.Show("Ошибка: b должно быть > 0, а cos(2a) должен быть > 0!", "Ошибка вычислений");
                    return;
                }

                // Вычисление формулы
                // F = sin²( (log₅(b) / √cos(2a°))° )
                double logVal = Math.Log(b, 5);
                double sqrtCos = Math.Sqrt(cosVal);
                _targetAnswer = Math.Round(Math.Pow(Math.Sin((logVal / sqrtCos) * Math.PI / 180), 2), 2);

                // Подготовка интерфейса
                _remainingAttempts = (int)numAttempts.Value;
                _timeLeft = MaxTime;

                grpGame.Enabled = true;
                lblStatus.Text = $"Игра началась! У вас {_remainingAttempts} попыток.";
                lblStatus.ForeColor = Color.Black;

                progressBarTime.Value = MaxTime;
                lblTimer.Text = $"{_timeLeft}s";
                gameTimer.Start();

                btnStart.Enabled = false; // Блокируем смену параметров во время игры
            }
            else
            {
                MessageBox.Show("Введите корректные числа в поля a и b.");
            }
        }

        // Кнопка Проверить: сравнение ввода пользователя с ответом
        private void btnCheck_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtGuess.Text, out double userGuess))
            {
                if (Math.Abs(userGuess - _targetAnswer) < 0.001) // Сравнение с допуском
                {
                    EndGame("Поздравляем! Вы угадали число!", Color.Green);
                }
                else
                {
                    _remainingAttempts--;
                    if (_remainingAttempts > 0)
                    {
                        lblStatus.Text = $"Неверно! Осталось попыток: {_remainingAttempts}";
                        lblStatus.ForeColor = Color.DarkRed;
                    }
                    else
                    {
                        EndGame($"Вы проиграли! Правильный ответ был: {_targetAnswer}", Color.Red);
                    }
                }
            }
        }

        // Тик таймера (каждую секунду)
        private void gameTimer_Tick(object sender, EventArgs e)
        {
            _timeLeft--;
            if (_timeLeft >= 0)
            {
                progressBarTime.Value = _timeLeft;
                lblTimer.Text = $"{_timeLeft}s";
            }

            if (_timeLeft <= 0)
            {
                EndGame("Время вышло! Вы проиграли.", Color.Red);
            }
        }

        // Завершение игры и сброс состояния
        private void EndGame(string message, Color color)
        {
            gameTimer.Stop();
            lblStatus.Text = message;
            lblStatus.ForeColor = color;
            grpGame.Enabled = false;
            btnStart.Enabled = true;
            MessageBox.Show(message, "Конец игры");
        }
    }
}