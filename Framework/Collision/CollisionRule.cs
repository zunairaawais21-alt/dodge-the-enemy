using DodgeTheEnemy.Framework.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DodgeTheEnemy.Framework.Collision
{
    public class CollisionRule
    {
        public string TagA { get; set; }
        public string TagB { get; set; }
        public Action<GameObject, GameObject> Action { get; set; }

        public CollisionRule(string tagA, string tagB, Action<GameObject, GameObject> action)
        {
            TagA = tagA;
            TagB = tagB;
            Action = action;
        }
    }
}
