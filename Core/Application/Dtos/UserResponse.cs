namespace Core.Application.Dtos
{
    public class CreateUserResponse
    {
        public Guid Id { get; set; }
        public string Email { get; set; }
    }

    public class GetUsersResponse
    {
        public Guid Id { get; set; }
        public string Email { get; set; }
    }
}
