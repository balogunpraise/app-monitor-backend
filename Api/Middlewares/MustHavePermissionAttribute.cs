using Microsoft.AspNetCore.Mvc;

namespace Api.Middlewares
{
    public class MustHavePermissionAttribute : TypeFilterAttribute
    {
        public MustHavePermissionAttribute(string permission, string role = null) : base(typeof(PermissionAuthorizationFilter))
        {
            Arguments = new object[] { permission, role ?? string.Empty };
        }
    }
}
