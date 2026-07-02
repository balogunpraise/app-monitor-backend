using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Application.Requests
{
    public class GetUsersRequest : RequestParams
    {
        public string Email { get; set; }
    }
}
