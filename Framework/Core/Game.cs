using DodgeTheEnemy.Framework.Collision;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DodgeTheEnemy.Framework.Core
{
    public abstract class Game
    {
        protected Form Canvas { get; private set; }
        protected List<GameObject> GameObjects { get; private set; } = new List<GameObject>();
        protected Image BackgroundImage { get; set; }

        public Game(Form canvas, Image backgroundImage)
        {
            Canvas = canvas;
            BackgroundImage = backgroundImage;
            Canvas.Paint += OnPaint;
        }

        public void AddGameObject(GameObject obj)
        {
            GameObjects.Add(obj);
        }

        public virtual void Start()
        {
            SetupScene();
            RegisterCollisionRules();
        }

        protected abstract void SetupScene();
        protected abstract void RegisterCollisionRules();
        protected abstract void HandleInput();
        public abstract void OnUpdate();

        protected virtual void DrawOverlay(Graphics g)
        {
        }

        public void UpdateEngine()
        {
            HandleInput();
            OnUpdate();

            for (int i = GameObjects.Count - 1; i >= 0; i--)
            {
                if (GameObjects[i].IsActive)
                {
                    GameObjects[i].Update();
                }
                else
                {
                    GameObjects.RemoveAt(i);
                }
            }

            CollisionDetector.CheckCollisions(GameObjects);
            Canvas.Invalidate();
        }

        private void OnPaint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            if (BackgroundImage != null)
            {
                g.DrawImage(BackgroundImage, 0, 0, Canvas.ClientSize.Width, Canvas.ClientSize.Height);
            }

            foreach (var obj in GameObjects)
            {
                if (obj.IsActive)
                {
                    obj.Draw(g);
                }
            }

            DrawOverlay(g);
        }
    }

}
