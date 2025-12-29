using System;
using System.Drawing;
using System.Windows.Forms;

namespace LaboratoryWork6
{
    public partial class Game3 : Form
    {
        private DataGridView dgvField;
        private System.Windows.Forms.Timer gameTimer;
        private Label lblScore;

        // Константы поля
        private const int WIDTH = 10;
        private const int HEIGHT = 10;

        // Данные игры
        private bool[,] field = new bool[HEIGHT, WIDTH]; // Застывшие блоки
        private Tetromino currentPiece;
        private int currentX, currentY;
        private int score = 0;
        private Random random = new Random();


        public Game3()
        {
            InitializeComponent();

            this.KeyPreview = true;
            this.KeyDown += new KeyEventHandler(Game3_KeyDown);

            SetupGameInterface(); // Строим интерфейс

            SpawnNewPiece();
            UpdateDisplay();

            // Запускаем таймер ТОЛЬКО в самом конце
            gameTimer.Start();
        }

        private void SetupGameInterface()
        {
            this.Text = "Тетрис - Лабораторная 6";
            this.Size = new Size(360, 520);

            // 1. Создаем и настраиваем таблицу
            dgvField = new DataGridView();
            dgvField.Location = new Point(20, 20);
            dgvField.Size = new Size(305, 305);

            // Отключаем всё лишнее
            dgvField.AllowUserToAddRows = false;       // ВАЖНО: иначе будет лишняя пустая строка
            dgvField.AllowUserToDeleteRows = false;
            dgvField.AllowUserToResizeColumns = false;
            dgvField.AllowUserToResizeRows = false;
            dgvField.RowHeadersVisible = false;
            dgvField.ColumnHeadersVisible = false;
            dgvField.ScrollBars = ScrollBars.None;
            dgvField.ReadOnly = true;
            dgvField.Enabled = false;                  // Чтобы фокус не падал на ячейки

            dgvField.DefaultCellStyle.SelectionBackColor = Color.White;
            dgvField.ClearSelection();

            // 2. Сначала задаем КОЛОНКИ
            dgvField.ColumnCount = WIDTH;
            for (int i = 0; i < WIDTH; i++)
            {
                dgvField.Columns[i].Width = 30;
            }

            // 3. Задаем высоту будущих строк через шаблон
            dgvField.RowTemplate.Height = 30;

            // 4. И только теперь создаем сами СТРОКИ
            dgvField.RowCount = HEIGHT;

            this.Controls.Add(dgvField);

            // Подпись очков
            lblScore = new Label();
            lblScore.Text = "Счет: 0";
            lblScore.Location = new Point(20, 340);
            lblScore.Font = new Font("Arial", 14, FontStyle.Bold);
            lblScore.AutoSize = true;
            this.Controls.Add(lblScore);

            // Таймер создаем, но пока НЕ запускаем (запустим в конструкторе)
            gameTimer = new System.Windows.Forms.Timer();
            gameTimer.Interval = 500;
            gameTimer.Tick += (s, e) => MoveDown();
        }

