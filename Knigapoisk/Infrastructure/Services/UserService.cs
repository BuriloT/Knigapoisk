using Application.Auth;
using Application.Books;
using Application.Profile.Dto;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class UserService : IUserService
{
    private readonly UserManager<User> _userManager;
    private readonly ApplicationDbContext _context;
    private readonly IFileStorageService _storage;

    public UserService(ApplicationDbContext context, IFileStorageService storage, UserManager<User> userManager)
    {
        _userManager = userManager;
        _context = context;
        _storage = storage;
    }

    public async Task<UserProfileDto?> GetProfileAsync(string userId)
    {
        var user = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
            return null;
        
        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault() ?? "User";

        return new UserProfileDto
        {
            Id = user.Id,
            UserName = user.UserName,
            AvatarUrl = user.AvatarUrl,
            CreatedAt = user.CreatedAt,
            Email = user.Email!,
            Role = role,
            CommentsCount = await _context.BookComments.CountAsync(c => c.UserId == userId),
            RatingsCount = await _context.BookRatings.CountAsync(r => r.UserId == userId)
        };
    }

    public async Task<UpdateProfileResult> UpdateProfileAsync(string userId, UpdateUserProfileDto dto)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null) return UpdateProfileResult.NotFound;

        if (!string.IsNullOrWhiteSpace(dto.UserName))
        {
            var exists = await _context.Users.AnyAsync(u => u.UserName == dto.UserName && u.Id != userId);
            if (exists) return UpdateProfileResult.DuplicateUserName;

            user.UserName = dto.UserName;
        }

        await _context.SaveChangesAsync();
        return UpdateProfileResult.Success;
    }
    
    public async Task<string?> UpdateAvatarAsync(string userId, IFormFile file)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null || file.Length == 0)
            return null;
        
        if (!string.IsNullOrWhiteSpace(user.AvatarUrl))
            _storage.DeleteFile(user.AvatarUrl);
        
        var path = await _storage.SaveFileAsync(file, "avatars");
        user.AvatarUrl = path;
        
        await _context.SaveChangesAsync();

        return path;
    }
}