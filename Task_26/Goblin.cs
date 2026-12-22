using System;
using System.Collections.Generic;
using System.Text;

namespace Task_26
{
    internal class Goblin : Enemy
    {
        public Goblin(int damage, int health,string name) : base(health,damage, name) {}

        public override void Attack(Enemy enemy)
        {
            enemy.Health -= Damage;
        }
    }
}
