using EZInput;
using System.Drawing.Imaging.Effects;
using Point = System.Drawing.Point;
using System.Media;


namespace SpaceShooter
{
    public partial class GameForm : Form
    {
        // ====== game objects
        PictureBox pbplayership;
        Label scorelbl;
        Label lblInfo;
        List<PictureBox> fireslist = new List<PictureBox>();
        List<PictureBox> enemieslist = new List<PictureBox>();
        List<Effect> effects = new List<Effect>();
        List<Debris> debrislist = new List<Debris>();
        Random rand = new Random();

        Image laseriamge = Properties.Resources.FireImage;

        Image[] enemyimages =
        {
            Properties.Resources.Enemy1,
            Properties.Resources.Enemy2,
            Properties.Resources.Enemy3,
            Properties.Resources.Enemy4
        };

        Image[] muzzleFlashFrames = {
            Properties.Resources.laserBlue08,
            Properties.Resources.laserBlue09
        };

        int[] muzzleFlashSizes = { 30, 42 };

        Image[] enemyExplosionFrames = {
            Properties.Resources.laserRed08,
            Properties.Resources.laserRed09,
            Properties.Resources.laserRed10,
            Properties.Resources.laserRed11,
            Properties.Resources.star3,
            Properties.Resources.star2,
            Properties.Resources.star1
        };
        int[] enemyExplosionSizes = { 40, 60, 80, 90, 70, 50, 30 };

        Image[] playerExplosionFrames = {
            Properties.Resources.laserRed08,
            Properties.Resources.laserRed09,
            Properties.Resources.laserRed10,
            Properties.Resources.laserRed11,
            Properties.Resources.star3,
            Properties.Resources.star2,
            Properties.Resources.star1
        };
        int[] playerExplosionSizes = { 80, 120, 160, 180, 140, 100, 60 };

        Image[] damageFrames = {
            Properties.Resources.PlayerDamage1,
            Properties.Resources.PlayerDamage2,
            Properties.Resources.PlayerDamage3
        };

        SoundPlayer sndShoot;
        SoundPlayer sndExplosion;
        SoundPlayer sndGameOver;

        //- ==== settings
        string difficultyName;
        int score = 0;
        int enemyspeed = 4;
        int enemyspwantime = 40;
        int lastenemyspawntime = 0;
        int firedelay = 8;
        int lastfiretime = 8;
        bool playerdead = false;
        int deadticks = 0;

        string startdifficulty;
        int kills = 0;
        int killstolevelup = 10;
        int highScore = 0;         
        Label lblBanner;                 
        int bannerTicks = 0;


        public GameForm() : this("Easy")
        {

        }
        public GameForm(string difficulty)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            startdifficulty = difficulty;
            applydifficulty(difficulty);
        }

        private void applydifficulty(string difficulty) 
        {
            difficultyName = difficulty;

            if(difficulty == "Easy")
            {
                enemyspeed = 3;
                enemyspwantime = 60;
            }

            else if(difficulty == "Medium")
            {
                enemyspeed = 5;
                enemyspwantime = 40;
            }
            else
            {
                enemyspeed = 8;
                enemyspwantime = 22;
            }
        }

        private void GameForm_Load(object sender, EventArgs e)
        {
            sndShoot = loadSound("shoot.wav");
            sndExplosion = loadSound("explosion.wav");
            sndGameOver = loadSound("gameover.wav");


            createPlayer();
            createScoreLabel();
            timegameloop.Enabled = true;
        }

        // =============setup things
        private void createPlayer()
        {
            Image playerimage = Properties.Resources.PlayerImage;
            pbplayership = new PictureBox();
            pbplayership.Image = playerimage;
            pbplayership.Width = playerimage.Width;
            pbplayership.Height = playerimage.Height;
            pbplayership.BackColor = Color.Transparent;
            pbplayership.Left = (this.ClientSize.Width - pbplayership.Width) / 2;
            pbplayership.Top = this.ClientSize.Height - pbplayership.Height - 20;
            this.Controls.Add(pbplayership);
        }

        private void createScoreLabel()
        {
            scorelbl = new Label();
            scorelbl.AutoSize = true;
            scorelbl.BackColor = Color.Transparent;
            scorelbl.ForeColor = Color.White;
            scorelbl.Font = new Font("Arial", 16, FontStyle.Bold);
            scorelbl.Text = "Score: " + score;
            scorelbl.Left = 10;
            scorelbl.Top = 10;
            this.Controls.Add(scorelbl);

            lblInfo = new Label();
            lblInfo.AutoSize = true;
            lblInfo.BackColor = Color.Transparent;
            lblInfo.ForeColor = Color.Gold;
            lblInfo.Font = new Font("Arial", 12, FontStyle.Bold);
            lblInfo.Left = this.ClientSize.Width - 260;
            lblInfo.Top = 14;
            this.Controls.Add(lblInfo);

            highScore = ScoreManager.GetHighestScore(difficultyName);
            updateInfoLabel();
        }

