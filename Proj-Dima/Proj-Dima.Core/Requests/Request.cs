using System;
using System.Collections.Generic;
using System.Text;

namespace Proj_Dima.Core.Requests
{
    public abstract class Request
    {
        public string UserId { get; set; } = string.Empty;
    }
}
