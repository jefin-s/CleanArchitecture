    using CleanArchitecture.Domain.Entities;
    using CleanArchitecture.Domain.Interface;
    using CleanArchitecture.Infrastructure.Data;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    namespace CleanArchitecture.Infrastructure.Repositories
    {
        public class BlogRepository : IBlogRepository

        {
            private readonly BlogDbcontext _blogdbcontext;
            public BlogRepository(BlogDbcontext blogDbcontext) { 
                _blogdbcontext = blogDbcontext;
            }
            public List<Blog> GetAllItem()

            {
                return (_blogdbcontext.Blogs.ToList());

            }
            public void AddItem(Blog blog)

            {
                _blogdbcontext.Blogs.Add(blog);
                _blogdbcontext.SaveChanges();
            }
            public Blog getBlogbyId(int id)
            {
                return _blogdbcontext.Blogs.FirstOrDefault(x => x.Id == id);
            }
            public void update(Blog updateblog)
        {
            _blogdbcontext.Blogs.Update(updateblog);
            _blogdbcontext.SaveChanges();

        }
        public void delete(Blog deleteblog)
        {
            _blogdbcontext.Blogs.Remove(deleteblog);
            _blogdbcontext.SaveChanges();

        }
        }
    }
