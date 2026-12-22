using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Task_26
{
    internal class Dragon : Enemy
    {
        public Dragon(int damage, int health,string name) : base(health, damage, name) { }
        public override void Attack(Enemy enemy)
        {
            enemy.Health -= Damage;
        }
    }
}
