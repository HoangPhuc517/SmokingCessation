using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.AspNetCore.Http;
using SmokingCessation.Infrastructure.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace SmokingCessation.Infrastructure.Services
{
    public class UploadImageService : IUploadImageService
    {
        private readonly Cloudinary _cloudinary;

        public UploadImageService(Cloudinary cloudinary)
        {
            _cloudinary = cloudinary;
        }

        public async Task<string> UploadImageAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File is null or empty");

            await using var stream = file.OpenReadStream();
            var uploadParams = new ImageUploadParams
            {
                File = new FileDescription(file.FileName, stream),
                PublicId = Path.GetFileNameWithoutExtension(Path.GetRandomFileName()),
                Folder = "SmokingCessation", // optional folder on Cloudinary
                UseFilename = true,
                UniqueFilename = true,
                Overwrite = false
            };

            var result = await _cloudinary.UploadAsync(uploadParams);

            if (result.StatusCode == System.Net.HttpStatusCode.OK)
                return result.SecureUrl.ToString();

            throw new Exception($"Upload failed: {result.Error?.Message}");
        }

        public async Task<List<string>> UploadListImageAsync(List<IFormFile> files)
        {
            var uploadedUrls = new List<string>();

            foreach (var file in files)
            {
                var url = await UploadImageAsync(file);
                uploadedUrls.Add(url);
            }

            return uploadedUrls;
        }
    }
}
