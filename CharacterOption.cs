// CharacterOption.cs
using System.Text.Json;
using SplashKitSDK;

namespace CodeFighters
{
    // Represents a playable character option in the game
    public class CharacterOption
    {
        // Display name of the character (e.g., "Samurai", "Ninja")
        public string Name { get; set; }

        // Prefix used to locate this character's sprite and animation assets
        public string SpritePrefix { get; set; }

        // Constructor to initialize a character option with its name and sprite path prefix
        public CharacterOption(string name, string spritePrefix)
        {
            Name = name;
            SpritePrefix = spritePrefix;
        }

        // Loads the avatar bitmap for character selection screen
        public Bitmap Avatar => new Bitmap(SpritePrefix + "_avatar", $"sprites/{SpritePrefix}/avatar.png");

        // Compares character options based on their sprite prefix
        public override bool Equals(object obj)
        {
            if (obj is CharacterOption other)
            {
                return this.SpritePrefix == other.SpritePrefix;
            }
            return false;
        }

        // Generates a hash code for this character based on its sprite prefix
        public override int GetHashCode()
        {
            return SpritePrefix.GetHashCode();
        }

        // Saves the list of unlocked characters to a local JSON file
        public static void SaveUnlocked(List<CharacterOption> unlocked)
        {
            // Only save the sprite prefixes (not full objects)
            var json = JsonSerializer.Serialize(unlocked.Select(c => c.SpritePrefix).ToList());
            File.WriteAllText("unlocked_characters.json", json);
        }

        // Loads the list of unlocked characters from the saved JSON file
        // Falls back to default if no data exists or an error occurs
        public static List<CharacterOption> LoadUnlocked(List<CharacterOption> all)
        {
            try
            {
                if (File.Exists("unlocked_characters.json"))
                {
                    var json = File.ReadAllText("unlocked_characters.json");

                    // Deserialize list of prefixes (e.g., ["samurai", "ninja"])
                    var prefixes = JsonSerializer.Deserialize<List<string>>(json);

                    // Match prefixes to full CharacterOption objects from the master list
                    return all.Where(c => prefixes.Contains(c.SpritePrefix)).ToList();
                }
            }
            catch {} // Ignore any loading or parsing errors

            // Default fallback: only the Samurai is unlocked at the start
            return new List<CharacterOption> { all.First(c => c.SpritePrefix == "samurai") };
        }
    }
}
