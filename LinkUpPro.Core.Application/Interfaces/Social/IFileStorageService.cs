using Microsoft.AspNetCore.Http;

namespace LinkUpPro.Core.Application.Interfaces
{
    public interface IFileStorageService
    {
        Task<string> SaveImageAsync(IFormFile file, string subfolder);
        Task DeleteImageAsync(string relativePath);
    }
}