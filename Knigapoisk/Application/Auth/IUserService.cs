using Application.Profile.Dto;
using Microsoft.AspNetCore.Http;

namespace Application.Auth;

public interface IUserService
{
    Task<UserProfileDto?> GetProfileAsync(string userId);
    Task<UpdateProfileResult> UpdateProfileAsync(string userId, UpdateUserProfileDto dto);
    Task<string?> UpdateAvatarAsync(string userId, IFormFile file);
}