        private void updateInfoLabel()
        {
            string progress;
            if (difficultyName == "Hard")
            {
                progress = "MAX LEVEL";
            }
            else
            {
                progress = "Kills: " + kills + "/" + killstolevelup;
            }
            lblInfo.Text = "Level: " + difficultyName + "   High: " + highScore + "\n" + progress;
        }

        private void timegameloop_Tick(object sender, EventArgs e)
        {
            if (playerdead)
            {
                playDeathAnimation();
                return;
            }
            moveplayer();
            shootPlayer();
            moveFires();
            spawnEnemy();
            moveEnemies();
            checkCollisions();
            updateEffects();
            updateBanner();
        }
        // ====== player
        private void moveplayer()
        {
            if (Keyboard.IsKeyPressed(Key.RightArrow) && pbplayership.Right + 10 < this.ClientSize.Width)
            {
                pbplayership.Left += 10;
            }

            if (Keyboard.IsKeyPressed(Key.LeftArrow) && pbplayership.Left - 10 > 0)
            {
                pbplayership.Left -= 10;
            }

            if (Keyboard.IsKeyPressed(Key.UpArrow) && pbplayership.Top - 10 > 0)
            {
                pbplayership.Top -= 10;
            }

            if (Keyboard.IsKeyPressed(Key.DownArrow) && pbplayership.Bottom + 10 < this.ClientSize.Height)
            {
                pbplayership.Top += 10;
            }
        }

        private void shootPlayer()
        {
            lastfiretime++;
            if (Keyboard.IsKeyPressed(Key.Space) && lastfiretime >= firedelay)
            {
                Image fireimage = Properties.Resources.FireImage;
                PictureBox fire = createfire(fireimage, pbplayership);
                fireslist.Add(fire);
                this.Controls.Add(fire);
                lastfiretime = 0;

                addEffect(muzzleFlashFrames, muzzleFlashSizes, pbplayership.Left + pbplayership.Width / 2, pbplayership.Top, 5);
                playSound(sndShoot);
            }
        }

        private PictureBox createfire(Image fireimage, PictureBox player)
        {
            PictureBox fire = new PictureBox();
            fire.Image = fireimage;
            fire.Width = fire.Image.Width;
            fire.Height = fire.Image.Height;
            fire.BackColor = Color.Transparent;
            fire.Left = player.Left + (player.Width - fire.Width) / 2;
            fire.Top = player.Top - fire.Height;
            return fire;
        }


        private void moveFires()
        {
            //loop BACKWARDS so removing an item doesn't skip the next one
            for (int i = fireslist.Count - 1; i >= 0; i--)
            {
                fireslist[i].Top -= 20;
                if (fireslist[i].Bottom < 0)
                {
                    removefire(i);
                }
            }
        }

        private void removefire(int index)
        {
            this.Controls.Remove(fireslist[index]);
            fireslist[index].Dispose();
            fireslist.RemoveAt(index);
        }

        // enemies-----------------------------------

        private void spawnEnemy()
        {
            lastenemyspawntime++;
            if (lastenemyspawntime >= enemyspwantime)
            {
                Image enemyimage = enemyimages[rand.Next(0, enemyimages.Length)];
                PictureBox enemy = createEnemy(enemyimage);
                enemieslist.Add(enemy);
                this.Controls.Add(enemy);
                lastenemyspawntime = 0;
            }
        }

        private PictureBox createEnemy(Image enemyimage)
        {
            PictureBox enemy = new PictureBox();
            enemy.Image = enemyimage;
            enemy.SizeMode = PictureBoxSizeMode.StretchImage;
            enemy.Width = 70;
            enemy.Height = 63;
            enemy.BackColor = Color.Transparent;
            enemy.Left = rand.Next(0, this.ClientSize.Width - enemy.Width);
            enemy.Top = -enemy.Height;
            return enemy;
        }

        private void moveEnemies()
        {
            for(int i= enemieslist.Count -1; i>=0; i--)
            {
                enemieslist[i].Top += enemyspeed;
                if (enemieslist[i].Top > this.ClientSize.Height)
                {
                    removeEnemy(i);
                }
            }
        }

        private void removeEnemy(int index)
        {
            this.Controls.Remove(enemieslist[index]);
            enemieslist[index].Dispose();
            enemieslist.RemoveAt(index);
        }


