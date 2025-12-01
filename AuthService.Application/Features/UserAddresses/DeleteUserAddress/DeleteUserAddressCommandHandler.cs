using AuthService.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Application.Features.UserAddresses.DeleteUserAddress;
public class DeleteUserAddressCommandHandler : IRequestHandler<DeleteUserAddressCommand, bool>
{
    private readonly IAppDbContext _db;
    public DeleteUserAddressCommandHandler(IAppDbContext db)
    {
        _db = db;
    }
    public async Task<bool> Handle(DeleteUserAddressCommand request, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(request.Id, out var id) || !Guid.TryParse(request.UserId, out var userId))
        {
            throw new ArgumentException("Invalid id");
        }
        var entity = await _db.Set<UserAddress>()
            .Where(x => x.Id == id && x.UserId == userId)
            .FirstOrDefaultAsync(cancellationToken);
        if (entity == null)
        {
            return false;
        }
        _db.Set<UserAddress>().Remove(entity);
        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
