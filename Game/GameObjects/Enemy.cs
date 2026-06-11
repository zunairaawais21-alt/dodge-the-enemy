using DodgeTheEnemy.Framework.Components;
using DodgeTheEnemy.Framework.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

namespace DodgeTheEnemy.Game.GameObjects
{
    public class Enemy : GameObject
    {
        public MovementComponent Movement { get; private set; }

        public bool PassedBottom { get; private set; } = false;
        public bool ScoreAdded { get; set; } = false;

        private Form canvas;

        public Enemy(Image sprite, Coordinate startPosition, Form form, int speedY) : base(sprite, startPosition, "Enemy")
        {
            canvas = form;
            Movement = new MovementComponent(this, 0, speedY);
            Movement.Dir = Direction.Down;
        }

        public override void Update()
        {
            Movement.Move();

            if (Position.Y > canvas.ClientSize.Height)
            {
                PassedBottom = true;
                Destroy();
            }
        }
    }
}

