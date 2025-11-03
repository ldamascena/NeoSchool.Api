using NeoSchool.Api.Features.Users;

namespace NeoSchool.Api.Features.Auth;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}
