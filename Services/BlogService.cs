using CookingCourseAPI;
using CookingCourseAPI.DTOs;
using CookingCourseAPI.Exceptions;
using CookingCourseAPI.Models.Entities;
using CookingCourseAPI.Models.Responses;
using CookingCourseAPI.Repositories.Interfaces;
using CookingCourseAPI.Services.Interfaces;
using CookingCourseAPI.Wrappers;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CookingCourseAPI.Services
{
    public class BlogService : IBlogService
    {
        private readonly IBlogRepository _blogRepo;
        private readonly PhotoService _photoService;

        public BlogService(IBlogRepository blogRepo, PhotoService photoService)
        {
            _blogRepo = blogRepo;
            _photoService = photoService;
        }

        public async Task<PagedResult<BlogResponse>> GetAllBlogsAsync(int page, int pageSize)
        {
            var total = await _blogRepo.CountAsync();
            var blogResponseList = await _blogRepo.GetPagedAsync(page, pageSize);

            return new PagedResult<BlogResponse>(blogResponseList, total, page, pageSize);
        }

        public async Task<BlogResponse> GetByIdAsync(int blogId)
        {
            var blog = await _blogRepo.GetByIdAsync(blogId);
            if (blog == null)
            {
                throw new NotFoundException("Blog không tồn tại.");
            }

            return MapToBlogResponse(blog);
        }

        public async Task<BlogResponse> CreateAsync(int userId, CreateBlogDto dto)
        {
            if (dto == null)
            {
                throw new BadRequestException("Dữ liệu blog không hợp lệ.");
            }

            if (string.IsNullOrWhiteSpace(dto.Title))
            {
                throw new BadRequestException("Tiêu đề blog không được để trống.");
            }

            if (string.IsNullOrWhiteSpace(dto.Content))
            {
                throw new BadRequestException("Nội dung blog không được để trống.");
            }

            string? imageUrl = null;
            string? imagePublicId = null;

            if (dto.Image != null)
            {
                (imageUrl, imagePublicId) = await _photoService.UploadImageWithPublicIdAsync(dto.Image);
                if (string.IsNullOrWhiteSpace(imageUrl) || string.IsNullOrWhiteSpace(imagePublicId))
                {
                    throw new BadRequestException("Upload ảnh blog thất bại.");
                }
            }

            var blog = new Blog
            {
                Title = dto.Title.Trim(),
                Content = dto.Content.Trim(),
                ImageUrl = imageUrl,
                ImagePublicId = imagePublicId,
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            };

            try
            {
                await _blogRepo.AddAsync(blog);
            }
            catch
            {
                await TryDeleteImageAsync(imagePublicId);
                throw;
            }

            return MapToBlogResponse(blog);
        }

        public async Task<BlogResponse> UpdateAsync(int userId, bool isAdmin, int blogId, UpdateBlogDto dto)
        {
            if (dto == null)
            {
                throw new BadRequestException("Dữ liệu cập nhật không hợp lệ.");
            }

            var blog = await _blogRepo.GetByIdAsync(blogId);
            if (blog == null)
            {
                throw new NotFoundException("Blog không tồn tại.");
            }

            if (blog.UserId != userId && !isAdmin)
            {
                throw new ForbiddenException("Bạn không có quyền cập nhật blog này.");
            }

            var oldImagePublicId = blog.ImagePublicId;
            string? newImagePublicId = null;

            if (!string.IsNullOrWhiteSpace(dto.Title))
            {
                blog.Title = dto.Title.Trim();
            }

            if (!string.IsNullOrWhiteSpace(dto.Content))
            {
                blog.Content = dto.Content.Trim();
            }

            if (dto.Image != null)
            {
                var (imageUrl, imagePublicId) = await _photoService.UploadImageWithPublicIdAsync(dto.Image);
                if (string.IsNullOrWhiteSpace(imageUrl) || string.IsNullOrWhiteSpace(imagePublicId))
                {
                    throw new BadRequestException("Upload ảnh blog thất bại.");
                }

                blog.ImageUrl = imageUrl;
                blog.ImagePublicId = imagePublicId;
                newImagePublicId = imagePublicId;
            }

            blog.UpdatedAt = DateTime.UtcNow;

            try
            {
                await _blogRepo.UpdateAsync(blog);
            }
            catch
            {
                await TryDeleteImageAsync(newImagePublicId);
                throw;
            }

            if (dto.Image != null
                && !string.IsNullOrWhiteSpace(oldImagePublicId)
                && oldImagePublicId != newImagePublicId)
            {
                await TryDeleteImageAsync(oldImagePublicId);
            }

            return MapToBlogResponse(blog);
        }

        public async Task DeleteAsync(int userId, bool isAdmin, int blogId)
        {
            var blog = await _blogRepo.GetByIdAsync(blogId);
            if (blog == null)
            {
                throw new NotFoundException("Blog không tồn tại.");
            }

            if (blog.UserId != userId && !isAdmin)
            {
                throw new ForbiddenException("Bạn không có quyền xóa blog này.");
            }

            var imagePublicId = blog.ImagePublicId;

            await _blogRepo.DeleteAsync(blog);

            if (!string.IsNullOrWhiteSpace(imagePublicId))
            {
                await TryDeleteImageAsync(imagePublicId);
            }
        }

        public async Task<ApiResponse<IEnumerable<Blog>>> GetBlogsByUserIdAsync(int userId)
        {
            var userBlogs = await _blogRepo.GetByUserIdAsync(userId);
            return new ApiResponse<IEnumerable<Blog>>(true, "Lấy danh sách blog của người dùng thành công.", userBlogs);
        }

        public async Task<ApiResponse<IEnumerable<Blog>>> SearchBlogsAsync(string keyword)
        {
            var result = await _blogRepo.SearchAsync(keyword);
            return new ApiResponse<IEnumerable<Blog>>(true, "Lấy danh sách blog thành công.", result);
        }

        public async Task<ApiResponse<string>> LikeBlogAsync(int blogId, int userId)
        {
            var blog = await _blogRepo.GetByIdAsync(blogId);
            if (blog == null)
            {
                return new ApiResponse<string>(false, "Blog không tồn tại.");
            }

            blog.Likes ??= new List<int>();

            if (blog.Likes.Contains(userId))
            {
                blog.Likes.Remove(userId);
                await _blogRepo.UpdateAsync(blog);
                return new ApiResponse<string>(true, "Đã bỏ thích blog.");
            }

            blog.Likes.Add(userId);
            await _blogRepo.UpdateAsync(blog);
            return new ApiResponse<string>(true, "Đã thích blog.");
        }

        public async Task<ApiResponse<int>> GetLikesCountAsync(int blogId)
        {
            var blog = await _blogRepo.GetByIdAsync(blogId);

            if (blog == null)
            {
                return new ApiResponse<int>
                {
                    Success = false,
                    Message = "Blog không tồn tại.",
                    Data = 0
                };
            }

            return new ApiResponse<int>
            {
                Success = true,
                Message = "Lấy số lượt thích thành công.",
                Data = blog.Likes?.Count ?? 0
            };
        }

        private static BlogResponse MapToBlogResponse(Blog blog)
        {
            return new BlogResponse
            {
                Id = blog.Id,
                Title = blog.Title,
                Content = blog.Content,
                ImageUrl = blog.ImageUrl,
                UserId = blog.UserId,
                CreatedAt = blog.CreatedAt,
                UpdatedAt = blog.UpdatedAt
            };
        }

        private async Task TryDeleteImageAsync(string? publicId)
        {
            if (string.IsNullOrWhiteSpace(publicId))
            {
                return;
            }

            try
            {
                await _photoService.DeleteImageAsync(publicId);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Blog image deletion failed: {ex.Message}");
            }
        }
    }
}
