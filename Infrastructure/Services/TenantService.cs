using Core.Application.Dtos;
using Core.Application.Interfaces.ServiceAbstractions;
using Core.Application.Requests;
using Core.Domain.Entities.Tenancy;
using Finbuckle.MultiTenant.Abstractions;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services
{
    public class TenantService(TenantStoreDbContext context,
        ILogger<TenantService> logger) : ITenantService
    {
        private readonly TenantStoreDbContext _context = context;
        private readonly ILogger<TenantService> _logger = logger;


        public async Task<ApiResponse<string>> CreateTenant(CreateTenantRequest request) 
        {
            var tenantExist = await _context.TenantInfo
                .Where(x => x.Id == request.Id).FirstOrDefaultAsync();
            if (tenantExist is not null)
            {
                return ApiResponse<string>.Failure("Tenant already exists");
            }
            var tenantInfo = new AppTenantInfo 
            { 
                Id = request.Id,
                Identifier = request.Identifier,
                Name = request.Name,
                ConnectionString = request.ConnectionString,
            };
            var res = await _context.TenantInfo.AddAsync(tenantInfo);
            await _context.SaveChangesAsync();
            return ApiResponse<string>.Success(res.Entity.Id);
        }
    }
}
