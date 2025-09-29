using Microsoft.AspNetCore.Mvc;
using SixLabors.Fonts;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using System.Text;

namespace Captcha.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CaptchaController : ControllerBase
    {
        private const string CaptchaSessionKey = "CaptchaCode";

        [HttpGet("generate")]
        public IActionResult GenerateCaptcha()
        {
            string code = GenerateRandomCode(5);
            HttpContext.Session.SetString(CaptchaSessionKey, code);

            using var image = new Image<Rgba32>(150, 50, Color.White);

            var font = SystemFonts.CreateFont("Arial", 32); // FontStyle.Bold kerak emas

            image.Mutate(ctx =>
            {
                ctx.DrawText(code, font, Color.Black, new PointF(10, 5));

                // Add noise (lines)
                var random = new Random();
                for (int i = 0; i < 5; i++)
                {
                    var p1 = new PointF(random.Next(0, 150), random.Next(0, 50));
                    var p2 = new PointF(random.Next(0, 150), random.Next(0, 50));
                    ctx.DrawLine(Color.Gray, 1, new[] { p1, p2 });
                }
            });

            using var ms = new MemoryStream();
            image.Save(ms, new PngEncoder());

            return File(ms.ToArray(), "image/png");
        }

        [HttpPost("validate")]
        public IActionResult ValidateCaptcha([FromForm] string userInput)
        {
            var storedCode = HttpContext.Session.GetString(CaptchaSessionKey);

            if (string.IsNullOrEmpty(storedCode))
                return BadRequest(new { message = "❌ CAPTCHA muddati tugagan yoki topilmadi." });

            if (string.Equals(userInput, storedCode, StringComparison.OrdinalIgnoreCase))
                return Ok(new { message = "✅ CAPTCHA to‘g‘ri!" });
            else
                return BadRequest(new { message = "❌ CAPTCHA noto‘g‘ri." });
        }

        private string GenerateRandomCode(int length)
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789"; // 0, O, I, 1 chiqarib tashlandi
            var rand = new Random();
            var sb = new StringBuilder();
            for (int i = 0; i < length; i++)
                sb.Append(chars[rand.Next(chars.Length)]);
            return sb.ToString();
        }
    }
}
