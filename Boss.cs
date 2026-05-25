//Boss.cs
using SplashKitSDK;
using System.Collections.Generic;

namespace CodeFighters
{
    // Boss is an AI-controlled fighter character
    public class Boss : Fighter
    {
        private int _cooldownTimer = 0; // timer between AI actions
        private int _attackCooldown = 60; // delay between boss attacks
        private bool _blocking = false; // unused in this version but reserved for future blocking behavior

        // Sprite animations for all boss states
        private SpriteAnimation _idleAnim;
        private SpriteAnimation _runAnim;
        private SpriteAnimation _jumpAnim;
        private SpriteAnimation _fallAnim;
        private SpriteAnimation _attack1Anim;
        private SpriteAnimation _attack2Anim;
        private SpriteAnimation _hitAnim;
        private SpriteAnimation _deathAnim;

        private string _state = "idle"; // current state of the boss (e.g., attack, idle, run)
        private bool _dead = false; // whether the boss is defeated
        private bool _facingRight = false; // direction the boss is facing

        public string SpritePrefix { get; set; }

        // Avatar for display purposes (e.g., character select or scoreboard)
        public Bitmap Avatar => new Bitmap(SpritePrefix + "_avatar", $"sprites/{SpritePrefix}/avatar.png");

        // Constructor initializes animations and sprite paths
        public Boss(string name, double x, double y, CharacterAnimationInfo animInfo, string spritePrefix) : base(name, x, y)
        {   
            SpritePrefix = spritePrefix;
            string path = "sprites/" + spritePrefix + "/";

            // Load all animation sequences from sprite sheets
            _idleAnim = new SpriteAnimation(path + "Idle", 200, 200, animInfo.Animations["Idle"].frames, animInfo.Animations["Idle"].delay);
            _runAnim = new SpriteAnimation(path + "Run", 200, 200, animInfo.Animations["Run"].frames, animInfo.Animations["Run"].delay);
            _jumpAnim = new SpriteAnimation(path + "Jump", 200, 200, animInfo.Animations["Jump"].frames, animInfo.Animations["Jump"].delay);
            _fallAnim = new SpriteAnimation(path + "Fall", 200, 200, animInfo.Animations["Fall"].frames, animInfo.Animations["Fall"].delay);
            _attack1Anim = new SpriteAnimation(path + "Attack1", 200, 200, animInfo.Animations["Attack1"].frames, animInfo.Animations["Attack1"].delay, false);
            _attack2Anim = new SpriteAnimation(path + "Attack2", 200, 200, animInfo.Animations["Attack2"].frames, animInfo.Animations["Attack2"].delay, false);
            _hitAnim = new SpriteAnimation(path + "Take Hit", 200, 200, animInfo.Animations["Take Hit"].frames, animInfo.Animations["Take Hit"].delay, false);
            _deathAnim = new SpriteAnimation(path + "Death", 200, 200, animInfo.Animations["Death"].frames, animInfo.Animations["Death"].delay, false);
        }

        // Updates animation state based on current action
        public override void Update()
        {
            if (_dead) { _deathAnim.Update(); return; }

            switch (_state)
            {
                case "attack1":
                    _attack1Anim.Update();
                    if (_attack1Anim.IsFinished) { _attack1Anim.Reset(); _state = "idle"; }
                    break;
                case "attack2":
                    _attack2Anim.Update();
                    if (_attack2Anim.IsFinished) { _attack2Anim.Reset(); _state = "idle"; }
                    break;
                case "hit":
                    _hitAnim.Update();
                    if (_hitAnim.IsFinished) { _hitAnim.Reset(); _state = "idle"; }
                    break;
                case "jump": _jumpAnim.Update(); break;
                case "fall": _fallAnim.Update(); break;
                case "run": _runAnim.Update(); break;
                default: _idleAnim.Update(); break;
            }
        }

        // Draws the appropriate animation at the boss's current position
        public override void Draw()
        {
            if (_dead) { _deathAnim.Draw(_x, _y, _facingRight); return; }

            switch (_state)
            {
                case "attack1": _attack1Anim.Draw(_x, _y, _facingRight); break;
                case "attack2": _attack2Anim.Draw(_x, _y, _facingRight); break;
                case "hit": _hitAnim.Draw(_x, _y, _facingRight); break;
                case "jump": _jumpAnim.Draw(_x, _y, _facingRight); break;
                case "fall": _fallAnim.Draw(_x, _y, _facingRight); break;
                case "run": _runAnim.Draw(_x, _y, _facingRight); break;
                default: _idleAnim.Draw(_x, _y, _facingRight); break;
            }
        }

        // Simple AI logic that determines boss behavior during combat
        public override void UpdateAI(Fighter opponent)
        {
            if (_dead) return;

            // Delay between actions
            if (_cooldownTimer > 0)
            {
                _cooldownTimer--;
                return;
            }

            double distance = System.Math.Abs(_x - opponent.X);
            bool close = distance < 60;

            // If close to the player, perform an attack
            if (close)
            {
                if (SplashKit.Rnd() < 0.5)
                {
                    _state = "attack1";
                    if (IsInRange(opponent))
                        opponent.ReceiveAttack(10, new List<Effect>(), _x + 25, _y - 10, Color.DarkRed, "Claw");
                }
                else
                {
                    _state = "attack2";
                    if (IsInRange(opponent))
                        opponent.ReceiveAttack(20, new List<Effect>(), _x + 25, _y - 20, Color.Red, "Power Hit");
                }
                _cooldownTimer = _attackCooldown;
            }
            // Otherwise move closer to the player
            else
            {
                _state = "run";
                if (_x > opponent.X) { _x -= 2; _facingRight = false; }
                else { _x += 2; _facingRight = true; }
            }

            // Constrain boss position within screen boundaries
            _x = System.Math.Clamp(_x, 0, 800 - 200);
            _y = System.Math.Clamp(_y, 0, 600 - 200);
        }

        // Handle receiving damage and update state accordingly
        public override void ReceiveAttack(int damage, List<Effect> effects, double fx, double fy, Color color, string label)
        {
            if (_dead) return;

            base.ReceiveDamage(damage);
            effects.Add(new Effect(fx, fy, color, label));

            // If HP drops to zero or below, enter death state
            _state = _hp <= 0 ? "death" : "hit";
            _dead = _hp <= 0;
        }

        // Checks whether the opponent is in range for an attack (both X and Y distance)
        private bool IsInRange(Fighter target)
        {
            double dx = System.Math.Abs(_x - target.X);
            double dy = System.Math.Abs(_y - target.Y);
            return dx < 70 && dy < 80;
        }
    }
}
