namespace SpaceShooter
{
    partial class MenuForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            mainpnl = new Panel();
            Difficultypnl = new Panel();
            Infopnl = new Panel();
            lblTitle = new Label();
            btnStart = new Button();
            btnInstructions = new Button();
            btnScoreboard = new Button();
            btnExit = new Button();
            lblDiffTitle = new Label();
            btnEasy = new Button();
            btnMedium = new Button();
            btnHard = new Button();
            btnDiffBack = new Button();
            lblInfoTitle = new Label();
            lblInfoText = new Label();
            btnInfoBack = new Button();
            mainpnl.SuspendLayout();
            Difficultypnl.SuspendLayout();
            Infopnl.SuspendLayout();
            SuspendLayout();
            // 
            // mainpnl
            // 
            mainpnl.BackColor = Color.Transparent;
            mainpnl.Controls.Add(btnExit);
            mainpnl.Controls.Add(btnInstructions);
            mainpnl.Controls.Add(lblTitle);
            mainpnl.Controls.Add(btnStart);
            mainpnl.Controls.Add(btnScoreboard);
            mainpnl.Location = new Point(0, 0);
            mainpnl.Name = "mainpnl";
            mainpnl.Size = new Size(800, 600);
            mainpnl.TabIndex = 0;
            // 
            // Difficultypnl
            // 
            Difficultypnl.BackColor = Color.Transparent;
            Difficultypnl.Controls.Add(btnDiffBack);
            Difficultypnl.Controls.Add(btnHard);
            Difficultypnl.Controls.Add(btnMedium);
            Difficultypnl.Controls.Add(btnEasy);
            Difficultypnl.Controls.Add(lblDiffTitle);
            Difficultypnl.Location = new Point(0, 0);
            Difficultypnl.Name = "Difficultypnl";
            Difficultypnl.Size = new Size(800, 600);
            Difficultypnl.TabIndex = 1;
            // 
            // Infopnl
            // 
            Infopnl.BackColor = Color.Transparent;
            Infopnl.Controls.Add(btnInfoBack);
            Infopnl.Controls.Add(lblInfoText);
            Infopnl.Controls.Add(lblInfoTitle);
            Infopnl.Location = new Point(0, 0);
            Infopnl.Name = "Infopnl";
            Infopnl.Size = new Size(800, 600);
            Infopnl.TabIndex = 2;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Arial", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Cyan;
            lblTitle.Location = new Point(0, 60);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(800, 80);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "SPACE SHOOTER";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnStart
            // 
            btnStart.BackColor = Color.SeaGreen;
            btnStart.Cursor = Cursors.Hand;
            btnStart.FlatAppearance.BorderColor = Color.White;
            btnStart.FlatStyle = FlatStyle.Flat;
            btnStart.Font = new Font("Arial", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnStart.ForeColor = Color.White;
            btnStart.Location = new Point(260, 200);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(280, 50);
            btnStart.TabIndex = 1;
            btnStart.Text = "START GAME";
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Click += btnStart_Click;
            // 
            // btnInstructions
            // 
            btnInstructions.BackColor = Color.SteelBlue;
            btnInstructions.Cursor = Cursors.Hand;
            btnInstructions.FlatAppearance.BorderColor = Color.White;
            btnInstructions.FlatStyle = FlatStyle.Flat;
            btnInstructions.Font = new Font("Arial", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnInstructions.ForeColor = Color.White;
            btnInstructions.Location = new Point(260, 270);
            btnInstructions.Name = "btnInstructions";
            btnInstructions.Size = new Size(280, 50);
            btnInstructions.TabIndex = 2;
            btnInstructions.Text = "INSTRUCTIONS";
            btnInstructions.UseVisualStyleBackColor = false;
            btnInstructions.Click += btnInstructions_Click;
            // 
            // btnScoreboard
            // 
            btnScoreboard.BackColor = Color.DarkOrange;
            btnScoreboard.Cursor = Cursors.Hand;
            btnScoreboard.FlatAppearance.BorderColor = Color.White;
            btnScoreboard.FlatStyle = FlatStyle.Flat;
            btnScoreboard.Font = new Font("Arial", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnScoreboard.ForeColor = Color.White;
            btnScoreboard.Location = new Point(260, 340);
            btnScoreboard.Name = "btnScoreboard";
            btnScoreboard.Size = new Size(280, 50);
            btnScoreboard.TabIndex = 3;
            btnScoreboard.Text = "SCOREBOARD";
            btnScoreboard.UseVisualStyleBackColor = false;
            btnScoreboard.Click += btnScoreboard_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.Firebrick;
            btnExit.Cursor = Cursors.Hand;
            btnExit.FlatAppearance.BorderColor = Color.White;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Arial", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExit.ForeColor = Color.White;
            btnExit.Location = new Point(260, 410);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(280, 50);
            btnExit.TabIndex = 4;
            btnExit.Text = "\tEXIT";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // lblDiffTitle
            // 
            lblDiffTitle.Font = new Font("Arial", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDiffTitle.ForeColor = Color.Cyan;
            lblDiffTitle.Location = new Point(0, 80);
            lblDiffTitle.Name = "lblDiffTitle";
            lblDiffTitle.Size = new Size(800, 80);
            lblDiffTitle.TabIndex = 0;
            lblDiffTitle.Text = "\tSELECT DIFFICULTY";
            lblDiffTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnEasy
            // 
            btnEasy.BackColor = Color.SeaGreen;
            btnEasy.Cursor = Cursors.Hand;
            btnEasy.FlatAppearance.BorderColor = Color.White;
            btnEasy.FlatStyle = FlatStyle.Flat;
            btnEasy.Font = new Font("Arial", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEasy.ForeColor = Color.White;
            btnEasy.Location = new Point(240, 200);
            btnEasy.Name = "btnEasy";
            btnEasy.Size = new Size(280, 50);
            btnEasy.TabIndex = 1;
            btnEasy.Text = " EASY";
            btnEasy.UseVisualStyleBackColor = false;
            btnEasy.Click += btnEasy_Click;
            // 
            // btnMedium
            // 
            btnMedium.BackColor = Color.DarkOrange;
            btnMedium.Cursor = Cursors.Hand;
            btnMedium.FlatAppearance.BorderColor = Color.White;
            btnMedium.FlatStyle = FlatStyle.Flat;
            btnMedium.Font = new Font("Arial", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMedium.ForeColor = Color.White;
            btnMedium.Location = new Point(240, 270);
            btnMedium.Name = "btnMedium";
            btnMedium.Size = new Size(280, 50);
            btnMedium.TabIndex = 2;
            btnMedium.Text = "Medium";
            btnMedium.UseVisualStyleBackColor = false;
            btnMedium.Click += btnMedium_Click;
            // 
            // btnHard
            // 
            btnHard.BackColor = Color.Firebrick;
            btnHard.Cursor = Cursors.Hand;
            btnHard.FlatAppearance.BorderColor = Color.White;
            btnHard.FlatStyle = FlatStyle.Flat;
            btnHard.Font = new Font("Arial", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHard.ForeColor = Color.White;
            btnHard.Location = new Point(240, 340);
            btnHard.Name = "btnHard";
            btnHard.Size = new Size(280, 50);
            btnHard.TabIndex = 3;
            btnHard.Text = "Hard";
            btnHard.UseVisualStyleBackColor = false;
            btnHard.Click += btnHard_Click;
            // 
            // btnDiffBack
            // 
            btnDiffBack.BackColor = Color.Gray;
            btnDiffBack.Cursor = Cursors.Hand;
            btnDiffBack.FlatAppearance.BorderColor = Color.White;
            btnDiffBack.FlatStyle = FlatStyle.Flat;
            btnDiffBack.Font = new Font("Arial", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDiffBack.ForeColor = Color.White;
            btnDiffBack.Location = new Point(240, 410);
            btnDiffBack.Name = "btnDiffBack";
            btnDiffBack.Size = new Size(280, 50);
            btnDiffBack.TabIndex = 4;
            btnDiffBack.Text = "Back";
            btnDiffBack.UseVisualStyleBackColor = false;
            btnDiffBack.Click += btnDiffBack_Click;
            // 
            // lblInfoTitle
            // 
            lblInfoTitle.Font = new Font("Arial", 33.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInfoTitle.ForeColor = Color.Cyan;
            lblInfoTitle.Location = new Point(0, 70);
            lblInfoTitle.Name = "lblInfoTitle";
            lblInfoTitle.Size = new Size(800, 80);
            lblInfoTitle.TabIndex = 1;
            lblInfoTitle.Text = "label1";
            lblInfoTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblInfoText
            // 
            lblInfoText.Font = new Font("Arial Narrow", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblInfoText.ForeColor = Color.White;
            lblInfoText.Location = new Point(120, 150);
            lblInfoText.Name = "lblInfoText";
            lblInfoText.Size = new Size(560, 330);
            lblInfoText.TabIndex = 2;
            lblInfoText.Text = "label1";
            lblInfoText.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnInfoBack
            // 
            btnInfoBack.BackColor = Color.Gray;
            btnInfoBack.Cursor = Cursors.Hand;
            btnInfoBack.FlatAppearance.BorderColor = Color.White;
            btnInfoBack.FlatStyle = FlatStyle.Flat;
            btnInfoBack.Font = new Font("Arial", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnInfoBack.ForeColor = Color.White;
            btnInfoBack.Location = new Point(260, 500);
            btnInfoBack.Name = "btnInfoBack";
            btnInfoBack.Size = new Size(280, 50);
            btnInfoBack.TabIndex = 3;
            btnInfoBack.Text = "BACK";
            btnInfoBack.UseVisualStyleBackColor = false;
            btnInfoBack.Click += btnInfoBack_Click;
            // 
            // MenuForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.background;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(784, 561);
            Controls.Add(Infopnl);
            Controls.Add(Difficultypnl);
            Controls.Add(mainpnl);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MenuForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SpaceShooter";
            mainpnl.ResumeLayout(false);
            Difficultypnl.ResumeLayout(false);
            Infopnl.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel mainpnl;
        private Panel Difficultypnl;
        private Panel Infopnl;
        private Label lblTitle;
        private Button btnStart;
        private Button btnExit;
        private Button btnScoreboard;
        private Button btnInstructions;
        private Label lblDiffTitle;
        private Button btnDiffBack;
        private Button btnHard;
        private Button btnMedium;
        private Button btnEasy;
        private Label lblInfoTitle;
        private Label lblInfoText;
        private Button btnInfoBack;
    }
}