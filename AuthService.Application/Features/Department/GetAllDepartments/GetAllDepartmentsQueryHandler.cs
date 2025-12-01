using AuthService.Application.Common.Interfaces;
using AuthService.Application.Features.Department.CreateDepartment;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Application.Features.Department.GetAllDepartments;
public sealed class GetAllDepartmentsQueryHandler : IRequestHandler<GetAllDepartmentsQuery, List<DepartmentDto>>
{
    private readonly IAppDbContext _db;
    public GetAllDepartmentsQueryHandler(IAppDbContext db)
    {
        _db = db;
    }
    public async Task<List<DepartmentDto>> Handle(GetAllDepartmentsQuery request, CancellationToken cancellationToken)
    {
        var entities = await _db.Departments
            .Where(x => !x.IsDeleted)
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
        return entities.Adapt<List<DepartmentDto>>();
}
}
