using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Linq; // Cần thiết cho hàm khởi tạo

namespace PikachuGame
{
    public partial class Form1 : Form
    {
        // -----------------------------------------------------------
        // 🔹 KHAI BÁO BIẾN VÀ HẰNG SỐ (CẬP NHẬT)
        // -----------------------------------------------------------
        private const int ROWS = 10;
        private const int COLS = 14;
        private const int ITEM_SIZE = 40; // Kích thước mỗi ô (pixels)

        private int[,] matrix = new int[ROWS, COLS];
        private Control[,] controls = new Control[ROWS, COLS]; // Dùng Control[,] để chứa Label

        private Point p1 = Point.Empty;
        private Point p2 = Point.Empty;

        // 🔹 Mảng Emoji cho 10 loại thú khác nhau
        private string[] emojis = {
            "",      // [0]: Ô trống
            "🍎",    // [1]
            "🍌",    // [2]
            "🥝",    // [3]
            "🥭",    // [4]
            "🍇",    // [5]
            "🍓",    // [6]
            "🍉",    // [7]
            "🍊",    // [8]
            "🍋",    // [9]
            "🍒"     // [10]
        };
        private int score = 0;
        private int timeLeft = 60;

        public Form1()
        {
            InitializeComponent();
        }

        // -----------------------------------------------------------
        // 🔹 HÀM SỰ KIỆN CỦA FORM (ĐÃ SỬA)
        // -----------------------------------------------------------
        private void Form1_Load(object sender, EventArgs e)
        {
            lblScore.Text = "Score: 0";
            lblTime.Text = "Time: 60";
            gameTimer.Interval = 1000;
            gameTimer.Tick += gameTimer_Tick;

            // 🔹 CODE MỚI: Khởi tạo Board và Vẽ UI
            CreateBoard();
            DrawBoard();

            gameTimer.Start();
        }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            timeLeft--;
            lblTime.Text = "Time: " + timeLeft.ToString();

            if (timeLeft <= 0)
            {
                gameTimer.Stop();
                // Dùng âm thanh Game Over đã có trong Resources
                System.Media.SoundPlayer overSound = new System.Media.SoundPlayer(Properties.Resources.gameover);
                overSound.Play();
                MessageBox.Show("⏰ Hết giờ rồi! Điểm của bạn: " + score);
            }
        }

        private void AddScore(int points)
        {
            score += points;
            lblScore.Text = "Score: " + score.ToString();
        }

        // -----------------------------------------------------------
        // 🔹 LOGIC KHỞI TẠO GAME
        // -----------------------------------------------------------

        private void CreateBoard()
        {
            List<int> availableItems = new List<int>();
            int totalCells = ROWS * COLS;
            int maxItemValue = emojis.Length - 1;

            // Tính số lượng mỗi loại thú (phải là số chẵn)
            int itemsPerType = (totalCells / 2) / maxItemValue;

            // Tạo danh sách giá trị theo cặp
            for (int i = 1; i <= maxItemValue; i++)
            {
                for (int j = 0; j < itemsPerType; j++)
                {
                    availableItems.Add(i);
                    availableItems.Add(i);
                }
            }

            // Đảo ngẫu nhiên vị trí
            Random rand = new Random();
            availableItems = availableItems.OrderBy(x => rand.Next()).ToList();

            // Điền vào ma trận 2 chiều
            int count = 0;
            for (int i = 0; i < ROWS; i++)
            {
                for (int j = 0; j < COLS; j++)
                {
                    if (count < availableItems.Count)
                    {
                        matrix[i, j] = availableItems[count];
                        count++;
                    }
                }
            }
        }

