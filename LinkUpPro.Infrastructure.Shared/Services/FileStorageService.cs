using LinkUpPro.Core.Application.Interfaces;
using Microsoft.AspNetCore.Http;

namespace LinkUpPro.Infrastructure.Shared.Services
{
    public class FileStorageService : IFileStorageService
    {
        private readonly string[] _extensionesValidas = { ".jpg", ".jpeg", ".png", ".webp" };

        public async Task<string> SaveImageAsync(IFormFile file, string subfolder)
        {
            if (file.Length > 5 * 1024 * 1024)
                throw new ArgumentException("El archivo supera el límite máximo permitido de 5MB.");

            var extension = Path.GetExtension(file.FileName).ToLower();
            if (!_extensionesValidas.Contains(extension))
                throw new ArgumentException("Formato de imagen no válido.");

            using (var reader = new BinaryReader(file.OpenReadStream()))
            {
                var headerBytes = reader.ReadBytes(4);
                string hexHeader = BitConverter.ToString(headerBytes).Replace("-", "");

                bool isValidFormat = hexHeader.StartsWith("FFD8FF") || // JPEG
                                     hexHeader.StartsWith("89504E47") || // PNG
                                     hexHeader.StartsWith("52494646");   // WEBP (RIFF)

                if (!isValidFormat)
                    throw new ArgumentException("Formato de imagen inválido o corrupto.");
            }

            var carpeta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "img", subfolder);
            if (!Directory.Exists(carpeta)) Directory.CreateDirectory(carpeta);

            var nombreUnico = $"{Guid.NewGuid()}{extension}";
            var rutaFisica = Path.Combine(carpeta, nombreUnico);

            using (var stream = new FileStream(rutaFisica, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"/img/{subfolder}/{nombreUnico}";
        }

        public Task DeleteImageAsync(string relativePath)
        {
            if (string.IsNullOrEmpty(relativePath)) return Task.CompletedTask;

            var rutaFisica = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", relativePath.TrimStart('/'));
            if (File.Exists(rutaFisica))
                File.Delete(rutaFisica);

            return Task.CompletedTask;
        }
    }
}