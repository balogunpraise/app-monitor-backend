using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Core.Application.Requests
{
    public class AssignPermissionsRequest
    {
        [Required]
        public Guid UserId { get; set; }

        public List<Guid> ApplicationIds { get; set; }
    }
}
