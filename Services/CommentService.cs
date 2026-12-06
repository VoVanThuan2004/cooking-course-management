using CookingCourseAPI.DTOs;
using CookingCourseAPI.Exceptions;
using CookingCourseAPI.Hubs;
using CookingCourseAPI.Models.Entities;
using CookingCourseAPI.Models.Responses;
using CookingCourseAPI.Repositories;
using CookingCourseAPI.Repositories.Interfaces;
using CookingCourseAPI.Services.Interfaces;
using CookingCourseAPI.Wrappers;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;

namespace CookingCourseAPI.Services
{
    public class CommentService : ICommentService
    {
        private readonly ICommentRepository _commentRepo;

        private readonly ICommentReportRepository _reportRepo;
        private readonly IBlogRepository _blogRepo;
        private readonly IUserRepository _userRepo;
        private readonly ICommentLikeRepository _commentLikeRepo;
        private readonly IHubContext<CommentHub, ICommentClient> _hub;
        private readonly ILogger<CommentService> _logger;

        public CommentService(ICommentRepository commentRepo,
            ICommentReportRepository reportRepo,
            IBlogRepository blogRepo,
            IUserRepository userRepo,
            ICommentLikeRepository commentLikeRepo,
            IHubContext<CommentHub, ICommentClient> hub,
            ILogger<CommentService> logger
        )
        {
            _commentRepo = commentRepo;

            _reportRepo = reportRepo;
            _blogRepo = blogRepo;
            _userRepo = userRepo;
            _commentLikeRepo = commentLikeRepo;
            _hub = hub;
            _logger = logger;
        }

        public async Task<CommentResponse> AddCommentAsync(int userId, CreateCommentDto dto)
        {
            // 1. Kiểm tra blog
            if (!await _blogRepo.ExistsAsync(dto.BlogId))
            {
                throw new NotFoundException("Blog không tồn tại");
            }

            // 2. Kiểm tra user
            var user = await _userRepo.GetByIdAsync(userId);
            if (user == null)
            {
                throw new NotFoundException("Người dùng không tồn tại");
            }

            // 3. Kiểm tra comment cha (nếu đây là comment reply)
            if (dto.ParentCommentId.HasValue)
            {
                var parent = await _commentRepo.GetByIdAsync(dto.ParentCommentId.Value);
                if (parent == null)
                {
                    throw new NotFoundException("Comment cha không tồn tại");
                }

                if (parent.BlogId != dto.BlogId)
                {
                    throw new BadRequestException("Bình luận cha không thuộc blog này");
                }

                if (parent.IsDeleted)
                {
                    throw new BadRequestException("Không thể trả lời bình luận đã bị xóa");
                }
            }

            // 4. Tạo mới comment
            var comment = new Comment
            {
                Content = dto.Content.Trim(),
                BlogId = dto.BlogId,
                UserId = userId,
                ParentCommentId = dto.ParentCommentId,
                CreatedAt = DateTime.UtcNow
            };

            await _commentRepo.AddAsync(comment);


            // 5. Dựng response từ dữ liệu đã có
            var commentResponse = new CommentResponse
            {
                Id = comment.Id,
                Content = comment.Content,
                BlogId = comment.BlogId,
                CreatedAt = comment.CreatedAt,
                UpdatedAt = null,
                IsDeleted = false,
                ParentCommentId = comment.ParentCommentId,

                UserId = user.Id,
                UserName = user.Name,
                UserAvatar = user.AvatarUrl,

                LikeCount = 0,
                IsLikedByCurrentUser = false,
                ReplyCount = 0,
                Replies = new List<CommentResponse>()
            };

            // 5. Gửi comment response qua websocket cho client
            await NotifyCommentAddedAsync(commentResponse);

            return commentResponse;
        }

        public async Task<CommentLikeResponse> ToggleLikeAsync(int userId, int commentId)
        {
            // 1. Kiểm tra comment
            var comment = await _commentRepo.GetByIdAsync(commentId);
            if (comment == null)
            {
                throw new NotFoundException("Comment không tồn tại");
            }

            bool isLiked;

            // Trường hợp 1: Đã like trước đó
            if (await _commentLikeRepo.IsLikedAsync(commentId, userId))
            {
                await _commentLikeRepo.RemoveLikeAsync(commentId, userId);
                isLiked = false;
            }
            else
            {
                await _commentLikeRepo.AddLikeAsync(commentId, userId);
                isLiked = true;
            }

            var likeCount = await _commentLikeRepo.CountLikesAsync(commentId);

            // Gửi comment like response qua websocket cho client
            await NotifyLikeChangedAsync(comment.BlogId, commentId, likeCount);

            return new CommentLikeResponse
            {
                CommentId = commentId,
                IsLiked = isLiked,
                LikeCount = likeCount
            };
        }


