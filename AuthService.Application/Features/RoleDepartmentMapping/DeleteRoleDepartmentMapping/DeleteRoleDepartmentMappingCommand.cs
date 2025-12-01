using AuthService.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Application.Features.RoleDepartmentMapping.DeleteRoleDepartmentMapping;
public sealed record DeleteRoleDepartmentMappingCommand(Guid Id) : IRequest<bool>;
public sealed class DeleteRoleDepartmentMappingCommandHandler : IRequestHandler<DeleteRoleDepartmentMappingCommand, bool>
{
    private readonly IAppDbContext _db;
    public DeleteRoleDepartmentMappingCommandHandler(IAppDbContext db)
    {
        _db = db;
    }
    public async Task<bool> Handle(DeleteRoleDepartmentMappingCommand request, CancellationToken cancellationToken)
    {
        var entity = await _db.RoleDepartmentMappings
            .FirstOrDefaultAsync(rdm => rdm.Id == request.Id, cancellationToken);
        if (entity == null)
        {
            throw new InvalidOperationException("Role department mapping not found");
        }
        _db.RoleDepartmentMappings.Remove(entity);
        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
