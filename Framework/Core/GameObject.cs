using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DodgeTheEnemy.Framework.Core
{
    public abstract class GameObject
    {
        public Coordinate Position { get; set; }
        public Image Sprite { get; set; }
        public Size Size { get; set; }
        public bool IsActive { get; set; } = true;
        public string Tag { get; set; }

        public GameObject(Image sprite, Coordinate startPosition, string tag)
        {
            Sprite = sprite;
            Position = startPosition;
            Tag = tag;
            if (sprite != null)
            {
                Size = sprite.Size;
            }
        }

        public virtual void Update() { }

        public virtual void Draw(Graphics g)
        {
            if (IsActive && Sprite != null)
            {
                g.DrawImage(Sprite, Position.X, Position.Y, Size.Width, Size.Height);
            }
        }

        public Rectangle GetBounds()
        {
            return new Rectangle(Position.X, Position.Y, Size.Width, Size.Height);
        }

        public void Destroy()
        {
            IsActive = false;
        }
    }
}
