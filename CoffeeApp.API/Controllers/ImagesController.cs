using Microsoft.AspNetCore.Mvc;

namespace CoffeeApp.API.Controllers
{
    public class ImagesController(IWebHostEnvironment _environment) : BaseAdminController
    {
        private const long MaxFileSize = 2 * 1024 * 1024; // 2 MB
        private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];

        [HttpPost]
        public async Task<IActionResult> UploadImage(IFormFile file)
        {
            if (file.Length == 0)
                return BadRequest("Dosya boş.");

            if (file.Length > MaxFileSize)
                return BadRequest("Görsel en fazla 2 MB olabilir.");

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
                return BadRequest("Yalnızca JPG, PNG veya WEBP yükleyebilirsiniz.");

            var folder = Path.Combine(_environment.ContentRootPath, "wwwroot", "images");
            Directory.CreateDirectory(folder);

            var fileName = $"{Guid.NewGuid()}{extension}";

            await using (var stream = System.IO.File.Create(Path.Combine(folder, fileName)))
            {
                await file.CopyToAsync(stream);
            }

            return Ok(new { ImageUrl = $"{Request.Scheme}://{Request.Host}/images/{fileName}" });
        }
    }
}