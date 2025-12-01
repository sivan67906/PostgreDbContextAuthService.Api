using AuthService.Application.Common.Interfaces;
using AuthService.Application.Features.PagePermissionMapping.CreatePagePermissionMapping;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Application.Features.PagePermissionMapping.GetAllPagePermissionMappings;
public sealed class GetAllPagePermissionMappingsQueryHandler : IRequestHandler<GetAllPagePermissionMappingsQuery, List<PagePermissionMappingDto>>
{
    private readonly IAppDbContext _db;
    public GetAllPagePermissionMappingsQueryHandler(IAppDbContext db)
    {
        _db = db;
    }
    public async Task<List<PagePermissionMappingDto>> Handle(GetAllPagePermissionMappingsQuery request, CancellationToken cancellationToken)
    {
        var entities = await _db.PagePermissionMappings
            .Where(x => !x.IsDeleted)
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
        return entities.Adapt<List<PagePermissionMappingDto>>();
}
}
