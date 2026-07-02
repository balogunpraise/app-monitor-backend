using Core.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Application.Requests
{
    public class AddDatabaseConnectionRequest
    {
        public Guid ApplicationId { get; set; }
        public string Name { get; set; }
        public DatabaseProvider Provider { get; set; }
        public string ConnectionString { get; set; }
        public bool IsActive { get; set; }
    }
}
