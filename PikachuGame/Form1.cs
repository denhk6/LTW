using System;
using System.Windows.Forms;

namespace PikachuGame
{
    public partial class Form1 : Form
    {
        private int score = 0;
        private int timeLeft = 60;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lblScore.Text = "Score: 0";
            lblTime.Text = "Time: 60";
            gameTimer.Interval = 1000;
            gameTimer.Tick += gameTimer_Tick;
            gameTimer.Start();
        }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            timeLeft--;
            lblTime.Text = "Time: " + timeLeft.ToString();

            if (timeLeft <= 0)
            {
                gameTimer.Stop();
                MessageBox.Show("⏰ Hết giờ rồi! Điểm của bạn: " + score);
            }
        }

        // Ví dụ khi người chơi ghi điểm
        private void AddScore(int points)
        {
            score += points;
            lblScore.Text = "Score: " + score.ToString();
        }
    }
}
