using AuthService.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Application.Features.PagePermissionMapping.DeletePagePermissionMapping;
public sealed class DeletePagePermissionMappingCommandHandler : IRequestHandler<DeletePagePermissionMappingCommand, bool>
{
    private readonly IAppDbContext _db;
    public DeletePagePermissionMappingCommandHandler(IAppDbContext db)
    {
        _db = db;
    }
    public async Task<bool> Handle(DeletePagePermissionMappingCommand request, CancellationToken cancellationToken)
    {
        var entity = await _db.PagePermissionMappings
            .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
        if (entity == null)
        {
            return false;
        }
        _db.PagePermissionMappings.Remove(entity);
        await _db.SaveChangesAsync(cancellationToken);
        return true;
}
}