        // ----- collisions

        private void checkCollisions()
        {
            // ======== bullets vs enemy
            for (int i = fireslist.Count - 1; i >= 0; i--)
            {
                for (int j = enemieslist.Count - 1; j >= 0; j--)
                {
                    if (fireslist[i].Bounds.IntersectsWith(enemieslist[j].Bounds))
                    {
                        int cx = enemieslist[j].Left + enemieslist[j].Width / 2;
                        int cy = enemieslist[j].Top + enemieslist[j].Height / 2;
                        addEffect(enemyExplosionFrames, enemyExplosionSizes, cx, cy, 2);
                        playSound(sndExplosion);
                        removefire(i);
                        removeEnemy(j);
                        score += 10;
                        scorelbl.Text = "Score: " + score.ToString();
                        kills = kills + 1;
                        if (kills >= killstolevelup && difficultyName != "Hard")
                        {
                            levelUp();
                        }
                        else
                        {
                            updateInfoLabel();
                        }
                        break;
                    }
                }
            }
            // ===== player vs enemy

            Rectangle playerbox = pbplayership.Bounds;
            playerbox.Inflate(-15, -15);
            for(int i=0; i<enemieslist.Count; i++)
            {
                if(enemieslist[i].Bounds.IntersectsWith(playerbox))
                {
                    destoryPlayer(i);
                    return;
                }
            }
        }

        // ================== Animation
        
        private void destoryPlayer(int enemyindex)
        {
            playerdead = true;
            deadticks = 0;
            int ex = enemieslist[enemyindex].Left + enemieslist[enemyindex].Width / 2;
            int ey = enemieslist[enemyindex].Top + enemieslist[enemyindex].Height / 2;
            addEffect(enemyExplosionFrames, enemyExplosionSizes, ex, ey, 2);
            removeEnemy(enemyindex);
            playSound(sndExplosion);
        }

        private void playDeathAnimation()
        {
            deadticks++;
            if (deadticks <= 12)
            {
                pbplayership.Image = damageFrames[(deadticks - 1) / 4];
            }

            
            if (deadticks == 12)
            {
                int cx = pbplayership.Left + pbplayership.Width / 2;
                int cy = pbplayership.Top + pbplayership.Height / 2;
                pbplayership.Visible = false;

                addEffect(playerExplosionFrames, playerExplosionSizes, cx, cy, 3);

                addDebris(Properties.Resources.wingBlue_0, cx, cy, -7, -5);
                addDebris(Properties.Resources.wingBlue_1, cx, cy, 7, -5);
                addDebris(Properties.Resources.cockpitBlue_1, cx, cy, 0, -9);
                addDebris(Properties.Resources.engine1, cx, cy, -4, 6);
                addDebris(Properties.Resources.gun00, cx, cy, 4, 7);
            }

            updateEffects();
            moveDebris();

            if (deadticks >= 50)           
            {
                showGameOver();
            }
        }

        private void addEffect(Image[] frames, int[] sizes, int centerX, int centerY, int ticksPerFrame)
        {
            PictureBox pb = new PictureBox();
            pb.SizeMode = PictureBoxSizeMode.Zoom;
            pb.BackColor = Color.Transparent;
            pb.Image = frames[0];
            pb.Width = sizes[0];
            pb.Height = sizes[0];
            pb.Left = centerX - sizes[0] / 2;
            pb.Top = centerY - sizes[0] / 2;

            effects.Add(new Effect(pb, frames, sizes, centerX, centerY, ticksPerFrame));
            this.Controls.Add(pb);
            pb.BringToFront();
        }

        private void updateEffects()
        {
            for (int i = effects.Count - 1; i >= 0; i--)
            {
                Effect ef = effects[i];
                ef.tick++;
                int frame = ef.tick / ef.ticksPerFrame;

                if (frame >= ef.frames.Length)
                {
                    this.Controls.Remove(ef.box);
                    ef.box.Dispose();
                    effects.RemoveAt(i);
                }
                else
                {
                    int s = ef.sizes[frame];
                    ef.box.Image = ef.frames[frame];
                    ef.box.Size = new Size(s, s);
                    ef.box.Location = new Point(ef.centerX - s / 2, ef.centerY - s / 2);
                }
            }
        }

        private void addDebris(Image img, int centerX, int centerY, int dx, int dy)
        {
            PictureBox pb = new PictureBox();
            pb.Image = img;
            pb.Width = img.Width;
            pb.Height = img.Height;
            pb.BackColor = Color.Transparent;
            pb.Left = centerX - img.Width / 2;
            pb.Top = centerY - img.Height / 2;

            debrislist.Add(new Debris(pb, dx, dy));
            this.Controls.Add(pb);
            pb.BringToFront();
        }

