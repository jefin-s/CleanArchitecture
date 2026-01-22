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
    }
}
