// Fighter.cs
using SplashKitSDK;

namespace CodeFighters
{
    // Abstract base class for all fighters (player and boss)
    public abstract class Fighter
    {
        protected double _x, _y; // Position of the fighter
        protected int _hp;       // Health points
        protected string _name;  // Fighter's name

        // Constructor to initialize fighter with name and position
        public Fighter(string name, double x, double y)
        {
            _name = name;
            _x = x;
            _y = y;
            _hp = 100; // Start with full health
        }

        // Abstract methods to be implemented by subclasses
        public abstract void Update(); // Updates animation/state
        public abstract void Draw();   // Draws the fighter

        // Optional AI behavior (only used by Boss)
        public virtual void UpdateAI(Fighter opponent) { }

        // Called when this fighter is attacked
        // Applies damage and adds a visual effect
        public virtual void ReceiveAttack(int damage, List<Effect> effects, double fx, double fy, Color color, string label)
        {
            ReceiveDamage(damage);
            effects.Add(new Effect(fx, fy, color, label));
        }

        // Apply damage to fighter and clamp HP to 0 minimum
        public void ReceiveDamage(int damage)
        {
            _hp -= damage;
            if (_hp < 0) _hp = 0;
        }

        // Returns true if HP is 0 or below
        public bool IsDead => _hp <= 0;

        // Read-only properties for fighter status
        public int HP => _hp;
        public string Name => _name;

        public double X => _x;
        public double Y => _y;
    }
}
