using DodgeTheEnemy.Framework.Components;
using DodgeTheEnemy.Framework.Core;
using DodgeTheEnemy.Game.Components;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DodgeTheEnemy.Game.GameObjects
{
    public class Player : GameObject
    {
        public MovementComponent Movement { get; private set; }
        public HealthComponent Health { get; private set; }
        private Form canvas;

        public Player(Image sprite, Coordinate startPosition, Form form) : base(sprite, startPosition, "Player")
        {
            canvas = form;
            Movement = new MovementComponent(this, 8, 8); // Speed setup
            Health = new HealthComponent(100);
        }

        public override void Update()
        {
            Movement.Move();
            KeepPlayerInBounds();
        }

        private void KeepPlayerInBounds()
        {
            if (Position.X < 0) Position.X = 0;
            if (Position.X + Size.Width > canvas.ClientSize.Width)
                Position.X = canvas.ClientSize.Width - Size.Width;
        }
    }
}
