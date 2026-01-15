using TodoApp.Application.ViewModels;

namespace TodoApp.Application.Services;

public interface IUserService
{
    Task<UserProfileResponse?> GetProfileAsync(int userId, CancellationToken cancellationToken = default);
    Task<UserProfileResponse> UpdateProfileAsync(int userId, UpdateProfileRequest request, CancellationToken cancellationToken = default);
}

