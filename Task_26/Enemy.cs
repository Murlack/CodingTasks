using System;
using System.Collections.Generic;
using System.Text;

namespace Task_26
{
    internal class Enemy
    {
        public string Name;
        private int _health;
        public int Health
        {
            get => _health;
            set {
                _health = value;
                Console.WriteLine($"уровень здоровья {_health}; имя {Name}");
            }
        }

        private int _damage;
        public int Damage
        {
            get => _damage;
            set => _damage = value;
        }

        public Enemy(int health, int damage, string name)
        { 
            _health = health;
            _damage = damage;
            Name = name;
        }

        public virtual void Attack(Enemy enemy)
        {
            Console.WriteLine("Атакует воздух");
        }
    }
}
