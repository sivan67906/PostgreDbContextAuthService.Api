using AuthService.Application.Common.Interfaces;
using AuthService.Application.Features.RolePermissionMapping.CreateRolePermissionMapping;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Application.Features.RolePermissionMapping.GetRolePermissionMapping;
public sealed class GetRolePermissionMappingQueryHandler : IRequestHandler<GetRolePermissionMappingQuery, RolePermissionMappingDto?>
{
    private readonly IAppDbContext _db;
    public GetRolePermissionMappingQueryHandler(IAppDbContext db)
    {
        _db = db;
    }
    public async Task<RolePermissionMappingDto?> Handle(GetRolePermissionMappingQuery request, CancellationToken cancellationToken)
    {
        var entity = await _db.RolePermissionMappings
            .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, cancellationToken);
        return entity?.Adapt<RolePermissionMappingDto>();
}
}
