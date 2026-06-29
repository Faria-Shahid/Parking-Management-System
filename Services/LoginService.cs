using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

public class LoginService(IConfiguration configuration) : ILoginService
{
    public Task<LoginResponseDto> LoginAsync(LoginDto dto)
    {
        if (dto.Username != "admin" || dto.Password != "admin123")
            throw new UnauthorizedException("Invalid credentials.");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: configuration["Jwt:Issuer"],
            audience: configuration["Jwt:Audience"],
            claims: [new Claim(ClaimTypes.Name, dto.Username)],
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: credentials
        );

        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
        return Task.FromResult(new LoginResponseDto { Token = tokenString });
    }
}
