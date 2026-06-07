using Dapper.Contrib.Extensions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Blog.Models
{
    public class Category
    {
        [Table("[Category]")]
        public class Tag
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public int Slug { get; set; }      
        }
    }
}
