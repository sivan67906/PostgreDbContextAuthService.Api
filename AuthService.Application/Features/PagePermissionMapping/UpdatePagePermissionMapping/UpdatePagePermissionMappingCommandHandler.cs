using AuthService.Application.Common.Interfaces;
using AuthService.Application.Features.PagePermissionMapping.CreatePagePermissionMapping;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Application.Features.PagePermissionMapping.UpdatePagePermissionMapping;
public sealed class UpdatePagePermissionMappingCommandHandler : IRequestHandler<UpdatePagePermissionMappingCommand, PagePermissionMappingDto>
{
    private readonly IAppDbContext _db;
    public UpdatePagePermissionMappingCommandHandler(IAppDbContext db)
    {
        _db = db;
    }
    public async Task<PagePermissionMappingDto> Handle(UpdatePagePermissionMappingCommand request, CancellationToken cancellationToken)
    {
        var entity = await _db.PagePermissionMappings
            .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
        if (entity == null)
        {
            throw new InvalidOperationException($"PagePermissionMapping with ID {request.Id} not found");
        }
        // Check if new mapping already exists (if changing)
        if (entity.PageId != request.PageId || entity.PermissionId != request.PermissionId)
        {
            var exists = await _db.PagePermissionMappings
                .AnyAsync(x => x.PageId == request.PageId && x.PermissionId == request.PermissionId && x.Id != request.Id, cancellationToken);
            if (exists)
            {
                throw new InvalidOperationException("This page-permission mapping already exists");
            }
        }
        entity.PageId = request.PageId;
        entity.PermissionId = request.PermissionId;
        entity.IsActive = request.IsActive;
        entity.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
        return entity.Adapt<PagePermissionMappingDto>();
    }
}
