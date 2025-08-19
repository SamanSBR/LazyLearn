using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;

namespace LazyLearn.Web.Utilities.Security
{
    public class CaptchaService
    {
        private readonly Random _random = new();

        public (string Code, byte[] Image) GenerateCaptcha(int width = 100, int height = 36)
        {
            // Generate random code
            var chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            var code = new string(Enumerable.Repeat(chars, 5)
                .Select(s => s[_random.Next(s.Length)]).ToArray());

            // Create image
            using var bitmap = new Bitmap(width, height);
            using var graphics = Graphics.FromImage(bitmap);

            graphics.Clear(Color.White);

            // Add noise
            for (int i = 0; i < 50; i++)
            {
                var x = _random.Next(width);
                var y = _random.Next(height);
                bitmap.SetPixel(x, y, Color.FromArgb(_random.Next(256), _random.Next(256), _random.Next(256)));
            }

            // Draw text
            using var font = new Font("Arial", 14, FontStyle.Bold | FontStyle.Italic);
            graphics.DrawString(code, font, Brushes.Black, 5, 5);

            // Convert to byte array
            using var memoryStream = new MemoryStream();
            bitmap.Save(memoryStream, ImageFormat.Png);

            return (code, memoryStream.ToArray());
        }

        public bool ValidateCaptcha(string userInput, string captchaCode)
        {
            return string.Equals(userInput, captchaCode, StringComparison.OrdinalIgnoreCase);
        }
    }
}
