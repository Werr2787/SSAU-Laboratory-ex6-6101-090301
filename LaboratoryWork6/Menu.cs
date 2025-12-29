namespace LaboratoryWork6
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }


        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Выводим диалоговое окно с вопросом
            DialogResult result = MessageBox.Show(
                "Вы действительно хотите выйти из программы?",
                "Подтверждение выхода",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            // Если пользователь нажал "Нет", отменяем закрытие формы
            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
            else
            {
                // Если "Да", выполняем стандартное закрытие
                base.OnFormClosing(e);
            }
        }
        private void buttonToGame1(object sender, EventArgs e)
        {
            // 1. Меняем цвет фона
            this.BackColor = Color.Yellow;

            // 2. Создаем Form2 (передаем ссылку на себя)
            Game1 newForm2 = new Game1();

            // 3. Скрываем текущую форму (НЕ ЗАКРЫВАЕМ!)
            this.Hide();

            // 4. Показываем Form2
            newForm2.Show();

            // 5. Когда Form2 закроется, снова покажем Form1
            newForm2.FormClosed += (s, args) =>
            {
                if (!this.IsDisposed)
                    this.Show();
            };
        }

        private void Form1_load(object sender, FormClosingEventArgs e)
        {
            // Инициализация, если нужна
            DialogResult result = MessageBox.Show(
                "Вы уверены, что хотите выйти из программы?",
                "Подтверждение выхода",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                e.Cancel = true; // Отменяем закрытие
            }
        }

        private void buttonToMas2(object sender, EventArgs e)
        {
            // 1. Меняем цвет фона
            this.BackColor = Color.Yellow;

            // 2. Создаем Form2 (передаем ссылку на себя)
            Mas2 newForm3= new Mas2();

            // 3. Скрываем текущую форму (НЕ ЗАКРЫВАЕМ!)
            this.Hide();

            // 4. Показываем Form2
            newForm3.Show();

            // 5. Когда Form2 закроется, снова покажем Form1
            newForm3.FormClosed += (s, args) =>
            {
                if (!this.IsDisposed)
                    this.Show();
            };
        }

        private void buttonToGame3(object sender, EventArgs e)
        {
            // 1. Меняем цвет фона
            this.BackColor = Color.Yellow;

            // 2. Создаем Form2 (передаем ссылку на себя)
            Game3 game3 = new Game3();

            // 3. Скрываем текущую форму (НЕ ЗАКРЫВАЕМ!)
            this.Hide();

            // 4. Показываем Form2
            game3.Show();

            // 5. Когда Form2 закроется, снова покажем Form1
            game3.FormClosed += (s, args) =>
            {
                if (!this.IsDisposed)
                    this.Show();
            };
        }

        private void buttonToAvtor4(object sender, EventArgs e)
        {
            // 1. Меняем цвет фона
            this.BackColor = Color.Yellow;

            // 2. Создаем Form2 (передаем ссылку на себя)
            ToAvtor4 toAvtor = new ToAvtor4();

            // 3. Скрываем текущую форму (НЕ ЗАКРЫВАЕМ!)
            this.Hide();

            // 4. Показываем Form2
            toAvtor.Show();

            // 5. Когда Form2 закроется, снова покажем Form1
            toAvtor.FormClosed += (s, args) =>
            {
                if (!this.IsDisposed)
                    this.Show();
            };
        }

        // Обработчик закрытия формы (крестик или Alt+F4)
        //private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        //{

        //}
    }
}

