using AuthService.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Application.Features.UserAddresses.GetUserAddresses;
public class GetUserAddressesQueryHandler : IRequestHandler<GetUserAddressesQuery, List<UserAddressListItemDto>>
{
    private readonly IAppDbContext _db;
    public GetUserAddressesQueryHandler(IAppDbContext db)
    {
        _db = db;
    }
    public async Task<List<UserAddressListItemDto>> Handle(GetUserAddressesQuery request, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(request.UserId, out var userId))
        {
            throw new ArgumentException("Invalid user id");
        }
        return await _db.UserAddresses
            .Where(x => x.UserId == userId)
            .Select(x => new UserAddressListItemDto
            {
                Id = x.Id.ToString(),
                Line1 = x.Line1,
                Line2 = x.Line2,
                City = x.City,
                State = x.State,
                PostalCode = x.PostalCode,
                Country = x.Country
            })
            .ToListAsync(cancellationToken);
}
}
