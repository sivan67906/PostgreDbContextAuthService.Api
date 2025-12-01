namespace AuthService.Application.Features.PagePermissionMapping.CreatePagePermissionMapping;

/// <summary>
/// Data transfer object for page-permission mapping
/// </summary>
public sealed record PagePermissionMappingDto(
    Guid Id,
    Guid PageId,
    Guid PermissionId,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);