        public async Task<PagedResult<CommentResponse>> GetCommentsByBlogIdAsync(int blogId, int? currentUserId, int page, int pageSize)
        {
            // 1. Kiểm tra blog
            if (!await _blogRepo.ExistsAsync(blogId))
            {
                throw new NotFoundException("Blog không tồn tại");
            }

            // 2. Chuẩn hóa tham số một lần ở service
            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 50);


            // 2. Query lấy danh sách comments chính + kèm comment con
            var (comments, totalCount, replyCounts) = await _commentRepo.GetRootCommentsWithRepliesAsync(blogId, page, pageSize);

            // 3. Mapping data trả về
            return new PagedResult<CommentResponse>(
                comments.Select(c => MapToCommentResponse(c, currentUserId, replyCounts)).ToList(),
                totalCount,
                page,
                pageSize
            );
        }

        public async Task<PagedResult<CommentResponse>> GetRepliesAsync(
    int parentId, int? currentUserId, int page, int pageSize)
        {
            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 50);

            if (!await _commentRepo.ExistsAsync(parentId))
                throw new NotFoundException("Bình luận không tồn tại");

            var (replies, totalCount, replyCounts) = await _commentRepo.GetRepliesAsync(parentId, page, pageSize);

            var data = replies
                .Select(r => MapToCommentResponse(r, currentUserId, replyCounts))
                .ToList();

            return new PagedResult<CommentResponse>(data, totalCount, page, pageSize);
        }


        public async Task<ApiResponse<string>> ReportCommentAsync(CreateCommentReportDto dto)
        {
            var report = new CommentReport
            {
                CommentId = dto.CommentId,
                Reason = dto.Reason,
                UserId = dto.UserId,
                ReportedAt = DateTime.UtcNow
            };

            await _reportRepo.AddAsync(report);
            return new ApiResponse<string>(true, "Báo cáo bình luận thành công", null);
        }

        private async Task NotifyCommentAddedAsync(CommentResponse comment)
        {
            try
            {
                await _hub.Clients
                    .Group(CommentHub.GroupName(comment.BlogId))
                    .CommentAdded(comment);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Không thể broadcast CommentAdded cho blog {BlogId}", comment.BlogId);
            }
        }

        private async Task NotifyLikeChangedAsync(int blogId, int commentId, int likeCount)
        {
            try
            {
                await _hub.Clients
                    .Group(CommentHub.GroupName(blogId))
                    .LikeChanged(commentId, likeCount);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Không thể broadcast LikeChanged cho comment {CommentId}", commentId);
            }
        }

        private static CommentResponse MapToCommentResponse(Comment c, int? currentUserId, Dictionary<int, int> replyCounts, int replyPreviewCount = 3)
        {
            return new CommentResponse
            {
                Id = c.Id,
                Content = c.IsDeleted ? string.Empty : c.Content,
                BlogId = c.BlogId,
                CreatedAt = c.CreatedAt,
                UpdatedAt = c.UpdatedAt,
                IsDeleted = c.IsDeleted,
                ParentCommentId = c.ParentCommentId,

                // Comment đã xóa thì ẩn thông tin người viết
                UserId = c.IsDeleted ? null : c.UserId,
                UserName = c.IsDeleted ? null : c.User?.Name,
                UserAvatar = c.IsDeleted ? null : c.User?.AvatarUrl,

                LikeCount = c.Likes.Count,
                IsLikedByCurrentUser = currentUserId != null
                    && c.Likes.Any(l => l.UserId == currentUserId),

                // Số con thật trong DB (mọi comment đều có)
                ReplyCount = replyCounts.GetValueOrDefault(c.Id, 0),

                // Chỉ trả vài reply đầu, phần còn lại tải sau
                Replies = c.Replies
                    .Take(replyPreviewCount)
                    .Select(r => MapToCommentResponse(r, currentUserId, replyCounts))
                    .ToList()
            };
        }
    }

}
