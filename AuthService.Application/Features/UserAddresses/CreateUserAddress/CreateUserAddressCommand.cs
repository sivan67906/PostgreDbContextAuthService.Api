namespace AuthService.Application.Features.UserAddresses.CreateUserAddress;

/// <summary>
/// Command to create a new user address
/// </summary>
public sealed record CreateUserAddressCommand(
    string UserId,
    string Line1,
    string? Line2,
    string City,
    string State,
    string PostalCode,
    string Country
) : IRequest<UserAddressDto>;