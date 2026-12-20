namespace SpaceShooter
{
    partial class GameEndform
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
            pbGameOver = new PictureBox();
            lblFinalScore = new Label();
            lblFinalLevel = new Label();
            lblNewHigh = new Label();
            btnRestart = new Button();
            btnMainMenu = new Button();
            ((System.ComponentModel.ISupportInitialize)pbGameOver).BeginInit();
            SuspendLayout();
            // 
            // pbGameOver
            // 
            pbGameOver.Image = Properties.Resources.GameOver;
            pbGameOver.Location = new Point(20, 10);
            pbGameOver.Name = "pbGameOver";
            pbGameOver.Size = new Size(560, 373);
            pbGameOver.SizeMode = PictureBoxSizeMode.Zoom;
            pbGameOver.TabIndex = 0;
            pbGameOver.TabStop = false;
            // 
            // lblFinalScore
            // 
            lblFinalScore.Location = new Point(0, 395);
            lblFinalScore.Name = "lblFinalScore";
            lblFinalScore.Size = new Size(600, 45);
            lblFinalScore.TabIndex = 1;
            lblFinalScore.Text = "label1";
            // 
            // lblFinalLevel
            // 
            lblFinalLevel.Location = new Point(0, 440);
            lblFinalLevel.Name = "lblFinalLevel";
            lblFinalLevel.Size = new Size(600, 35);
            lblFinalLevel.TabIndex = 2;
            lblFinalLevel.Text = "label2";
            // 
            // lblNewHigh
            // 
            lblNewHigh.Location = new Point(0, 478);
            lblNewHigh.Name = "lblNewHigh";
            lblNewHigh.Size = new Size(600, 32);
            lblNewHigh.TabIndex = 3;
            lblNewHigh.Text = "label3";
            // 
            // btnRestart
            // 
            btnRestart.Location = new Point(60, 525);
            btnRestart.Name = "btnRestart";
            btnRestart.Size = new Size(230, 55);
            btnRestart.TabIndex = 4;
            btnRestart.Text = "RESTART";
            btnRestart.UseVisualStyleBackColor = true;
            btnRestart.Click += btnRestart_Click;
            // 
            // btnMainMenu
            // 
            btnMainMenu.Location = new Point(310, 525);
            btnMainMenu.Name = "btnMainMenu";
            btnMainMenu.Size = new Size(230, 55);
            btnMainMenu.TabIndex = 5;
            btnMainMenu.Text = "MAIN MENU";
            btnMainMenu.UseVisualStyleBackColor = true;
            btnMainMenu.Click += btnMainMenu_Click;
            // 
            // GameEndform
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(594, 585);
            Controls.Add(btnMainMenu);
            Controls.Add(btnRestart);
            Controls.Add(lblNewHigh);
            Controls.Add(lblFinalLevel);
            Controls.Add(lblFinalScore);
            Controls.Add(pbGameOver);
            Name = "GameEndform";
            Text = "GameEndform";
            ((System.ComponentModel.ISupportInitialize)pbGameOver).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pbGameOver;
        private Label lblFinalScore;
        private Label lblFinalLevel;
        private Label lblNewHigh;
        private Button btnRestart;
        private Button btnMainMenu;
    }
}