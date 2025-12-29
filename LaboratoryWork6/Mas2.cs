//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Data;
//using System.Drawing;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Forms;

//namespace LaboratoryWork6
//{
//    public partial class Mas2 : Form
//    {
//        public Mas2()
//        {
//            InitializeComponent();
//        }



//        private void btnBlack_Click(object sender, EventArgs e)
//        {
//            this.Close();
//        }

//        private void textBox1_TextChanged(object sender, EventArgs e)
//        {

//        }
//    }
//}


using System;
using System.Drawing;
using System.Windows.Forms;

namespace LaboratoryWork6
{
    public partial class Mas2 : Form
    {
        private MyArray _myArray;

        public Mas2()
        {
            InitializeComponent();
            SetupDataGridView();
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

        private void SetupDataGridView()
        {
            dgvArray.AllowUserToAddRows = false;
            dgvArray.ColumnCount = 0;
            dgvArray.RowHeadersVisible = false;
        }

        // Обновление таблицы на основе массива
        private void UpdateGrid()
        {
            dgvArray.ColumnCount = _myArray.Length;
            for (int i = 0; i < _myArray.Length; i++)
            {
                dgvArray.Columns[i].Name = $"[{i}]";
                dgvArray.Columns[i].Width = 40;
                dgvArray.Rows[0].Cells[i].Value = _myArray.Data[i];
                dgvArray.Rows[0].Cells[i].Style.BackColor = Color.White; // Сброс цвета
            }
        }

        // Кнопка: Создать массив (размер из поля ввода)
        private void btnCreate_Click(object sender, EventArgs e)
        {
            int size = (int)numSize.Value;
            _myArray = new MyArray(size);
            dgvArray.RowCount = 1;
            UpdateGrid();
        }

        // Кнопка: По умолчанию (10 элементов)
        private void btnDefault_Click(object sender, EventArgs e)
        {
            _myArray = new MyArray(10);
            dgvArray.RowCount = 1;
            UpdateGrid();
        }

        // Кнопка: Заполнить случайно
        private void btnRandom_Click(object sender, EventArgs e)
        {
            if (_myArray == null) return;
            _myArray.FillRandom();
            UpdateGrid();
        }

        // Кнопка: Сортировка
        private void btnSort_Click(object sender, EventArgs e)
        {
            if (_myArray == null) return;
            _myArray.InsertionSort();
            UpdateGrid();
        }

        // Кнопка: Статистика и выделение цветом
        private void btnStats_Click(object sender, EventArgs e)
        {
            if (_myArray == null || _myArray.Length == 0) return;

            int max = _myArray.GetMax();
            int min = _myArray.GetMin();
            double avg = _myArray.GetAverage();

            lblInfo.Text = $"Мин: {min} | Макс: {max} | Среднее: {avg:F2}";

            // Выделение цветом в DataGridView
            for (int i = 0; i < dgvArray.ColumnCount; i++)
            {
                var cell = dgvArray.Rows[0].Cells[i];
                cell.Style.BackColor = Color.White; // Сброс

                if (Convert.ToInt32(cell.Value) == max)
                    cell.Style.BackColor = Color.LightGreen;
                if (Convert.ToInt32(cell.Value) == min)
                    cell.Style.BackColor = Color.LightPink;
            }
        }

        // Синхронизация при ручном редактировании ячейки
        private void dgvArray_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (_myArray != null && e.ColumnIndex >= 0)
            {
                if (int.TryParse(dgvArray.Rows[0].Cells[e.ColumnIndex].Value?.ToString(), out int val))
                {
                    _myArray.UpdateValue(e.ColumnIndex, val);
                }
            }
        }
    }
}