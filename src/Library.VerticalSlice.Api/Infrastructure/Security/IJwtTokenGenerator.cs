namespace Library.VerticalSlice.Api.Infrastructure.Security
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(int userId, string email, string role, JwtSettings jwtSettings);
    }
}
