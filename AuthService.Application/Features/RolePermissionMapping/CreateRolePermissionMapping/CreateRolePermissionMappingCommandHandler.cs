using AuthService.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Application.Features.RolePermissionMapping.CreateRolePermissionMapping;
public sealed class CreateRolePermissionMappingCommandHandler : IRequestHandler<CreateRolePermissionMappingCommand, RolePermissionMappingDto>
{
    private readonly IAppDbContext _db;
    public CreateRolePermissionMappingCommandHandler(IAppDbContext db)
    {
        _db = db;
    }
    public async Task<RolePermissionMappingDto> Handle(CreateRolePermissionMappingCommand request, CancellationToken cancellationToken)
    {
        // Check if mapping already exists
        var exists = await _db.RolePermissionMappings
            .AnyAsync(x => x.RoleId == request.RoleId && x.PermissionId == request.PermissionId, cancellationToken);
        if (exists)
        {
            throw new InvalidOperationException("This role-permission mapping already exists");
        }
        var entity = new Domain.Entities.RolePermissionMapping
        {
            RoleId = request.RoleId,
            PermissionId = request.PermissionId,
            IsActive = request.IsActive
        };
        _db.RolePermissionMappings.Add(entity);
        await _db.SaveChangesAsync(cancellationToken);
        return entity.Adapt<RolePermissionMappingDto>();
}


}