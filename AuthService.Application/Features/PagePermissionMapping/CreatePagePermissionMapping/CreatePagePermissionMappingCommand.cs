namespace AuthService.Application.Features.PagePermissionMapping.CreatePagePermissionMapping;

/// <summary>
/// Command to create a new page-permission mapping
/// </summary>
public sealed record CreatePagePermissionMappingCommand(
    Guid PageId,
    Guid PermissionId,
    bool IsActive = true
) : IRequest<PagePermissionMappingDto>;