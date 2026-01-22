using CleanArchitecture.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Application.Interfaces
{
    public interface IBlogServices
    { 
        List<Blog> GetAllItem();
        void AddItem(Blog blog);
        Blog GetbyBlogId(int blogId);
        void UpdateBlog(int id, Blog updateblog);
        void DeleteBlog(int id);
    }
}
