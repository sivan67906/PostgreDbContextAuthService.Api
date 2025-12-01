using AuthService.Application.Common.Interfaces;
using AuthService.Application.Features.RolePermissionMapping.CreateRolePermissionMapping;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Application.Features.RolePermissionMapping.UpdateRolePermissionMapping;
public sealed class UpdateRolePermissionMappingCommandHandler : IRequestHandler<UpdateRolePermissionMappingCommand, RolePermissionMappingDto>
{
    private readonly IAppDbContext _db;
    public UpdateRolePermissionMappingCommandHandler(IAppDbContext db)
    {
        _db = db;
    }
    public async Task<RolePermissionMappingDto> Handle(UpdateRolePermissionMappingCommand request, CancellationToken cancellationToken)
    {
        var entity = await _db.RolePermissionMappings
            .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
        if (entity == null)
        {
            throw new InvalidOperationException($"RolePermissionMapping with ID {request.Id} not found");
        }
        // Check if new mapping already exists (if changing)
        if (entity.RoleId != request.RoleId || entity.PermissionId != request.PermissionId)
        {
            var exists = await _db.RolePermissionMappings
                .AnyAsync(x => x.RoleId == request.RoleId && x.PermissionId == request.PermissionId && x.Id != request.Id, cancellationToken);
            if (exists)
            {
                throw new InvalidOperationException("This role-permission mapping already exists");
            }
        }
        entity.RoleId = request.RoleId;
        entity.PermissionId = request.PermissionId;
        entity.IsActive = request.IsActive;
        entity.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
        return entity.Adapt<RolePermissionMappingDto>();
    }
}
