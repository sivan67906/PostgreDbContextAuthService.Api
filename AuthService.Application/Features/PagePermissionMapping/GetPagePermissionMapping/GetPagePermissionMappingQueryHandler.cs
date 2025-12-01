using AuthService.Application.Common.Interfaces;
using AuthService.Application.Features.PagePermissionMapping.CreatePagePermissionMapping;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Application.Features.PagePermissionMapping.GetPagePermissionMapping;
public sealed class GetPagePermissionMappingQueryHandler : IRequestHandler<GetPagePermissionMappingQuery, PagePermissionMappingDto?>
{
    private readonly IAppDbContext _db;
    public GetPagePermissionMappingQueryHandler(IAppDbContext db)
    {
        _db = db;
    }
    public async Task<PagePermissionMappingDto?> Handle(GetPagePermissionMappingQuery request, CancellationToken cancellationToken)
    {
        var entity = await _db.PagePermissionMappings
            .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, cancellationToken);
        return entity?.Adapt<PagePermissionMappingDto>();
}
}
