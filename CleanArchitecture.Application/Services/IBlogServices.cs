using CleanArchitecture.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Application.Services
{
    public interface IBlogServices
    { 
        List<Blog> GetAllItem();
        void AddItem(Blog blog);
    }
}
