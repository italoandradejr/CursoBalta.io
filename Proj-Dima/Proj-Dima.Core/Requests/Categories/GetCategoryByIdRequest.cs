using System;
using System.Collections.Generic;
using System.Text;

namespace Proj_Dima.Core.Requests.Categories
{
    public class GetCategoryByIdRequest : Request
    {
        public long Id { get; set; }
    }
}
