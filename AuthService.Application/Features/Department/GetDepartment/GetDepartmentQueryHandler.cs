using AuthService.Application.Common.Interfaces;
using AuthService.Application.Features.Department.CreateDepartment;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Application.Features.Department.GetDepartment;
public sealed class GetDepartmentQueryHandler : IRequestHandler<GetDepartmentQuery, DepartmentDto?>
{
    private readonly IAppDbContext _db;
    public GetDepartmentQueryHandler(IAppDbContext db)
    {
        _db = db;
    }
    public async Task<DepartmentDto?> Handle(GetDepartmentQuery request, CancellationToken cancellationToken)
    {
        var entity = await _db.Departments
            .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, cancellationToken);
        return entity?.Adapt<DepartmentDto>();
}
}
