using DodgeTheEnemy.Framework.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DodgeTheEnemy.Framework.Collision
{
    public static class CollisionDetector
    {
        private static List<CollisionRule> rules = new List<CollisionRule>();

        public static void AddRule(string tagA, string tagB, Action<GameObject, GameObject> action)
        {
            rules.Add(new CollisionRule(tagA, tagB, action));
        }

        public static void CheckCollisions(List<GameObject> objects)
        {
            for (int i = 0; i < objects.Count; i++)
            {
                for (int j = i + 1; j < objects.Count; j++)
                {
                    var objA = objects[i];
                    var objB = objects[j];

                    if (!objA.IsActive || !objB.IsActive) continue;

                    if (objA.GetBounds().IntersectsWith(objB.GetBounds()))
                    {
                        foreach (var rule in rules)
                        {
                            if (objA.Tag == rule.TagA && objB.Tag == rule.TagB)
                            {
                                rule.Action(objA, objB);
                            }
                            else if (objA.Tag == rule.TagB && objB.Tag == rule.TagA)
                            {
                                rule.Action(objB, objA);
                            }
                        }
                    }
                }
            }
        }

        public static void ClearRules()
        {
            rules.Clear();
        }
    }
}
