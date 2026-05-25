// Player.cs (uses CharacterAnimationInfo)
using SplashKitSDK;
using System.Collections.Generic;

namespace CodeFighters
{
    public class Player : Fighter
    {
        // Attack cooldown counter to prevent spamming
        private int _attackCooldown = 0;

        // List of current visual effects displayed when hitting or blocking
        private List<Effect> _effects;

        // Flag to determine if the player is currently blocking
        private bool _blocking = false;

        // Animations for different player states
        private SpriteAnimation _idleAnim;
        private SpriteAnimation _runAnim;
        private SpriteAnimation _jumpAnim;
        private SpriteAnimation _fallAnim;
        private SpriteAnimation _attack1Anim;
        private SpriteAnimation _attack2Anim;
        private SpriteAnimation _takeHitAnim;
        private SpriteAnimation _deathAnim;

        // Sound effects for attacks
        private SoundEffect _attack1Sound;
        private SoundEffect _attack2Sound;

        // Current state/animation label (e.g., "idle", "attack1")
        private string _currentState = "idle";

        // Jump timer used to limit jump duration
        private int _jumpTimer = 0;

        // Determines which direction the player is facing
        private bool _facingRight = true;

        // Jumping and movement physics
        private double _velocityY = 0;
        private double _velocityX = 0;
        private const double Gravity = 0.5;
        private bool _isJumping = false;

        // Returns the player's avatar bitmap for UI or character selection
        public Bitmap Avatar => new Bitmap(SpritePrefix + "_avatar", $"sprites/{SpritePrefix}/avatar.png");

        // Constructor to initialize player with position, sprite animations, and effects
        public Player(string name, double x, double y, List<Effect> effects, string spritePrefix, CharacterAnimationInfo animInfo) : base(name, x, y)
        {
            _effects = effects;
            SpritePrefix = spritePrefix;
            string path = "sprites/" + spritePrefix + "/";

            // Initialize all animation sequences with their respective frame counts and delays
            _idleAnim = new SpriteAnimation(path + "Idle", 200, 200, animInfo.Animations["Idle"].frames, animInfo.Animations["Idle"].delay);
            _runAnim = new SpriteAnimation(path + "Run", 200, 200, animInfo.Animations["Run"].frames, animInfo.Animations["Run"].delay);
            _jumpAnim = new SpriteAnimation(path + "Jump", 200, 200, animInfo.Animations["Jump"].frames, animInfo.Animations["Jump"].delay);
            _fallAnim = new SpriteAnimation(path + "Fall", 200, 200, animInfo.Animations["Fall"].frames, animInfo.Animations["Fall"].delay);
            _attack1Anim = new SpriteAnimation(path + "Attack1", 200, 200, animInfo.Animations["Attack1"].frames, animInfo.Animations["Attack1"].delay, false);
            _attack2Anim = new SpriteAnimation(path + "Attack2", 200, 200, animInfo.Animations["Attack2"].frames, animInfo.Animations["Attack2"].delay, false);
            _takeHitAnim = new SpriteAnimation(path + "Take Hit", 200, 200, animInfo.Animations["Take Hit"].frames, animInfo.Animations["Take Hit"].delay, false);
            _deathAnim = new SpriteAnimation(path + "Death", 200, 200, animInfo.Animations["Death"].frames, animInfo.Animations["Death"].delay, false);

            // Load sound effects
            _attack1Sound = new SoundEffect("attack1", "sounds/attack1.wav");
            _attack2Sound = new SoundEffect("attack2", "sounds/attack2.wav");
        }

        // Public property for animation sprite folder name
        public string SpritePrefix { get; set; }

        // Called every frame to update animation and cooldown
        public override void Update()
        {
            if (_attackCooldown > 0) _attackCooldown--;

            // Update blocking state
            _blocking = SplashKit.KeyDown(KeyCode.KKey);

            // Handle jump duration and transition to fall
            if (_currentState == "jump")
            {
                _jumpTimer++;
                if (_jumpTimer >= 15)
                {
                    _currentState = "fall";
                    _jumpTimer = 0;
                }
            }

            // Update animation based on current state
            switch (_currentState)
            {
                case "attack1":
                    _attack1Anim.Update();
                    if (_attack1Anim.IsFinished) { _currentState = "idle"; _attack1Anim.Reset(); }
                    break;
                case "attack2":
                    _attack2Anim.Update();
                    if (_attack2Anim.IsFinished) { _currentState = "idle"; _attack2Anim.Reset(); }
                    break;
                case "jump": _jumpAnim.Update(); break;
                case "fall": _fallAnim.Update(); break;
                case "hit": _takeHitAnim.Update(); break;
                case "death": _deathAnim.Update(); break;
                case "run": _runAnim.Update(); break;
                default: _idleAnim.Update(); break;
            }
        }

