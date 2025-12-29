using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LaboratoryWork6
{
    public partial class ToAvtor4 : Form
    {
        public ToAvtor4()
        {
            InitializeComponent();

            // Создаем текстовую метку
            Label labelInfo = new Label();
            labelInfo.Text = "Автор: Анисимов Григорий Алексеевич\nГруппа: 6101-09.03.01D";
            labelInfo.AutoSize = true;
            labelInfo.Location = new Point(100, 125); // Координаты размещения
            labelInfo.Font = new Font("Arial", 22, FontStyle.Bold);

            // Добавляем метку на форму
            this.Controls.Add(labelInfo);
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
    }
}
