using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using EZInput;

namespace SimpleSpaceShooter
{
    public partial class Form1 : Form
    {
        List<PictureBox> bullets = new List<PictureBox>();
        List<PictureBox> enemies = new List<PictureBox>();
        Random random = new Random();
        int score = 0;
        int lives = 3;
        int level = 1;
        int killed = 0;
        int count = 0;
        bool firing = false;
        string state = "start";

        public Form1()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (state != "playing")
            {
                return;
            }

            count++;

            if (Keyboard.IsKeyPressed(Key.LeftArrow))
            {
                if (player.Left > 0)
                {
                    player.Left -= 10;
                }
            }
            if (Keyboard.IsKeyPressed(Key.RightArrow))
            {
                if (player.Left + player.Width < ClientSize.Width)
                {
                    player.Left += 10;
                }
            }
            if (Keyboard.IsKeyPressed(Key.UpArrow))
            {
                if (player.Top > 40)
                {
                    player.Top -= 10;
                }
            }
            if (Keyboard.IsKeyPressed(Key.DownArrow))
            {
                if (player.Top + player.Height < ClientSize.Height)
                {
                    player.Top += 10;
                }
            }

            if (firing == true && count % 4 == 0)
            {
                MakeBullet();
            }

            if (level == 1 && count % 16 == 0)
            {
                MakeEnemy();
            }
            if (level == 2 && count % 12 == 0)
            {
                MakeEnemy();
            }

            MoveBullets();
            MoveEnemies();
            if (state == "playing")
            {
                CheckCollision();
            }
        }

        private void MakeBullet()
        {
            PictureBox bullet = new PictureBox();
            bullet.Image = Properties.Resources.laser;
            bullet.SizeMode = PictureBoxSizeMode.StretchImage;
            bullet.BackColor = Color.Transparent;
            bullet.Size = new Size(10, 30);
            bullet.Left = player.Left + player.Width / 2 - 5;
            bullet.Top = player.Top - 30;
            Controls.Add(bullet);
            bullets.Add(bullet);
        }

        private void MakeEnemy()
        {
            PictureBox enemy = new PictureBox();
            if (level == 1)
            {
                enemy.Image = Properties.Resources.enemy_red;
                enemy.Tag = random.Next(3, 6);
            }
            else
            {
                enemy.Image = Properties.Resources.enemy_blue;
                enemy.Tag = random.Next(4, 8);
            }
            enemy.SizeMode = PictureBoxSizeMode.StretchImage;
            enemy.BackColor = Color.Transparent;
            enemy.Size = new Size(60, 55);
            enemy.Left = random.Next(20, ClientSize.Width - 80);
            enemy.Top = -60;
            Controls.Add(enemy);
            enemies.Add(enemy);
        }

        private void MoveBullets()
        {
            for (int i = bullets.Count - 1; i >= 0; i--)
            {
                bullets[i].Top -= 15;
                if (bullets[i].Top + bullets[i].Height < 0)
                {
                    Controls.Remove(bullets[i]);
                    bullets[i].Dispose();
                    bullets.RemoveAt(i);
                }
            }
        }

        private void MoveEnemies()
        {
            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                int speed = (int)enemies[i].Tag;
                enemies[i].Top += speed;

                if (enemies[i].Bounds.IntersectsWith(player.Bounds))
                {
                    Controls.Remove(enemies[i]);
                    enemies[i].Dispose();
                    enemies.RemoveAt(i);
                    lives--;
                    ShowScore();
                    if (lives <= 0)
                    {
                        GameOver();
                        return;
                    }
                }
                else if (enemies[i].Top > ClientSize.Height)
                {
                    Controls.Remove(enemies[i]);
                    enemies[i].Dispose();
                    enemies.RemoveAt(i);
                    lives--;
                    ShowScore();
                    if (lives <= 0)
                    {
                        GameOver();
                        return;
                    }
                }
            }
        }

        private void CheckCollision()
        {
            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                for (int j = bullets.Count - 1; j >= 0; j--)
                {
                    if (enemies[i].Bounds.IntersectsWith(bullets[j].Bounds))
                    {
                        Controls.Remove(enemies[i]);
                        enemies[i].Dispose();
                        enemies.RemoveAt(i);
                        Controls.Remove(bullets[j]);
                        bullets[j].Dispose();
                        bullets.RemoveAt(j);
                        score += 10;
                        killed++;
                        ShowScore();
                        break;
                    }
                }
            }

            if (level == 1 && killed >= 10)
            {
                state = "levelcomplete";
                ClearObjects();
                lblMessage.Text = "Level 1 Complete" + Environment.NewLine + "Press Enter to play Level 2";
                lblMessage.Visible = true;
            }
            else if (level == 2 && killed >= 15)
            {
                state = "win";
                ClearObjects();
                lblMessage.Text = "You Saved The Earth" + Environment.NewLine + "Press Enter to play again";
                lblMessage.Visible = true;
            }
        }

        private void StartGame()
        {
            score = 0;
            lives = 3;
            level = 1;
            StartLevel();
        }

        private void StartLevel()
        {
            killed = 0;
            count = 0;
            ClearObjects();
            player.Left = ClientSize.Width / 2 - player.Width / 2;
            player.Top = ClientSize.Height - player.Height - 20;
            player.Visible = true;
            lblMessage.Visible = false;
            state = "playing";
            ShowScore();
        }

        private void GameOver()
        {
            state = "gameover";
            ClearObjects();
            lblMessage.Text = "Game Over" + Environment.NewLine + "Press Enter to try again";
            lblMessage.Visible = true;
        }

        private void ClearObjects()
        {
            for (int i = 0; i < bullets.Count; i++)
            {
                Controls.Remove(bullets[i]);
                bullets[i].Dispose();
            }
            bullets.Clear();

            for (int i = 0; i < enemies.Count; i++)
            {
                Controls.Remove(enemies[i]);
                enemies[i].Dispose();
            }
            enemies.Clear();
        }

        private void ShowScore()
        {
            lblScore.Text = "Score: " + score;
            lblLives.Text = "Lives: " + lives;
            lblLevel.Text = "Level: " + level;
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                firing = true;
            }
            if (e.KeyCode == Keys.Enter && state != "playing")
            {
                if (state == "levelcomplete")
                {
                    level = 2;
                    StartLevel();
                }
                else
                {
                    StartGame();
                }
            }
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                firing = false;
            }
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (state != "playing")
            {
                if (state == "levelcomplete")
                {
                    level = 2;
                    StartLevel();
                }
                else
                {
                    StartGame();
                }
            }
        }
    }
}
