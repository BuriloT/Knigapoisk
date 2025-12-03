using System.Security.Claims;
using Application.Auth;
using Application.Profile.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Web.Api.Controllers;

[ApiController]
[Route("api/user")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> GetMyProfile()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var profile = await _userService.GetProfileAsync(userId);

        if (profile == null)
            return NotFound();
        
        if (!string.IsNullOrWhiteSpace(profile.AvatarUrl))
        {
            profile.AvatarUrl = $"{Request.Scheme}://{Request.Host}/{profile.AvatarUrl.TrimStart('/')}";
        }

        return Ok(profile);
    }

    [Authorize]
    [HttpPut("me")]
    public async Task<IActionResult> UpdateMyProfile(UpdateUserProfileDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var result = await _userService.UpdateProfileAsync(userId, dto);

        if (result == UpdateProfileResult.NotFound)
            return NotFound("User not found");

        if (result == UpdateProfileResult.DuplicateUserName)
            return Conflict("Username уже занят");

        return Ok();
    }

    [HttpGet("{userId}")]
    public async Task<IActionResult> GetPublicProfile(string userId)
    {
        var profile = await _userService.GetProfileAsync(userId);

        if (profile == null)
            return NotFound();
        
        if (!string.IsNullOrWhiteSpace(profile.AvatarUrl))
        {
            profile.AvatarUrl = $"{Request.Scheme}://{Request.Host}/{profile.AvatarUrl.TrimStart('/')}";
        }

        return Ok(profile);
    }
    
    [Authorize]
    [HttpPost("me/avatar")]
    public async Task<IActionResult> UploadAvatar(IFormFile file)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var path = await _userService.UpdateAvatarAsync(userId, file);

        if (path == null) return BadRequest("Ошибка загрузки файла");

        var url = $"{Request.Scheme}://{Request.Host}/{path.Replace("\\","/")}";
        return Ok(url);
    }
}
