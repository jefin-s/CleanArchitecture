using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using CleanArchitecture.Domain.Entities;

namespace CleanArchitecture.Infrastructure.Data
{
    public class BlogDbcontext : DbContext
    {
        public BlogDbcontext(DbContextOptions<BlogDbcontext> dbContextOptions) :
            base(dbContextOptions)
        { }

        public DbSet<Blog> Blogs{ get; set; }
    }
}
