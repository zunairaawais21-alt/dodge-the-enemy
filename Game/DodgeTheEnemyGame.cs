using DodgeTheEnemy.Game.Components;
using DodgeTheEnemy.Game.GameObjects;
using EZInput;
using DodgeTheEnemy.Framework.Collision;
using DodgeTheEnemy.Framework.Components;
using DodgeTheEnemy.Framework.Core;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace DodgeTheEnemy.Game
{
    public class DodgeTheEnemyGame : Framework.Core.Game
    {
        private const int DodgePoints = 10;
        private const int HitScorePenalty = -20;
        private const int HitDamage = 20;

        private Player player;
        public ScoreComponent Score { get; private set; }

        public bool IsGameOver { get; private set; } = false;
        public int FinalScore { get; private set; } = 0;

        private Random random = new Random();
        private int enemySpawnTimer = 0;
        private int spawnInterval = 30;

        private string scoreMessage = "";
        private int scoreMessageTimer = 0;
        private Color scoreMessageColor = Color.White;

        public DodgeTheEnemyGame(Form canvas) : base(canvas, Properties.Resources.background_color_hills)
        {
            Score = new ScoreComponent();
        }

        protected override void SetupScene()
        {
            int startX = (Canvas.ClientSize.Width / 2) - 30;
            int startY = Canvas.ClientSize.Height - 100;

            player = new Player(Properties.Resources.character_yellow_duck, new Coordinate(startX, startY), Canvas);
            AddGameObject(player);
        }

        protected override void RegisterCollisionRules()
        {
            CollisionDetector.AddRule("Player", "Enemy", (p, e) =>
            {
                if (IsGameOver)
                {
                    return;
                }

                Player playerObj = (Player)p;

                playerObj.Health.TakeDamage(HitDamage);
                Score.AddScore(HitScorePenalty);
                ShowScoreMessage("-20 score, -20 health: enemy hit!", Color.FromArgb(220, 40, 40));

                e.Destroy();

                if (playerObj.Health.IsDead())
                {
                    playerObj.Destroy();
                    FinalScore = Score.Value;
                    IsGameOver = true;
                }
            });
        }

        protected override void HandleInput()
        {
            if (IsGameOver)
            {
                return;
            }

            player.Movement.Dir = Direction.None;

            if (Keyboard.IsKeyPressed(Key.LeftArrow))
            {
                player.Movement.Dir = Direction.Left;
            }

            if (Keyboard.IsKeyPressed(Key.RightArrow))
            {
                player.Movement.Dir = Direction.Right;
            }
            if(Keyboard.IsKeyPressed(Key.UpArrow))
            {
                player.Movement.Dir = Direction.Up;
            }
            if(Keyboard.IsKeyPressed(Key.DownArrow))
            {
                player.Movement.Dir = Direction.Down;
            }
        }

        public override void OnUpdate()
        {
            if (IsGameOver)
            {
                return;
            }

            enemySpawnTimer++;

            if (enemySpawnTimer >= spawnInterval)
            {
                enemySpawnTimer = 0;
                SpawnEnemyRandomly();
            }

            AddScoreForDodgedEnemies();

            if (scoreMessageTimer > 0)
            {
                scoreMessageTimer--;
            }
        }

        private void SpawnEnemyRandomly()
        {
            int maxLeft = Canvas.ClientSize.Width - 60;
            int randomX = random.Next(10, maxLeft);
            int randomSpeed = random.Next(4, 9);

            Enemy enemy = new Enemy(Properties.Resources.character_pink_hit, new Coordinate(randomX, -50), Canvas, randomSpeed);
            AddGameObject(enemy);
        }

        private void AddScoreForDodgedEnemies()
        {
            foreach (Enemy enemy in GameObjects.OfType<Enemy>())
            {
                if (enemy.PassedBottom && !enemy.ScoreAdded)
                {
                    enemy.ScoreAdded = true;
                    Score.AddScore(DodgePoints);
                    ShowScoreMessage("+10 score: enemy dodged!", Color.FromArgb(25, 130, 65));
                }
            }
        }

        private void ShowScoreMessage(string message, Color color)
        {
            scoreMessage = message;
            scoreMessageColor = color;
            scoreMessageTimer = 90;
        }

        protected override void DrawOverlay(Graphics g)
        {
            if (player == null)
            {
                return;
            }

            Rectangle panel = new Rectangle(15, 15, 330, 118);

            using (SolidBrush panelBrush = new SolidBrush(Color.FromArgb(210, 255, 255, 255)))
            using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(35, 35, 35)))
            using (SolidBrush greenBrush = new SolidBrush(Color.FromArgb(35, 180, 85)))
            using (SolidBrush redBrush = new SolidBrush(Color.FromArgb(220, 60, 60)))
            using (Font titleFont = new Font("Segoe UI", 14, FontStyle.Bold))
            using (Font normalFont = new Font("Segoe UI", 10, FontStyle.Regular))
            using (Font messageFont = new Font("Segoe UI", 11, FontStyle.Bold))
            {
                g.FillRectangle(panelBrush, panel);

                g.DrawString($"Score: {Score.Value}", titleFont, textBrush, 25, 22);
                g.DrawString($"Health: {player.Health.CurrentHealth}/{player.Health.MaxHealth}", normalFont, textBrush, 25, 52);
                g.DrawString("+10 when enemy leaves screen", normalFont, textBrush, 25, 76);
                g.DrawString("-20 score and health when hit", normalFont, textBrush, 25, 98);

                Rectangle healthBack = new Rectangle(115, 56, 200, 12);
                int healthWidth = (int)(200 * ((float)player.Health.CurrentHealth / player.Health.MaxHealth));

                g.FillRectangle(redBrush, healthBack);
                g.FillRectangle(greenBrush, healthBack.X, healthBack.Y, healthWidth, healthBack.Height);

                if (scoreMessageTimer > 0)
                {
                    using (SolidBrush messageBrush = new SolidBrush(scoreMessageColor))
                    {
                        g.DrawString(scoreMessage, messageFont, messageBrush, 25, 140);
                    }
                }
            }
        }
    }
}