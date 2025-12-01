using AuthService.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Application.Features.RolePermissionMapping.DeleteRolePermissionMapping;
public sealed class DeleteRolePermissionMappingCommandHandler : IRequestHandler<DeleteRolePermissionMappingCommand, bool>
{
    private readonly IAppDbContext _db;
    public DeleteRolePermissionMappingCommandHandler(IAppDbContext db)
    {
        _db = db;
    }
    public async Task<bool> Handle(DeleteRolePermissionMappingCommand request, CancellationToken cancellationToken)
    {
        var entity = await _db.RolePermissionMappings
            .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
        if (entity == null)
        {
            return false;
        }
        _db.RolePermissionMappings.Remove(entity);
        await _db.SaveChangesAsync(cancellationToken);
        return true;
}
}
