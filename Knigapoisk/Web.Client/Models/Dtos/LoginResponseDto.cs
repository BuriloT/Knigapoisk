namespace Web.Client.Models.Dtos;

public class LoginResponseDto
{
    public string accessToken { get; set; } = "";
    public string refreshToken { get; set; } = "";
}