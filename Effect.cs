// Effect.cs
using SplashKitSDK;

namespace CodeFighters
{
    // Represents a temporary visual effect (e.g., "Blocked!", "Claw", damage text) that floats and fades over time
    public class Effect
    {
        private double _x, _y;      // Position of the effect text
        private Color _color;       // Color of the effect text
        private string _text;       // The text to display (e.g., "Blocked!", "Power Hit")
        private int _duration;      // How many frames the effect lasts

        // Constructor to initialize a new effect at a given position, color, and message
        public Effect(double x, double y, Color color, string text)
        {
            _x = x;
            _y = y;
            _color = color;
            _text = text;
            _duration = 30; // Display for 30 frames (~0.5s at 60 FPS)
        }

        // Called each frame to update the effect's position and lifetime
        public void Update()
        {
            _y -= 0.5;      // Move effect upward slightly each frame
            _duration--;    // Count down until the effect disappears
        }

        // Draws the effect text on screen
        public void Draw()
        {
            SplashKit.DrawText(_text, _color, _x, _y);
        }

        // Returns true if the effect has expired
        public bool IsFinished => _duration <= 0;
    }
}
