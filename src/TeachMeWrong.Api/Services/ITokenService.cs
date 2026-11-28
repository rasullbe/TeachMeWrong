using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using TeachMeWrong.Api.Configurations.Settings;
using TeachMeWrong.Api.Entities;
namespace TeachMeWrong.Api.Services;

public interface ITokenService
{
    (string Token, DateTimeOffset ExpiresAt) GenerateToken(User user);
}
