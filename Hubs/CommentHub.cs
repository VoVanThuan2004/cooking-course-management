using Microsoft.AspNetCore.SignalR;

namespace CookingCourseAPI.Hubs
{
    public class CommentHub : Hub<ICommentClient>
    {
        public Task JoinBlog(int blogId)
        {
            ValidateBlogId(blogId);
            return Groups.AddToGroupAsync(Context.ConnectionId, GroupName(blogId));
        }

        public Task LeaveBlog(int blogId)
        {
            ValidateBlogId(blogId);
            return Groups.RemoveFromGroupAsync(Context.ConnectionId, GroupName(blogId));
        }

        public static string GroupName(int blogId) => $"blog-{blogId}";

        private static void ValidateBlogId(int blogId)
        {
            if (blogId <= 0)
            {
                throw new HubException("blogId không hợp lệ.");
            }
        }
    }
}