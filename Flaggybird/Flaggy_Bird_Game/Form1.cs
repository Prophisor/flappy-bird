using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;
using System.IO;

namespace Flaggy_Bird_Game
{
    public partial class Form1 : Form
    {
        private SoundPlayer flapPlayer;
        private SoundPlayer pointPlayer;
        private SoundPlayer gameoverPlayer;
        public Form1()
        {


            InitializeComponent();
            // smoother rendering
            this.DoubleBuffered = true;

            // load persisted highscore
            highscore = Properties.Settings.Default.Highscore;
            // prepare sound players from likely Resources folders (if WAV files exist)
            try
            {
                string[] tryDirs = new string[] {
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources"),
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "Resources"),
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Resources"),
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "Resources"),
                    Path.Combine(Directory.GetCurrentDirectory(), "Resources")
                };

                string flapPath = null, pointPath = null, gameoverPath = null;
                foreach (var dir in tryDirs)
                {
                    try
                    {
                        var d = Path.GetFullPath(dir);
                        var f = Path.Combine(d, "flap.wav");
                        var p = Path.Combine(d, "point.wav");
                        var g = Path.Combine(d, "gameover.wav");
                        if (flapPath == null && File.Exists(f)) flapPath = f;
                        if (pointPath == null && File.Exists(p)) pointPath = p;
                        if (gameoverPath == null && File.Exists(g)) gameoverPath = g;
                    }
                    catch { }
                }

                if (flapPath != null) flapPlayer = new SoundPlayer(flapPath);
                if (pointPath != null) pointPlayer = new SoundPlayer(pointPath);
                if (gameoverPath != null) gameoverPlayer = new SoundPlayer(gameoverPath);

                // Try to load players to validate files
                try { flapPlayer?.Load(); } catch { flapPlayer = null; }
                try { pointPlayer?.Load(); } catch { pointPlayer = null; }
                try { gameoverPlayer?.Load(); } catch { gameoverPlayer = null; }
            }
            catch { flapPlayer = pointPlayer = gameoverPlayer = null; }

            UpdateScoreText();
        }
        int pipeSpeed = 8; // sppd in left direction
        int birdSpeed = 14; // down and up 
        int score = 0;
        int highscore = 0;
        private void pipeTop_Click(object sender, EventArgs e)
        {

        }

        private void GameTimerEvent(object sender, EventArgs e)
        {
            GameTimer();
        }

        private void GameTimer()
        {
            flaggyBird.Top += birdSpeed;
            pipeButtom.Left -= pipeSpeed;
            pipeTop.Left -= pipeSpeed;
            UpdateScoreText();
            if (gameTime.Enabled == true)
            {
                button1.Enabled = false;
            }
            if (pipeButtom.Left < -150)
            {
                pipeButtom.Left = 800;
                score++;
                if (pointPlayer != null) {
                    try { pointPlayer.Play(); } catch { SystemSounds.Asterisk.Play(); }
                } else { SystemSounds.Asterisk.Play(); }
            }
            if (pipeTop.Left < -150)
            {
                pipeTop.Left = 900;
                score++;
                if (pointPlayer != null) {
                    try { pointPlayer.Play(); } catch { SystemSounds.Asterisk.Play(); }
                } else { SystemSounds.Asterisk.Play(); }
            }
            if (flaggyBird.Bounds.IntersectsWith(pipeButtom.Bounds) ||
                flaggyBird.Bounds.IntersectsWith(pipeTop.Bounds) ||
                flaggyBird.Bounds.IntersectsWith(ground.Bounds) ||
                flaggyBird.Top < -25)
            {
                endGame();
            }
            if (score == 10)
            {
                pipeSpeed = 10;
            }
            if (score == 20)
            {
                pipeSpeed = 13;
            }
            if (score == 30)
            {
                pipeSpeed = 15;
            }
            if (score == 60)
            {
                pipeSpeed = 17;
            }
        }

        private void gamekeyisdown(object sender, KeyEventArgs e)
        {
            GameKeyisdown(e);
        }

        private void GameKeyisdown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                birdSpeed = -15;
                // flap sound
                if (flapPlayer != null) {
                    try { flapPlayer.Play(); } catch { SystemSounds.Beep.Play(); }
                } else { SystemSounds.Beep.Play(); }
            }
        }

        private void gamekeyisup(object sender, KeyEventArgs e)
        {
            GameKeyisup(e);
        }

        private void GameKeyisup(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                birdSpeed = +15;
            }
        }

        private void flaggyBird_Click(object sender, EventArgs e)
        {


        }
        private void endGame()
        {
            gameTime.Stop();
            scoreText.BackColor = Color.CadetBlue;
            // persist highscore
            if (score > highscore)
            {
                highscore = score;
                Properties.Settings.Default.Highscore = highscore;
                Properties.Settings.Default.Save();
            }
            UpdateScoreText();
            scoreText.Text += "  Game over!!";

            // game over sound
            if (gameoverPlayer != null) {
                try { gameoverPlayer.Play(); } catch { SystemSounds.Hand.Play(); }
            } else { SystemSounds.Hand.Play(); }
            if (gameTime.Enabled == false)
            {
                button1.Enabled = true;
            }
        }

        private void scoreText_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            gameTime.Enabled = true;
            flaggyBird.Top = birdSpeed;
           pipeButtom.Left = 950;
            pipeTop.Left = 500;
            score = 0;
            scoreText.BackColor = Color.Transparent;
            UpdateScoreText();
        }

        private void UpdateScoreText()
        {
            int loaded = 0;
            if (flapPlayer != null) loaded++;
            if (pointPlayer != null) loaded++;
            if (gameoverPlayer != null) loaded++;
            scoreText.Text = $"Score: {score}  Highscore: {highscore}";
        }

        private void pipeButtom_Click(object sender, EventArgs e)
        {

        }
    }
}
