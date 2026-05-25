// Program.cs (with character unlock and animation config)
using SplashKitSDK;
using System.Collections.Generic;

namespace CodeFighters
{
    // Stores animation frame info for each character action
    public class CharacterAnimationInfo
    {
        // Dictionary: action name -> (number of frames, frame delay)
        public Dictionary<string, (int frames, int delay)> Animations { get; set; }

        public CharacterAnimationInfo(Dictionary<string, (int, int)> anims)
        {
            Animations = anims;
        }

        // Factory method that returns animation settings based on character prefix
        public static CharacterAnimationInfo For(string prefix)
        {
            if (prefix == "ninja")
            {
                return new CharacterAnimationInfo(new()
                {
                    ["Idle"] = (6, 5), ["Run"] = (8, 5), ["Jump"] = (2, 6), ["Fall"] = (2, 6),
                    ["Attack1"] = (6, 5), ["Attack2"] = (6, 5), ["Take Hit"] = (4, 6), ["Death"] = (6, 6)
                });
            }
            else // default: samurai
            {
                return new CharacterAnimationInfo(new()
                {
                    ["Idle"] = (4, 6), ["Run"] = (8, 5), ["Jump"] = (2, 6), ["Fall"] = (2, 6),
                    ["Attack1"] = (4, 5), ["Attack2"] = (4, 5), ["Take Hit"] = (3, 6), ["Death"] = (7, 6)
                });
            }
        }
    }

    public static class Program
    {
        // List of all playable characters
        public static readonly List<CharacterOption> AllCharacters = new()
        {
            new CharacterOption("Samurai", "samurai"),
            new CharacterOption("Ninja", "ninja")
        };

        public static void Main()
        {
            // Load list of unlocked characters (from file or memory)
            List<CharacterOption> unlocked = CharacterOption.LoadUnlocked(AllCharacters);

            // Load fight sound effect
            SoundEffect fightSound = new SoundEffect("fight", "sounds/fight.wav");

            while (true)
            {
                // Show menu, exit if player chooses to quit
                if (!ShowMainMenu()) return;

                // Let the player select a fighter
                CharacterOption selected = ShowCharacterSelect(unlocked);
                if (selected == null) continue;

                // Determine the boss opponent: either locked character or random
                CharacterOption boss;
                List<CharacterOption> locked = AllCharacters.Except(unlocked).ToList();
                if (locked.Count > 0)
                    boss = locked.First();
                else
                {
                    Random rand = new();
                    boss = AllCharacters[rand.Next(AllCharacters.Count)];
                }

                // Load animations for both fighters
                CharacterAnimationInfo playerAnim = CharacterAnimationInfo.For(selected.SpritePrefix);
                CharacterAnimationInfo bossAnim = CharacterAnimationInfo.For(boss.SpritePrefix);

                int playerWins = 0;
                int bossWins = 0;

                // Match = best of 3 (first to 2 wins)
                while (playerWins < 2 && bossWins < 2)
                {
                    // Show "Round X..." screen
                    SplashKit.OpenWindow("Round Start", 800, 600);
                    SplashKit.ClearScreen(Color.Black);
                    SplashKit.DrawText($"ROUND {playerWins + bossWins + 1}...", Color.White, "Arial", 40, 300, 230);
                    SplashKit.RefreshScreen();
                    SplashKit.Delay(1200);

                    // Show "FIGHT!" screen with sound
                    fightSound.Play();
                    SplashKit.ClearScreen(Color.Black);
                    SplashKit.DrawText("FIGHT!", Color.Red, "Arial", 44, 340, 230);
                    SplashKit.RefreshScreen();
                    SplashKit.Delay(1000);
                    SplashKit.CloseWindow("Round Start");

                    // Play the round
                    Game game = new Game(selected, playerAnim, boss, bossAnim);
                    bool playerWon = game.Run();

                    if (playerWon) playerWins++;
                    else bossWins++;

                    // Display round result
                    SplashKit.OpenWindow("Round Result", 800, 600);
                    SplashKit.ClearScreen(Color.Black);
                    SplashKit.DrawText(playerWon ? "YOU WIN THIS ROUND!" : "YOU LOSE THIS ROUND!", Color.Yellow, "Arial", 32, 220, 220);
                    SplashKit.DrawText($"Score: YOU {playerWins} - BOSS {bossWins}", Color.White, "Arial", 28, 270, 300);
                    SplashKit.RefreshScreen();
                    SplashKit.Delay(2000);
                    SplashKit.CloseWindow("Round Result");
                }

                // Show final match result
                SplashKit.OpenWindow("Match Result", 800, 600);
                SplashKit.ClearScreen(Color.Black);
                SplashKit.DrawText(playerWins == 2 ? "YOU WON THE MATCH!" : "YOU LOST THE MATCH!", Color.Yellow, "Arial", 36, 220, 280);
                SplashKit.RefreshScreen();
                SplashKit.Delay(3000);
                SplashKit.CloseWindow("Match Result");

                // Unlock new character if player wins
                if (playerWins == 2 && !unlocked.Contains(AllCharacters[1]))
                {
                    unlocked.Add(AllCharacters[1]);
                    CharacterOption.SaveUnlocked(unlocked);
                }
            }
        }

