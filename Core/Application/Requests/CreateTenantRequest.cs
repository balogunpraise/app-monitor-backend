namespace Core.Application.Requests
{
    public class CreateTenantRequest
    {
        public string Name { get; set; }
        public string Id { get; set; }
        public string ConnectionString { get; set; }
        public string Identifier { get; set; }
    }
}
