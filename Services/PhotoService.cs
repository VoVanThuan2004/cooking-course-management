using CloudinaryDotNet;
using CloudinaryDotNet.Actions;

namespace CookingCourseAPI.Services
{
    public class PhotoService
    {
        private readonly Cloudinary _cloudinary;

        public PhotoService(Cloudinary cloudinary)
        {
            _cloudinary = cloudinary;
        }
        public async Task<string> UploadImageAsync(IFormFile file)
        {
            if (file.Length <= 0) return null;

            await using var stream = file.OpenReadStream();
            var uploadParams = new ImageUploadParams
            {
                File = new FileDescription(file.FileName, stream),
                Folder = "cooking_course",
                Transformation = new Transformation().Crop("fill").Gravity("face")
            };

            var uploadResult = await _cloudinary.UploadAsync(uploadParams);
            return uploadResult.SecureUrl.AbsoluteUri;  // Trả về URL ảnh
        }

        public async Task<(string? Url, string? PublicId)> UploadImageWithPublicIdAsync(IFormFile file)
        {
            if (file.Length <= 0) return (null, null);

            await using var stream = file.OpenReadStream();
            var uploadParams = new ImageUploadParams
            {
                File = new FileDescription(file.FileName, stream),
                Transformation = new Transformation().Crop("fill").Gravity("face")
            };

            var uploadResult = await _cloudinary.UploadAsync(uploadParams);
            return (uploadResult.SecureUrl?.AbsoluteUri, uploadResult.PublicId);
        }

        public async Task DeleteImageAsync(string? publicId)
        {
            if (string.IsNullOrWhiteSpace(publicId)) return;

            await _cloudinary.DestroyAsync(new DeletionParams(publicId));
        }
    }
}
