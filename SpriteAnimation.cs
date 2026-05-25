// SpriteAnimation.cs (supports flipping)
using SplashKitSDK;

namespace CodeFighters
{
    // This class handles frame-by-frame sprite sheet animations, including flipping and looping
    public class SpriteAnimation
    {
        private Bitmap _sheet;               // Full sprite sheet image
        private int _frameWidth, _frameHeight; // Size of each frame
        private int _frameCount;             // Total number of frames in the animation
        private int _currentFrame;           // Index of the current frame
        private int _frameDelay;             // How many updates between frame changes
        private int _frameTimer;             // Countdown until the next frame
        private bool _loop;                  // Whether the animation loops
        private bool _finished;              // Whether the animation has finished (only applies if not looping)

        // Constructor to initialize the animation
        // name = file name (without extension), frame size = width/height, frameCount = total frames, frameDelay = frame speed, loop = should it repeat
        public SpriteAnimation(string name, int frameWidth, int frameHeight, int frameCount, int frameDelay = 6, bool loop = true)
        {
            _sheet = new Bitmap(name, name + ".png");
            
            // Safety check if bitmap failed to load
            if (!SplashKit.HasBitmap(name))
                throw new Exception("Không tìm thấy ảnh: " + name + ".png"); // Vietnamese: "Image not found"

            _frameWidth = frameWidth;
            _frameHeight = frameHeight;
            _frameCount = frameCount;
            _frameDelay = frameDelay;
            _frameTimer = frameDelay;
            _currentFrame = 0;
            _loop = loop;
            _finished = false;
        }

        // Update the animation, progressing the frame timer and switching frames if needed
        public void Update()
        {
            if (_finished) return;

            _frameTimer--;
            if (_frameTimer <= 0)
            {
                _frameTimer = _frameDelay;
                _currentFrame++;

                // If reached end of animation
                if (_currentFrame >= _frameCount)
                {
                    if (_loop)
                        _currentFrame = 0;
                    else
                    {
                        _currentFrame = _frameCount - 1;
                        _finished = true;
                    }
                }
            }
        }

        // Draws the current frame at a given location
        // Supports flipping horizontally based on facing direction and scaling up
        public void Draw(double x, double y, bool facingRight = true)
        {
            // Extract the correct frame from the sprite sheet
            DrawingOptions options = SplashKit.OptionPartBmp(_currentFrame * _frameWidth, 0, _frameWidth, _frameHeight);

            // Flip the frame if not facing right
            if (!facingRight)
                options = SplashKit.OptionFlipY(options);

            // Optional scaling (e.g., 1.5x size)
            DrawingOptions scaled = SplashKit.OptionScaleBmp(1.5f, 1.5f, options);

            // Render the selected portion of the bitmap to screen
            SplashKit.DrawBitmap(_sheet, x, y, scaled);
        }

        // Resets the animation to the beginning
        public void Reset()
        {
            _currentFrame = 0;
            _frameTimer = _frameDelay;
            _finished = false;
        }

        // Indicates whether a non-looping animation has finished
        public bool IsFinished => _finished;
    }
}
