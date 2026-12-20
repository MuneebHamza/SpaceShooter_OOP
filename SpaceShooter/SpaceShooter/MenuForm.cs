using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SpaceShooter
{
    public partial class MenuForm : Form
    {
        public MenuForm()
        {
            InitializeComponent();
            showpanel(mainpnl);
        }

        private void showpanel(Panel p)
        {
            mainpnl.Visible = false;
            Difficultypnl.Visible = false;
            Infopnl.Visible = false;
            p.Visible = true;
        }

        private void btnDiffBack_Click(object sender, EventArgs e)
        {
            showpanel(mainpnl);
        }

        private void btnEasy_Click(object sender, EventArgs e)
        {
            startGame("Easy");
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnHard_Click(object sender, EventArgs e)
        {
            startGame("Hard");
        }

        private void btnInfoBack_Click(object sender, EventArgs e)
        {
            showpanel(mainpnl);
        }

        private void btnInstructions_Click(object sender, EventArgs e)
        {
            lblInfoTitle.Text = "INSTRUCTIONS";
            lblInfoText.Font = new Font("Arial", 16);
            lblInfoText.Text = "Arrow Keys  -  move your spaceship\n" +
                "SPACE  -  fire lasers\n\n" +
                "Shoot enemy ships to score 10 points each.\n" +
                "If an enemy touches your ship, it is destroyed!\n\n" +
                "Easy: slow enemies, few of them.\n" +
                "Medium: faster, more often.\n" +
                "Hard: fast and frequent. Good luck!";
            showpanel(Infopnl);
        }

        private void btnMedium_Click(object sender, EventArgs e)
        {
            startGame("Medium");
        }

        private void btnScoreboard_Click(object sender, EventArgs e)
        {
            lblInfoTitle.Text = "HIGH SCORES";
            lblInfoText.Font = new Font("Consolas", 16);

            List<ScoreEntry> scores = ScoreManager.LoadScores();
            string text = "";
            if (scores.Count == 0)
            {
                text = "No scores yet. Play a game!";
            }
            for (int i = 0; i < scores.Count && i < 10; i++)
            {
                text = text + (i + 1).ToString().PadRight(4)
                            + scores[i].score.ToString().PadRight(7)
                            + scores[i].difficulty.PadRight(9)
                            + scores[i].date + "\n";
            }
            lblInfoText.Text = text;
            showpanel(Infopnl);
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            showpanel(Difficultypnl);
        }

        private void startGame(string difficulty)
        {
            this.Hide();
            GameForm gameForm = new GameForm(difficulty);
            gameForm.ShowDialog();
            this.Show();
            showpanel(mainpnl);
        }
    }
}
