using System;
using System.Linq;
using System.Threading.Tasks;
using StayHere.Application.Onboarding.Models;
using StayHere.Domain.Entities;
using StayHere.Domain.Repositories;

namespace StayHere.Application.Onboarding.Services;

public class OnboardingService : IOnboardingService
{
    /// <summary>Roles a user may grant themselves. Everything else (Admin, PropertyManager, ...) needs an Admin caller.</summary>
    public static readonly UserRole[] SelfServiceRoles = { UserRole.Tenant, UserRole.PropertyOwner };

    private readonly IUserRepository _userRepository;
    private readonly IPropertyOwnerRepository _propertyOwnerRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IWalletRepository _walletRepository;

    public OnboardingService(
        IUserRepository userRepository,
        IPropertyOwnerRepository propertyOwnerRepository,
        ICustomerRepository customerRepository,
        IWalletRepository walletRepository)
    {
        _userRepository = userRepository;
        _propertyOwnerRepository = propertyOwnerRepository;
        _customerRepository = customerRepository;
        _walletRepository = walletRepository;
    }

    /// <summary>Throws UnauthorizedAccessException unless the caller may grant <paramref name="role"/> to <paramref name="targetUserId"/>.</summary>
    public static void EnsureCanGrantRole(UserRole role, Guid targetUserId, Guid? callerUserId, bool callerIsAdmin)
    {
        if (callerIsAdmin) return;
        if (callerUserId != targetUserId)
            throw new UnauthorizedAccessException("You can only onboard your own account.");
        if (!SelfServiceRoles.Contains(role))
            throw new UnauthorizedAccessException($"The {role} role can only be assigned by an Admin.");
    }

    public async Task<OnboardUserResponse> OnboardUserAsync(OnboardUserRequest request, Guid? callerUserId, bool callerIsAdmin)
    {
        if (!Enum.TryParse<UserRole>(request.Role, true, out var roleEnum))
            throw new ArgumentException($"Invalid role: {request.Role}");

        EnsureCanGrantRole(roleEnum, request.UserId, callerUserId, callerIsAdmin);

        var user = await _userRepository.GetByIdAsync(request.UserId)
                   ?? throw new ArgumentException("User not found", nameof(request.UserId));

        // Roles are additive - a user can hold any number of them at once.
        if (!user.Roles.Contains(roleEnum))
        {
            user.Roles.Add(roleEnum);
            await _userRepository.UpdateAsync(user);
        }

        var profileId = await EnsureProfileAsync(user, roleEnum, request.FullName, request.Phone, request.Email);
        return new OnboardUserResponse(profileId, roleEnum.ToString(), "Onboarding successful");
    }

    /// <summary>Creates the role-specific profile if the role has one and it doesn't exist yet; returns its id.
    /// Roles without a separate profile entity (Admin, PropertyManager, CareTaker, Fundi) return the user id.</summary>
    public async Task<Guid> EnsureProfileAsync(User user, UserRole role, string? fullName, string? phone, string? email)
    {
        fullName = string.IsNullOrWhiteSpace(fullName) ? user.FullName : fullName;
        phone = string.IsNullOrWhiteSpace(phone) ? user.PhoneNumber : phone;
        email = string.IsNullOrWhiteSpace(email) ? user.Email : email;

        if (role == UserRole.PropertyOwner)
        {
            var existingOwner = await _propertyOwnerRepository.GetByUserIdAsync(user.Id);
            if (existingOwner != null) return existingOwner.Id;

            // PropertyOwner.Id intentionally mirrors the auth User.Id (1:1 relationship, no user
            // can hold more than one PropertyOwner profile).
            var ownerId = user.Id;
            var wallet = new Wallet
            {
                Id = Guid.NewGuid(),
                PropertyOwnerId = ownerId,
                Balance = 0,
                Currency = "KES",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            await _walletRepository.CreateAsync(wallet);

            await _propertyOwnerRepository.CreateAsync(new PropertyOwner
            {
                Id = ownerId,
                UserId = user.Id,
                FullName = fullName ?? string.Empty,
                Phone = phone ?? string.Empty,
                Email = email,
                WalletId = wallet.Id,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            });
            return ownerId;
        }

        if (role == UserRole.Tenant)
        {
            var existingTenant = await _customerRepository.GetByUserIdAsync(user.Id);
            if (existingTenant != null) return existingTenant.Id;

            var names = fullName?.Split(' ', 2) ?? new[] { "Tenant", "" };
            var customer = new Customer
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                FirstName = names[0],
                LastName = names.Length > 1 ? names[1] : "",
                DisplayName = fullName,
                Email = email,
                Phone = phone,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                AccountStatus = "Active"
            };
            await _customerRepository.AddAsync(customer);
            return customer.Id;
        }

        return user.Id;
    }
}