        private void DrawBoard()
        {
            for (int i = 0; i < ROWS; i++)
            {
                for (int j = 0; j < COLS; j++)
                {
                    Label lbl = new Label();
                    lbl.Size = new Size(ITEM_SIZE, ITEM_SIZE);
                    // +50 để trừ không gian cho Score/Time
                    lbl.Location = new Point(j * ITEM_SIZE + 5, i * ITEM_SIZE + 50);
                    lbl.TextAlign = ContentAlignment.MiddleCenter;
                    lbl.Font = new Font("Segoe UI Emoji", ITEM_SIZE / 2, FontStyle.Bold);
                    lbl.BackColor = Color.LightGray;

                    lbl.Tag = new Point(i, j); // Lưu tọa độ (x, y)
                    lbl.Text = emojis[matrix[i, j]];
                    lbl.Click += Label_Click;

                    this.Controls.Add(lbl);
                    controls[i, j] = lbl;
                }
            }
            // Tự động điều chỉnh kích thước Form
            this.Width = COLS * ITEM_SIZE + 20;
            this.Height = ROWS * ITEM_SIZE + 100;
        }

        // -----------------------------------------------------------
        // 🔹 LOGIC XỬ LÝ CLICK
        // -----------------------------------------------------------

        private void Label_Click(object sender, EventArgs e)
        {
            Label currentLbl = sender as Label;
            Point currentP = (Point)currentLbl.Tag;
            int x = currentP.X;
            int y = currentP.Y;

            if (matrix[x, y] == 0) return; // Không làm gì nếu ô trống

            if (p1.IsEmpty)
            {
                p1 = currentP;
                currentLbl.BorderStyle = BorderStyle.Fixed3D;
            }
            else if (p1.Equals(currentP))
            {
                // Bỏ chọn
                p1 = Point.Empty;
                currentLbl.BorderStyle = BorderStyle.None;
            }
            else
            {
                p2 = currentP;

                // 1. Cùng loại và khác vị trí
                if (matrix[p1.X, p1.Y] == matrix[p2.X, p2.Y])
                {
                    // 2. Kiểm tra nối thú
                    if (Check(p1, p2))
                    {
                        // Nối thành công!
                        AddScore(10);
                        System.Media.SoundPlayer matchSound = new System.Media.SoundPlayer(Properties.Resources.match);
                        matchSound.Play();

                        // Xóa thú trong Logic và UI
                        matrix[p1.X, p1.Y] = 0;
                        matrix[p2.X, p2.Y] = 0;

                        ((Label)controls[p1.X, p1.Y]).Text = emojis[0];
                        ((Label)controls[p2.X, p2.Y]).Text = emojis[0];

                        // Kiểm tra thắng game
                        CheckWinGame();
                    }
                }

                // Reset lựa chọn và un-highlight
                ((Label)controls[p1.X, p1.Y]).BorderStyle = BorderStyle.None;
                p1 = Point.Empty;
                p2 = Point.Empty;
            }
        }

        private void CheckWinGame()
        {
            bool allZero = true;
            for (int i = 0; i < ROWS; i++)
            {
                for (int j = 0; j < COLS; j++)
                {
                    if (matrix[i, j] > 0)
                    {
                        allZero = false;
                        break;
                    }
                }
                if (!allZero) break;
            }

            if (allZero)
            {
                gameTimer.Stop();
                System.Media.SoundPlayer winSound = new System.Media.SoundPlayer(Properties.Resources.win);
                winSound.Play();
                MessageBox.Show($"Chúc mừng! Bạn đã thắng với điểm số: {score}", "Chiến thắng!");
            }
        }

        // -----------------------------------------------------------
        // 🔹 LOGIC PATHFINDING (TÌM ĐƯỜNG NỐI)
        // -----------------------------------------------------------

        // 🔹 Hàm kiểm tra đường thẳng (Line Check)
        private bool CheckLineX(int y1, int y2, int x)
        {
            int min = Math.Min(y1, y2);
            int max = Math.Max(y1, y2);
            for (int y = min + 1; y < max; y++)
            {
                if (matrix[x, y] > 0) return false;
            }
            return true;
        }

        private bool CheckLineY(int x1, int x2, int y)
        {
            int min = Math.Min(x1, x2);
            int max = Math.Max(x1, x2);
            for (int x = min + 1; x < max; x++)
            {
                if (matrix[x, y] > 0) return false;
            }
            return true;
        }

