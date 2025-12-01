namespace AuthService.Application.Features.UserAddresses.UpdateUserAddress;

/// <summary>
/// Command to update a user's address
/// </summary>
public sealed record UpdateUserAddressCommand(
    string Id,
    string UserId,
    string Line1,
    string? Line2,
    string City,
    string State,
    string PostalCode,
    string Country
) : IRequest<bool>;