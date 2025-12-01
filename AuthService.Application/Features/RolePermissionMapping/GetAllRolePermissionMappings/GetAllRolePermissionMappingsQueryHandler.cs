using AuthService.Application.Common.Interfaces;
using AuthService.Application.Features.RolePermissionMapping.CreateRolePermissionMapping;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Application.Features.RolePermissionMapping.GetAllRolePermissionMappings;
public sealed class GetAllRolePermissionMappingsQueryHandler : IRequestHandler<GetAllRolePermissionMappingsQuery, List<RolePermissionMappingDto>>
{
    private readonly IAppDbContext _db;
    public GetAllRolePermissionMappingsQueryHandler(IAppDbContext db)
    {
        _db = db;
    }
    public async Task<List<RolePermissionMappingDto>> Handle(GetAllRolePermissionMappingsQuery request, CancellationToken cancellationToken)
    {
        var entities = await _db.RolePermissionMappings
            .Where(x => !x.IsDeleted)
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
        return entities.Adapt<List<RolePermissionMappingDto>>();
}
}
