using StayHere.Application.Onboarding.Models;
using StayHere.Domain.Entities;

namespace StayHere.Application.Onboarding.Services;

public interface IOnboardingService
{
    /// <summary>Adds the role (roles are additive) and provisions its profile. Non-admin callers may only
    /// onboard themselves, and only into self-service roles; violations throw UnauthorizedAccessException.</summary>
    Task<OnboardUserResponse> OnboardUserAsync(OnboardUserRequest request, Guid? callerUserId, bool callerIsAdmin);

    Task<Guid> EnsureProfileAsync(User user, UserRole role, string? fullName, string? phone, string? email);
}
