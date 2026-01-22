    using CleanArchitecture.Application.Services;
    using CleanArchitecture.Domain.Entities;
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
                return Ok("New item is added successfully added");
            }
            [HttpGet("{id}")]
            public IActionResult getBlogbyId(int blogId)
            {
                 var blogs=_blogServices.GetbyBlogId(blogId);
                    return Ok(blogs);
            
            }

            [HttpPut("{id}")]
            public IActionResult UpdateField(int id,Blog updateblog)
            {
                _blogServices.UpdateBlog(id, updateblog);
                return Ok("successfully Updated");

            }
            [HttpDelete("{id}")]
            public IActionResult DeleteField(int id) { 
                _blogServices.DeleteBlog(id);
                return Ok("Item deleted successfully");


            }
        }
    }
