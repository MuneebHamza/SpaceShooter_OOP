using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SpaceShooter
{
    public partial class GameEndform : Form
    {
        public GameEndform(int score, string difficulty, int highscore, bool isnewHigh)
        {
            InitializeComponent();
            this.BackColor = Color.FromArgb(5, 10, 25);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "GAME OVER";

            styleLabel(lblFinalScore, 26, Color.White);
            styleLabel(lblFinalLevel, 16, Color.FromArgb(0, 200, 255));
            styleLabel(lblNewHigh, 14, Color.Gold);

            lblFinalScore.Text = "FINAL SCORE: " + score;
            lblFinalLevel.Text = "DIFFICULTY: " + difficulty.ToUpper();
            if (isnewHigh)
            {
                lblNewHigh.Text = "NEW HIGH SCORE!";
            }
            else
            {
                lblNewHigh.Text = "High score (" + difficulty + "): " + highscore;
            }

            styleButton(btnRestart, Color.FromArgb(0, 230, 120));
            styleButton(btnMainMenu, Color.FromArgb(0, 170, 255));
        }

        private void styleLabel(Label l, int size, Color color)
        {
            l.AutoSize = false;
            l.BackColor = Color.Transparent;
            l.ForeColor = color;
            l.TextAlign = ContentAlignment.MiddleCenter;
            l.Font = new Font("Segoe UI", size, FontStyle.Bold);
        }

        private void styleButton(Button b, Color accent)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.BackColor = Color.FromArgb(10, 18, 40);
            b.ForeColor = Color.White;
            b.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            b.Cursor = Cursors.Hand;
            b.FlatAppearance.BorderSize = 2;
            b.FlatAppearance.BorderColor = accent;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(accent.R / 3 + 10, accent.G / 3 + 10, accent.B / 3 + 10);
            b.FlatAppearance.MouseDownBackColor = Color.FromArgb(accent.R / 2, accent.G / 2, accent.B / 2);
            b.TabStop = false;
        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Retry;
        }

        private void btnMainMenu_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}
