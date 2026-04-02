using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace Smarthome.Application.Services.Chat
{
    public interface IFileUploadService
    {
        Task<FileUploadResult> UploadFileAsync(IFormFile file, string folder);
        Task DeleteFileAsync(string fileUrl);
        bool IsImageFile(string fileName);
    }

    public class FileUploadResult
    {
        public string FileUrl { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string FileType { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public bool IsImage { get; set; }
    }

    public class FileUploadService : IFileUploadService
    {
        private readonly IConfiguration _configuration;
        private readonly string[] _allowedImageExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp", ".bmp", ".svg" };
        private readonly string[] _allowedFileExtensions = new[] { 
            ".jpg", ".jpeg", ".png", ".gif", ".webp", ".bmp", ".svg",
            ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".ppt", ".pptx",
            ".txt", ".zip", ".rar", ".7z"
        };
        private const long MaxFileSize = 10 * 1024 * 1024; // 10MB

        public FileUploadService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<FileUploadResult> UploadFileAsync(IFormFile file, string folder)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File is empty");

            if (file.Length > MaxFileSize)
                throw new ArgumentException("File size exceeds 10MB limit");

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!_allowedFileExtensions.Contains(extension))
                throw new ArgumentException("File type not allowed");

            // Save to C:\Smarthome_Media\Chat
            var uploadsFolder = Path.Combine("C:", "Smarthome_Media", folder);

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Return URL that matches static file serving path
            var relativePath = $"/uploads/{folder}/{fileName}";
            var baseUrl = _configuration["ApiSettings:BaseUrl"] ?? "";

            return new FileUploadResult
            {
                FileUrl = $"{baseUrl}{relativePath}",
                FileName = file.FileName,
                FileType = file.ContentType,
                FileSize = file.Length,
                IsImage = IsImageFile(file.FileName)
            };
        }

        public Task DeleteFileAsync(string fileUrl)
        {
            if (string.IsNullOrEmpty(fileUrl))
                return Task.CompletedTask;

            try
            {
                var uri = new Uri(fileUrl);
                var pathSegments = uri.AbsolutePath.Split('/');
                if (pathSegments.Length >= 3)
                {
                    // Extract folder and filename from URL
                    var folder = pathSegments[pathSegments.Length - 2];
                    var fileName = pathSegments[pathSegments.Length - 1];
                    var filePath = Path.Combine("C:", "Smarthome_Media", folder, fileName);

                    if (File.Exists(filePath))
                    {
                        File.Delete(filePath);
                    }
                }
            }
            catch
            {
                // Ignore errors when deleting files
            }

            return Task.CompletedTask;
        }

        public bool IsImageFile(string fileName)
        {
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            return _allowedImageExtensions.Contains(extension);
        }

        public bool IsSvgFile(string fileName)
        {
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            return extension == ".svg";
        }
    }
}
