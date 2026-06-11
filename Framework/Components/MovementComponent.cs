using DodgeTheEnemy.Framework.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DodgeTheEnemy.Framework.Components
{
    public class MovementComponent
    {
        private GameObject owner;
        public int SpeedX { get; set; }
        public int SpeedY { get; set; }
        public Direction Dir { get; set; } = Direction.None;

        public MovementComponent(GameObject owner, int speedX, int speedY)
        {
            this.owner = owner;
            SpeedX = speedX;
            SpeedY = speedY;
        }

        public void Move()
        {
            if (Dir == Direction.Left) owner.Position.X -= SpeedX;
            if (Dir == Direction.Right) owner.Position.X += SpeedX;
            if (Dir == Direction.Up) owner.Position.Y -= SpeedY;
            if (Dir == Direction.Down) owner.Position.Y += SpeedY;
        }
    }
}
