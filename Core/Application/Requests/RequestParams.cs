using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Application.Requests
{
    public class RequestParams
    {
        public int PageSize { get; set; } = 20;
        public int CurrentPage { get; set; } = 1;
    }
}
