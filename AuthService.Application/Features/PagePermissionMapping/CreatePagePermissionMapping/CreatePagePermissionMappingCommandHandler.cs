using AuthService.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Application.Features.PagePermissionMapping.CreatePagePermissionMapping;
public sealed class CreatePagePermissionMappingCommandHandler : IRequestHandler<CreatePagePermissionMappingCommand, PagePermissionMappingDto>
{
    private readonly IAppDbContext _db;
    public CreatePagePermissionMappingCommandHandler(IAppDbContext db)
    {
        _db = db;
    }
    public async Task<PagePermissionMappingDto> Handle(CreatePagePermissionMappingCommand request, CancellationToken cancellationToken)
    {
        // Check if mapping already exists
        var exists = await _db.PagePermissionMappings
            .AnyAsync(x => x.PageId == request.PageId && x.PermissionId == request.PermissionId, cancellationToken);
        if (exists)
        {
            throw new InvalidOperationException("This page-permission mapping already exists");
        }
        var entity = new Domain.Entities.PagePermissionMapping
        {
            PageId = request.PageId,
            PermissionId = request.PermissionId,
            IsActive = request.IsActive
        };
        _db.PagePermissionMappings.Add(entity);
        await _db.SaveChangesAsync(cancellationToken);
        return entity.Adapt<PagePermissionMappingDto>();
}


}