        // --- УПРАВЛЕНИЕ ---
        private void Game3_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.A:
                case Keys.Left:
                    TryMove(-1, 0);
                    break;
                case Keys.D:
                case Keys.Right:
                    TryMove(1, 0);
                    break;
                case Keys.S:
                case Keys.Down:
                    MoveDown(); // Быстрое падение
                    break;
                case Keys.W:
                case Keys.Up:
                    RotatePiece();
                    break;
            }
            UpdateDisplay(); // Обновляем экран после каждого нажатия
        }

        // --- ЛОГИКА ---
        private void MoveDown()
        {
            if (TryMove(0, 1))
            {
                UpdateDisplay();
            }
            else
            {
                LockPiece();   // Фиксируем фигуру
                ClearLines();  // Убираем линии
                SpawnNewPiece(); // Новая фигура
                UpdateDisplay();
            }
        }

        private bool TryMove(int dx, int dy)
        {
            if (IsValidPosition(currentX + dx, currentY + dy, currentPiece))
            {
                currentX += dx;
                currentY += dy;
                return true;
            }
            return false;
        }

        private void RotatePiece()
        {
            Tetromino rotated = currentPiece.Rotate();
            if (IsValidPosition(currentX, currentY, rotated))
            {
                currentPiece = rotated;
            }
        }

        private bool IsValidPosition(int x, int y, Tetromino piece)
        {
            for (int i = 0; i < piece.Size; i++)
            {
                for (int j = 0; j < piece.Size; j++)
                {
                    if (piece.Shape[i, j])
                    {
                        int nx = x + j;
                        int ny = y + i;

                        if (nx < 0 || nx >= WIDTH || ny >= HEIGHT) return false;
                        if (ny >= 0 && field[ny, nx]) return false;
                    }
                }
            }
            return true;
        }

        private void LockPiece()
        {
            for (int i = 0; i < currentPiece.Size; i++)
                for (int j = 0; j < currentPiece.Size; j++)
                    if (currentPiece.Shape[i, j] && currentY + i >= 0)
                        field[currentY + i, currentX + j] = true;
        }

        private void ClearLines()
        {
            for (int y = HEIGHT - 1; y >= 0; y--)
            {
                bool full = true;
                for (int x = 0; x < WIDTH; x++) if (!field[y, x]) { full = false; break; }

                if (full)
                {
                    score += 100;
                    for (int yy = y; yy > 0; yy--)
                        for (int xx = 0; xx < WIDTH; xx++) field[yy, xx] = field[yy - 1, xx];
                    for (int xx = 0; xx < WIDTH; xx++) field[0, xx] = false;
                    y++;
                }
            }
        }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // 1. Останавливаем таймер, чтобы игра не продолжалась в фоне во время окна подтверждения
            gameTimer.Stop();

            // 2. Показываем диалоговое окно
            DialogResult result = MessageBox.Show(
                "Вы уверены, что хотите выйти?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            // 3. Если пользователь нажал "Нет", отменяем закрытие и запускаем таймер обратно
            if (result == DialogResult.No)
            {
                e.Cancel = true;
                gameTimer.Start();
            }
            else
            {
                // Если "Да", освобождаем ресурсы
                gameTimer.Dispose();
                base.OnFormClosing(e);
            }
        }

        private void SpawnNewPiece()
        {
            TetrominoType[] types = (TetrominoType[])Enum.GetValues(typeof(TetrominoType));
            currentPiece = Tetromino.Create(types[random.Next(types.Length)]);
            currentX = WIDTH / 2 - currentPiece.Size / 2;
            currentY = 0;
            if (!IsValidPosition(currentX, currentY, currentPiece) )
            {
                gameTimer.Stop();

                // Проверяем, не закрыта ли форма уже, прежде чем показывать окно
                if (!this.IsDisposed)
                {
                    MessageBox.Show("Игра окончена! Счет: " + score);
                    this.Close();
                }
            }
        }

        // --- ОТРИСОВКА (Дисплей) ---
        private void UpdateDisplay()
        {
            // Защита от вылета: если таблица еще не готова или в ней нет строк - выходим
            if (dgvField == null || dgvField.RowCount < HEIGHT || dgvField.ColumnCount < WIDTH) return;

            lblScore.Text = $"Счет: {score}";

            // Отрисовка фона
            for (int y = 0; y < HEIGHT; y++)
            {
                for (int x = 0; x < WIDTH; x++)
                {
                    // Здесь ошибка больше не возникнет благодаря проверке выше
                    dgvField.Rows[y].Cells[x].Style.BackColor = field[y, x] ? Color.DimGray : Color.White;
                }
            }

            // Отрисовка падающей фигуры
            if (currentPiece != null)
            {
                for (int i = 0; i < currentPiece.Size; i++)
                {
                    for (int j = 0; j < currentPiece.Size; j++)
                    {
                        if (currentPiece.Shape[i, j])
                        {
                            int dy = currentY + i;
                            int dx = currentX + j;

                            // Строгая проверка границ
                            if (dy >= 0 && dy < HEIGHT && dx >= 0 && dx < WIDTH)
                            {
                                dgvField.Rows[dy].Cells[dx].Style.BackColor = Color.RoyalBlue;
                            }
                        }
                    }
                }
            }
            dgvField.ClearSelection();
        }
    }
}