        private void moveDebris()
        {
            for (int i = debrislist.Count - 1; i >= 0; i--)
            {
                Debris d = debrislist[i];
                d.box.Left = d.box.Left + d.dx;
                d.box.Top = d.box.Top + d.dy;
                d.life++;

                if (d.life > 30)
                {
                    this.Controls.Remove(d.box);
                    d.box.Dispose();
                    debrislist.RemoveAt(i);
                }
            }
        }

        // ================== sounds

        private SoundPlayer loadSound(string fileName)
        {
            string path = Path.Combine(Application.StartupPath, "Sounds", fileName);
            if (File.Exists(path))
            {
                SoundPlayer sp = new SoundPlayer(path);
                sp.Load();
                return sp;
            }
            return null;    
        }



        private void playSound(SoundPlayer sp)
        {
            if (sp != null)
            {
                sp.Play();
            }
        }

        // ======== level up

        private void levelUp()
        {
            kills = 0;
            if (difficultyName == "Easy")
            {
                applydifficulty("Medium");
            }
            else if (difficultyName == "Medium")
            {
                applydifficulty("Hard");
            }
            highScore = ScoreManager.GetHighestScore(difficultyName);
            updateInfoLabel();
            showBanner("LEVEL UP!  " + difficultyName.ToUpper());
        }

        private void showBanner(string text)
        {
            if (lblBanner != null)
            {
                this.Controls.Remove(lblBanner);
                lblBanner.Dispose();
            }

            lblBanner = new Label();
            lblBanner.AutoSize = false;
            lblBanner.Width = this.ClientSize.Width;
            lblBanner.Height = 70;
            lblBanner.Left = 0;
            lblBanner.Top = 200;
            lblBanner.TextAlign = ContentAlignment.MiddleCenter;
            lblBanner.BackColor = Color.Transparent;
            lblBanner.ForeColor = Color.Gold;
            lblBanner.Font = new Font("Arial", 36, FontStyle.Bold);
            lblBanner.Text = text;
            this.Controls.Add(lblBanner);
            lblBanner.BringToFront();
            bannerTicks = 0;
        }

        private void updateBanner()
        {
            if (lblBanner == null)
            {
                return;
            }
            bannerTicks++;
            if (bannerTicks >= 75)
            {
                this.Controls.Remove(lblBanner);
                lblBanner.Dispose();
                lblBanner = null;
            }
        }

        // ======== game over
        private void showGameOver()
        {
            timegameloop.Enabled = false;

            int oldHigh = ScoreManager.GetHighestScore(difficultyName);
            if (score > 0)
            {
                ScoreManager.savescore(difficultyName, score);
            }
            bool isNewHigh = score > oldHigh;

            playSound(sndGameOver);
            GameEndform gameOver = new GameEndform(score, difficultyName, Math.Max(score, oldHigh), isNewHigh);
            DialogResult result = gameOver.ShowDialog(this);

            if (result == DialogResult.Retry)
            {
                resetGame();         
            }
            else
            {
                this.Close();
            }
        }

        private void resetGame()
        {
            this.Controls.Clear();
            fireslist = new List<PictureBox>();
            enemieslist = new List<PictureBox>();
            effects = new List<Effect>();
            debrislist = new List<Debris>();

            applydifficulty(startdifficulty);  
            score = 0;
            kills = 0;
            lblBanner = null;
            bannerTicks = 0;
            lastenemyspawntime = 0;
            lastfiretime = firedelay;
            playerdead = false;
            deadticks = 0;

            createPlayer();
            createScoreLabel();
            timegameloop.Enabled = true;
        }

        // ===== helper class
        public class Effect
        {
            public PictureBox box;
            public Image[] frames;
            public int[] sizes;
            public int centerX;
            public int centerY;
            public int ticksPerFrame;
            public int tick = 0;

            public Effect(PictureBox box, Image[] frames, int[] sizes, int centerX, int centerY, int ticksPerFrame)
            {
                this.box = box;
                this.frames = frames;
                this.sizes = sizes;
                this.centerX = centerX;
                this.centerY = centerY;
                this.ticksPerFrame = ticksPerFrame;
            }
        }

       
        public class Debris
        {
            public PictureBox box;
            public int dx;
            public int dy;
            public int life = 0;

            public Debris(PictureBox box, int dx, int dy)
            {
                this.box = box;
                this.dx = dx;
                this.dy = dy;
            }
        }
    }
}

