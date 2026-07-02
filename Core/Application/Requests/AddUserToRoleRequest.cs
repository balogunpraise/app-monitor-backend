using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Core.Application.Requests
{
    public class AddUserRequest
    {
        [Required]
        public string Email { get; set; }
    }


    public class AddUserToRoleRequest
    {
        [Required]
        public Guid UserId { get; set; }
        [Required]
        public string Role { get; set; }
    }
}
