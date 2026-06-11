using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DodgeTheEnemy.Game.Components
{
    public class HealthComponent
    {
        public int CurrentHealth { get; private set; }
        public int MaxHealth { get; private set; }

        public HealthComponent(int maxHealth)
        {
            MaxHealth = maxHealth;
            CurrentHealth = maxHealth;
        }

        public void TakeDamage(int amount)
        {
            CurrentHealth -= amount;
            if (CurrentHealth < 0) CurrentHealth = 0;
        }

        public bool IsDead()
        {
            return CurrentHealth <= 0;
        }
    }
}