        // 🔹 0 Khúc gấp (Đường thẳng I)
        private bool CheckI(Point p1, Point p2)
        {
            if (p1.X == p2.X) return CheckLineX(p1.Y, p2.Y, p1.X);
            if (p1.Y == p2.Y) return CheckLineY(p1.X, p2.X, p1.Y);
            return false;
        }

        // 🔹 1 Khúc gấp (Chữ L)
        private bool CheckL(Point p1, Point p2)
        {
            // Điểm góc 1: (p1.X, p2.Y)
            if (matrix[p1.X, p2.Y] == 0)
            {
                if (CheckLineX(p1.Y, p2.Y, p1.X) && CheckLineY(p1.X, p2.X, p2.Y))
                {
                    return true;
                }
            }

            // Điểm góc 2: (p2.X, p1.Y)
            if (matrix[p2.X, p1.Y] == 0)
            {
                if (CheckLineY(p1.X, p2.X, p1.Y) && CheckLineX(p1.Y, p2.Y, p2.X))
                {
                    return true;
                }
            }

            return false;
        }

        // 🔹 2 Khúc gấp (Chữ Z - Dùng điểm trung gian 0)
        private bool CheckZ(Point p1, Point p2)
        {
            // Kiểm tra theo chiều ngang
            for (int y = 0; y < COLS; y++)
            {
                Point pZ = new Point(p1.X, y); // Điểm trung gian ngang hàng với p1
                if (matrix[pZ.X, pZ.Y] == 0 && CheckLineX(p1.Y, pZ.Y, p1.X)) // p1 -> pZ (ngang)
                {
                    if (CheckL(pZ, p2) || CheckI(pZ, p2)) // pZ -> p2 (Chữ L hoặc I)
                    {
                        return true;
                    }
                }
            }

            // Kiểm tra theo chiều dọc
            for (int x = 0; x < ROWS; x++)
            {
                Point pZ = new Point(x, p1.Y); // Điểm trung gian dọc hàng với p1
                if (matrix[pZ.X, pZ.Y] == 0 && CheckLineY(p1.X, pZ.X, p1.Y)) // p1 -> pZ (dọc)
                {
                    if (CheckL(pZ, p2) || CheckI(pZ, p2)) // pZ -> p2 (Chữ L hoặc I)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // 🔹 3 Khúc gấp (Chữ U - Mở rộng ra viền)
        private bool CheckU(Point p1, Point p2)
        {
            // Kiểm tra mở rộng qua cột 0 và COLS-1
            for (int y = 0; y < COLS; y += COLS - 1)
            {
                Point pU1 = new Point(p1.X, y);
                Point pU2 = new Point(p2.X, y);

                // Nối p1 -> pU1 (Chữ L/I qua cột y)
                if ((CheckL(p1, pU1) || CheckI(p1, pU1)))
                {
                    // Nối pU1 -> pU2 (Đường thẳng dọc - giữa)
                    if (CheckLineY(pU1.X, pU2.X, pU1.Y))
                    {
                        // Nối pU2 -> p2 (Chữ L/I)
                        if ((CheckL(pU2, p2) || CheckI(pU2, p2)))
                        {
                            return true;
                        }
                    }
                }
            }

            // Kiểm tra mở rộng qua hàng 0 và ROWS-1
            for (int x = 0; x < ROWS; x += ROWS - 1)
            {
                Point pU1 = new Point(x, p1.Y);
                Point pU2 = new Point(x, p2.Y);

                // Nối p1 -> pU1 (Chữ L/I qua hàng x)
                if ((CheckL(p1, pU1) || CheckI(p1, pU1)))
                {
                    // Nối pU1 -> pU2 (Đường thẳng ngang - giữa)
                    if (CheckLineX(pU1.Y, pU2.Y, pU1.X))
                    {
                        // Nối pU2 -> p2 (Chữ L/I)
                        if ((CheckL(pU2, p2) || CheckI(pU2, p2)))
                        {
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        // 🔹 Hàm kiểm tra chính
        public bool Check(Point p1, Point p2)
        {
            if (CheckI(p1, p2)) return true;
            if (CheckL(p1, p2)) return true;
            if (CheckZ(p1, p2)) return true;
            if (CheckU(p1, p2)) return true;
            return false;
        }
    }
}