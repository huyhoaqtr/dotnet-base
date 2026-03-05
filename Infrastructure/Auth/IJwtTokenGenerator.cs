using DotNetBase.Entities;

namespace DotNetBase.Auth;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user, out DateTime expiresAt);
}
