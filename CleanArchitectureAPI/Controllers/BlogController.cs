using CleanArchitecture.Application.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitectureAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BlogController : ControllerBase
    {
        private readonly IBlogServices _blogServices;
        public BlogController(IBlogServices blogServices)
        {
            _blogServices = blogServices;

        }
        [HttpGet("GetAllItems")]
        public IActionResult GetAllItems()
        {
            var items = _blogServices.GetAllItem();
            return Ok(items);
        }
        [HttpPost("AddItem")]
        public IActionResult AddItem([FromBody] CleanArchitecture.Domain.Entities.Blog blog)
        {
            _blogServices.AddItem(blog);
            return Ok();
        }
    }
}
