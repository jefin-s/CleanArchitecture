using CleanArchitecture.Application.Interfaces;
using CleanArchitecture.Domain.Entities;
using CleanArchitecture.Domain.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Application.Services
{

    public class BlogService : IBlogServices
    {
        private readonly IBlogRepository _blogRepository;
        public BlogService(IBlogRepository repo) {
            _blogRepository = repo;
        }
          public List<Blog> GetAllItem()
        {
            return (_blogRepository.GetAllItem());
        }
        public void AddItem(Blog blog)
        {
            _blogRepository.AddItem(blog);


        }
        public Blog GetbyBlogId(int id)
        {
            var blog = _blogRepository.getBlogbyId(id);
            if (blog==null)
            {
                throw new Exception("item not found");
            }
            return blog;
        }
        public void UpdateBlog(int id,Blog updateblog)
        {
            var existing = _blogRepository.getBlogbyId(id);
            if (existing==null)
            {
                throw new Exception("Item is not found");
            }
            existing.Title = updateblog.Title;
            existing.Content = updateblog.Content;
            existing.Imageurl = updateblog.Imageurl;
            _blogRepository.update(existing);

        }
        public void DeleteBlog(int id) { 
             var blog=_blogRepository.getBlogbyId(id);
            if (blog == null)
            {
                throw new Exception("Item is not found");
            }
            _blogRepository.delete(blog);
        }
    }
}
