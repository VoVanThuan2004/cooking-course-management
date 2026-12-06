using CookingCourseAPI.DTOs;
using CookingCourseAPI.Models.Entities;
using CookingCourseAPI.Models.Responses;
using CookingCourseAPI.Services;
using CookingCourseAPI.Wrappers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CookingCourseAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NewsController : ControllerBase
    {
        private readonly INewsService _service;

        public NewsController(INewsService service)
        {
            _service = service;
        }

        // GET: api/news
        [HttpGet]
        public async Task<ActionResult<PagedResult<NewsListItemResponse>>> GetAll(
            [FromQuery] int page = 1,
            [FromQuery] int size = 10
        )
        {
            var newsList = await _service.GetPagedNewsAsync(page, size);
            return Ok(
                ApiResponse<PagedResult<NewsListItemResponse>>.SuccessResponse(newsList, "Lấy danh sách tin tức thành công")
            );
        }

        // GET: api/news/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<News>> GetById(int id)
        {
            var news = await _service.GetNewsByIdAsync(id);
            if (news == null) return NotFound();
            return Ok(
                ApiResponse<News>.SuccessResponse(news, "Lấy danh sách tin tức thành công")
            );
        }

        // POST: api/news
        [HttpPost]
        [Authorize]
        public async Task<ActionResult<ApiResponse<News>>> Create([FromBody] NewsDto newsDto)
        {
            var newsCreated = await _service.CreateNewsAsync(newsDto);
            return StatusCode(StatusCodes.Status201Created,
                ApiResponse<News>.SuccessResponse(newsCreated, "Tạo tin tức thành công")
            );
        }

        // PUT: api/news/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<News>>> Update(int id, [FromBody] NewsDto newsDto)
        {
            var newsUpdated = await _service.UpdateNewsAsync(id, newsDto);
            return Ok(
                ApiResponse<News>.SuccessResponse(newsUpdated, "Cập nhật tin tức thành công")
            );
        }

        // DELETE: api/news/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteNewsAsync(id);

            return Ok(
                ApiResponse<object>.SuccessResponse(null, "Xóa tin tức thành công")
            );
        }
    }
}
