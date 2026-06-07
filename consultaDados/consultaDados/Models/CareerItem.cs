using System;
using System.Collections.Generic;
using System.Text;

namespace consultaDados.Models
{
    public class CareerItem
    {
        public  Guid Id { get; set; }
        public string Title { get; set; }
        public Course course { get; set; }
    }
}
