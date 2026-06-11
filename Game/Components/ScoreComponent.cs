using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DodgeTheEnemy.Game.Components
{
    
        public class ScoreComponent
        {
            public int Value { get; private set; } = 0;

            public void AddScore(int points)
            {
                Value += points;

                if (Value < 0)
                {
                    Value = 0;
                }
            }
        }
    
}
