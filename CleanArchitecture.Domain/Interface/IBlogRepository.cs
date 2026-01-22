using CleanArchitecture.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Domain.Interface
{
    public interface IBlogRepository
    {
      
       
        List<Blog> GetAllItem();
        void AddItem(Blog blog);
        Blog getBlogbyId(int id);

        void update(Blog Updateblog);
        void delete(Blog deleteblog);

        
    }
}
