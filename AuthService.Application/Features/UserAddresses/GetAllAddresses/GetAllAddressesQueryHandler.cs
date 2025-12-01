using AuthService.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Application.Features.UserAddresses.GetAllAddresses;
public class GetAllAddressesQueryHandler : IRequestHandler<GetAllAddressesQuery, List<AllAddressItemDto>>
{
    private readonly IAppDbContext _db;
    public GetAllAddressesQueryHandler(IAppDbContext db)
    {
        _db = db;
    }
    public async Task<List<AllAddressItemDto>> Handle(GetAllAddressesQuery request, CancellationToken cancellationToken)
    {
        return await _db.UserAddresses
    .AsNoTracking()
    .Select(a => new AllAddressItemDto
    {

        Id = a.Id.ToString(),
        UserId = a.UserId.ToString(),
        Email = a.User != null ? a.User.Email ?? string.Empty : string.Empty,
        Line1 = a.Line1,
        City = a.City
    })
            .ToListAsync(cancellationToken);
}
}
