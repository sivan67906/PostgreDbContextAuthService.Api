namespace AuthService.Application.Features.UserAccess.GetUserAccess;

/// <summary>
/// Query to get user access details
/// </summary>
public sealed record GetUserAccessQuery(Guid UserId) : IRequest<UserAccessDto>;

/// <summary>
/// DTO representing a user's access information
/// </summary>
public sealed record UserAccessDto(
    Guid UserId,
    string Email,
    List<string> Roles,
    List<string> Permissions,
    List<PageAccessDto> Pages
);

/// <summary>
/// DTO representing access details for a page
/// </summary>
public sealed record PageAccessDto(
    Guid PageId,
    string PageName,
    string PageUrl,
    List<string> Features
);