        // Render current animation frame at player's position
        public override void Draw()
        {
            switch (_currentState)
            {
                case "attack1": _attack1Anim.Draw(_x, _y, _facingRight); break;
                case "attack2": _attack2Anim.Draw(_x, _y, _facingRight); break;
                case "jump": _jumpAnim.Draw(_x, _y, _facingRight); break;
                case "fall": _fallAnim.Draw(_x, _y, _facingRight); break;
                case "hit": _takeHitAnim.Draw(_x, _y, _facingRight); break;
                case "death": _deathAnim.Draw(_x, _y, _facingRight); break;
                case "run": _runAnim.Draw(_x, _y, _facingRight); break;
                default: _idleAnim.Draw(_x, _y, _facingRight); break;
            }
        }

        // Handle input for movement, attacking, and jumping
        public void HandleInput(Fighter opponent)
        {
            bool moved = false;

            // If attacking, ignore further inputs
            if (_currentState == "attack1" || _currentState == "attack2") return;

            // Handle Attack 1
            if (_attackCooldown == 0)
            {
                if (SplashKit.KeyTyped(KeyCode.JKey))
                {
                    _currentState = "attack1";
                    _attack1Sound.Play();
                    if (IsInRange(opponent))
                        opponent.ReceiveAttack(10, _effects, _x + 25, _y - 10, Color.Black, "Attack1");
                    _attackCooldown = 30;
                    return;
                }
                // Handle Attack 2
                else if (SplashKit.KeyTyped(KeyCode.LKey))
                {
                    _currentState = "attack2";
                    _attack2Sound.Play();
                    if (IsInRange(opponent))
                        opponent.ReceiveAttack(25, _effects, _x + 25, _y - 20, Color.Yellow, "Attack2");
                    _attackCooldown = 60;
                    return;
                }
            }

            // Handle Jump
            if (SplashKit.KeyTyped(KeyCode.WKey) && !_isJumping)
            {
                _isJumping = true;
                _currentState = "jump";
                _velocityY = -10;

                // Set horizontal jump direction
                if (SplashKit.KeyDown(KeyCode.DKey)) { _velocityX = 4; _facingRight = true; }
                else if (SplashKit.KeyDown(KeyCode.AKey)) { _velocityX = -4; _facingRight = false; }
                else { _velocityX = 0; }
            }

            // Handle horizontal movement if not jumping
            if (!_isJumping)
            {
                // Move left only if not too close to opponent
                if (SplashKit.KeyDown(KeyCode.AKey))
                {
                    if (_x > opponent.X + 60 || _x < opponent.X)
                    {
                        _x -= 5;
                        _currentState = "run";
                        _facingRight = false;
                        moved = true;
                    }
                }
                // Move right
                else if (SplashKit.KeyDown(KeyCode.DKey))
                {
                    if (_x + 60 < opponent.X || _x > opponent.X)
                    {
                        _x += 5;
                        _currentState = "run";
                        _facingRight = true;
                        moved = true;
                    }
                }

                // Keep within screen bounds
                _x = System.Math.Clamp(_x, 0, 800 - 200);

                if (!moved)
                    _currentState = "idle";
            }

            // Apply gravity and physics while jumping/falling
            if (_isJumping)
            {
                _velocityY += Gravity;
                _y += _velocityY;
                _x += _velocityX;

                if (_velocityY > 0) _currentState = "fall";

                // Land on ground
                if (_y >= 300)
                {
                    _y = 300;
                    _isJumping = false;
                    _velocityY = 0;
                    _velocityX = 0;
                    _currentState = moved ? "run" : "idle";
                }

                // Constrain horizontal movement during jump
                _x = System.Math.Clamp(_x, 0, 800 - 200);
            }
        }

        // Check if target opponent is in range of attack
        private bool IsInRange(Fighter target)
        {
            double dx = System.Math.Abs(_x - target.X);
            double dy = System.Math.Abs(_y - target.Y);
            return dx < 70 && dy < 80;
        }

        // Handles what happens when this player is attacked
        public override void ReceiveAttack(int damage, List<Effect> effects, double fx, double fy, Color color, string label)
        {
            if (_blocking)
            {
                effects.Add(new Effect(fx, fy, Color.LightBlue, "Blocked!"));
            }
            else
            {
                base.ReceiveDamage(damage);
                effects.Add(new Effect(fx, fy, color, label));
                _currentState = _hp <= 0 ? "death" : "hit";
            }
        }
    }
}
