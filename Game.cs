// Game.cs (updated to support CharacterAnimationInfo and background image)
using SplashKitSDK;
using System.Collections.Generic;

namespace CodeFighters
{
    // This class controls one round of gameplay between a Player and a Boss
    public class Game
    {
        private Player _player;               // The human-controlled fighter
        private Boss _boss;                   // The AI-controlled opponent
        private List<Effect> _effects;        // Visual effects like damage text or blocks
        private Bitmap _background;           // 🖼️ Background image displayed during the match

        // Constructor initializes both characters and the background
        public Game(CharacterOption playerChar, CharacterAnimationInfo playerAnim, CharacterOption bossChar, CharacterAnimationInfo bossAnim)
        {
            _effects = new List<Effect>();

            // Create the player and boss fighters using their animation sets and sprite prefixes
            _player = new Player("YOU", 150, 300, _effects, playerChar.SpritePrefix, playerAnim);
            _boss = new Boss("BOSS", 600, 300, bossAnim, bossChar.SpritePrefix);

            // Load background image (must be 800x600 to fit screen)
            _background = new Bitmap("background", "images/background.png");
        }

        // Run the game loop for one round. Returns true if player wins, false otherwise
        public bool Run()
        {
            SplashKit.OpenWindow("CodeFighters", 800, 600);

            while (!SplashKit.WindowCloseRequested("CodeFighters"))
            {
                SplashKit.ProcessEvents();

                // Draw background first (behind everything)
                SplashKit.DrawBitmap(_background, 0, 0);

                // Handle user input and update game logic
                _player.HandleInput(_boss);     // Read keyboard inputs for player
                _player.Update();               // Update animation and state
                _boss.Update();                 // Update boss animation
                _boss.UpdateAI(_player);        // Let the boss think and act

                // Update all effects (e.g., floating text, visual feedback)
                foreach (Effect e in _effects)
                    e.Update();

                // Draw characters on top of background
                _player.Draw();
                _boss.Draw();

                // Draw any visual effects (e.g., "Blocked!", "Claw", etc.)
                foreach (Effect e in _effects)
                    e.Draw();

                // =================== HUD SECTION ===================

                // PLAYER HUD: Health bar and avatar
                SplashKit.DrawText("PLAYER HP", Color.White, "Arial", 14, 90, 20); 
                SplashKit.FillRectangle(Color.Red, 90, 40, 200, 20); // red = full bar
                SplashKit.FillRectangle(Color.Green, 90, 40, 2 * _player.HP, 20); // green = current HP
                SplashKit.DrawBitmap(_player.Avatar, 20, 36); 

                // BOSS HUD: Health bar and avatar
                SplashKit.DrawText("BOSS HP", Color.White, "Arial", 14, 510, 20);
                SplashKit.FillRectangle(Color.Red, 510, 40, 200, 20);
                SplashKit.FillRectangle(Color.Green, 510, 40, 2 * _boss.HP, 20);
                SplashKit.DrawBitmap(_boss.Avatar, 720, 36); 

                // Refresh screen at 60 FPS
                SplashKit.RefreshScreen(60);

                // End round if either fighter runs out of HP
                if (_player.HP <= 0 || _boss.HP <= 0)
                    break;
            }

            // Show round result message
            SplashKit.ClearScreen(Color.Black);
            SplashKit.DrawText(_player.HP > 0 ? "YOU WIN!" : "YOU LOSE", Color.Yellow, "Arial", 36, 300, 280);
            SplashKit.RefreshScreen();
            SplashKit.Delay(2500); // Pause to show result before closing

            SplashKit.CloseWindow("CodeFighters");

            // Return true if player won
            return _player.HP > 0;
        }
    }
}
