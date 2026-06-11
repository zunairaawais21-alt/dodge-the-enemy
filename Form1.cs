using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DodgeTheEnemy.Game;

namespace DodgeTheEnemy
{
    public partial class Form1 : Form
    {
        private DodgeTheEnemyGame game;
        private int lastShownScore = -1;
        private bool gameOverFormOpened = false;

        public Form1()
        {
            InitializeComponent();

            this.SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true
            );

            this.DoubleBuffered = true;
            this.UpdateStyles();

            GameLoop.Interval = 16;

            game = new DodgeTheEnemyGame(this);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // Background is drawn by the game engine.
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            game.Start();
            GameLoop.Start();
        }

        private void GameLoop_Tick(object sender, EventArgs e)
        {
            game.UpdateEngine();

            if (game.Score.Value != lastShownScore)
            {
                lastShownScore = game.Score.Value;
                this.Text = $"Dodge the Enemy | Score: {lastShownScore}";
            }

            if (game.IsGameOver && !gameOverFormOpened)
            {
                ShowGameOverForm();
            }
        }

        private void ShowGameOverForm()
        {
            gameOverFormOpened = true;
            GameLoop.Stop();

            GameOverForm gameOverForm = new GameOverForm(Properties.Resources.game_over_background, game.FinalScore);
            gameOverForm.FormClosed += (s, e) => this.Close();

            this.Hide();
            gameOverForm.Show();
        }
    }

    public class GameOverForm : Form
    {
        private readonly int finalScore;

        public GameOverForm(Image gameOverBackground, int finalScore)
        {
            this.finalScore = finalScore;
            this.Text = "Game Over - Press R to Restart";
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackgroundImage = gameOverBackground;
            this.BackgroundImageLayout = ImageLayout.Stretch;
            this.DoubleBuffered = true;
            this.KeyPreview = true;

            this.KeyDown += GameOverForm_KeyDown;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            using (Font scoreFont = new Font("Segoe UI", 34, FontStyle.Bold))
            using (Font restartFont = new Font("Segoe UI", 24, FontStyle.Bold))
            using (SolidBrush textBrush = new SolidBrush(Color.White))
            using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(180, 0, 0, 0)))
            {
                DrawCenteredText(e.Graphics, $"Score: {finalScore}", scoreFont, textBrush, shadowBrush, ClientSize.Height / 2 + 80);
                DrawCenteredText(e.Graphics, "Press R to Restart", restartFont, textBrush, shadowBrush, ClientSize.Height / 2 + 140);
            }
        }

        private void DrawCenteredText(Graphics graphics, string text, Font font, Brush textBrush, Brush shadowBrush, int y)
        {
            SizeF textSize = graphics.MeasureString(text, font);
            float x = (ClientSize.Width - textSize.Width) / 2;

            graphics.DrawString(text, font, shadowBrush, x + 3, y + 3);
            graphics.DrawString(text, font, textBrush, x, y);
        }

        private void GameOverForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.R)
            {
                Application.Restart();
            }
        }
    }
}
