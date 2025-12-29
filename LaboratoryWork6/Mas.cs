using System;
using System.Linq;

namespace LaboratoryWork6
{
    public class MyArray
    {
        private int[] _array;

        public int[] Data => _array;
        public int Length => _array?.Length ?? 0;

        public MyArray(int size)
        {
            _array = new int[size];
        }

        // Заполнение случайными числами
        public void FillRandom()
        {
            Random rnd = new Random();
            for (int i = 0; i < _array.Length; i++)
                _array[i] = rnd.Next(-50, 50);
        }

        // Сортировка (используем ваш алгоритм вставками)
        public void InsertionSort()
        {
            for (int i = 1; i < _array.Length; i++)
            {
                int key = _array[i];
                int j = i - 1;
                while (j >= 0 && _array[j] > key)
                {
                    _array[j + 1] = _array[j];
                    j = j - 1;
                }
                _array[j + 1] = key;
            }
        }

        // Статистика
        public int GetMax() => _array.Max();
        public int GetMin() => _array.Min();
        public double GetAverage() => _array.Average();

        // Метод для синхронизации данных из DataGridView обратно в массив
        public void UpdateValue(int index, int value)
        {
            if (index >= 0 && index < _array.Length)
                _array[index] = value;
        }
    }
}