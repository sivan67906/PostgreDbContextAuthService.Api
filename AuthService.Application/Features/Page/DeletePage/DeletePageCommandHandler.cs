using AuthService.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Application.Features.Page.DeletePage;
public sealed class DeletePageCommandHandler : IRequestHandler<DeletePageCommand, bool>
{
    private readonly IAppDbContext _db;
    public DeletePageCommandHandler(IAppDbContext db)
    {
        _db = db;
    }
    public async Task<bool> Handle(DeletePageCommand request, CancellationToken cancellationToken)
    {
        var entity = await _db.Pages
            .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, cancellationToken);
        if (entity == null)
        {
            return false;
        }
        entity.IsDeleted = true;
        entity.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
        return true;
}
}