        // Displays the main menu and handles input
        private static bool ShowMainMenu()
        {
            SplashKit.OpenWindow("CodeFighters - Menu", 800, 600);
            while (!SplashKit.WindowCloseRequested("CodeFighters - Menu"))
            {
                SplashKit.ProcessEvents();
                SplashKit.ClearScreen(Color.Black);
                SplashKit.DrawText("CODEFIGHTERS", Color.Yellow, "Arial", 36, 270, 120);
                SplashKit.DrawText("1. Start Game", Color.White, "Arial", 28, 310, 220);
                SplashKit.DrawText("2. Exit", Color.White, "Arial", 28, 310, 280);
                SplashKit.RefreshScreen();

                if (SplashKit.KeyTyped(KeyCode.Num1Key))
                {
                    SplashKit.CloseWindow("CodeFighters - Menu");
                    return true;
                }
                if (SplashKit.KeyTyped(KeyCode.Num2Key))
                {
                    SplashKit.CloseWindow("CodeFighters - Menu");
                    return false;
                }
            }
            return false;
        }

        // Displays character selection screen and handles navigation
        public static CharacterOption ShowCharacterSelect(List<CharacterOption> options)
        {
            SplashKit.OpenWindow("Select Your Fighter", 800, 600);
            int selectedIndex = 0;
            Dictionary<string, Bitmap> previews = new();

            // Load preview images for each character
            foreach (var opt in options)
            {
                string path = opt.SpritePrefix + "_preview.png";
                if (!previews.ContainsKey(opt.SpritePrefix))
                    previews[opt.SpritePrefix] = new Bitmap(path, path);
            }

            while (!SplashKit.WindowCloseRequested("Select Your Fighter"))
            {
                SplashKit.ProcessEvents();
                SplashKit.ClearScreen(Color.Black);

                SplashKit.DrawText("CHOOSE YOUR FIGHTER", Color.White, "Arial", 28, 250, 50);
                for (int i = 0; i < options.Count; i++)
                {
                    Color color = i == selectedIndex ? Color.Yellow : Color.White;
                    SplashKit.DrawText($"[{i + 1}] {options[i].Name}", color, 100, 150 + i * 60);
                }

                // Draw selected character preview image
                string prefix = options[selectedIndex].SpritePrefix;
                if (previews.ContainsKey(prefix))
                    SplashKit.DrawBitmap(previews[prefix], 400, 180);

                SplashKit.RefreshScreen();

                // Handle user input
                if (SplashKit.KeyTyped(KeyCode.DownKey))
                    selectedIndex = (selectedIndex + 1) % options.Count;
                if (SplashKit.KeyTyped(KeyCode.UpKey))
                    selectedIndex = (selectedIndex - 1 + options.Count) % options.Count;
                if (SplashKit.KeyTyped(KeyCode.ReturnKey))
                {
                    SplashKit.CloseWindow("Select Your Fighter");
                    return options[selectedIndex];
                }
                if (SplashKit.KeyTyped(KeyCode.EscapeKey))
                {
                    SplashKit.CloseWindow("Select Your Fighter");
                    return null;
                }
            }
            return null;
        }

        // Randomly selects an opponent that is not the same as the player's character
        public static CharacterOption SelectBossCharacter(List<CharacterOption> unlocked, CharacterOption playerChar)
        {
            List<CharacterOption> options = new(unlocked);
            Random rand = new();
            CharacterOption chosen;
            do
            {
                chosen = options[rand.Next(options.Count)];
            }
            while (chosen.SpritePrefix == playerChar.SpritePrefix && options.Count > 1);

            return chosen;
        }
    }
}
