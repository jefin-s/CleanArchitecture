using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Domain.Entities
{
    public class Blog
    {
        public int Id { get; set; } 
        public string Title { get; set; }
        public string Content { get; set; }
        public string Imageurl { get; set; }

    }

}
