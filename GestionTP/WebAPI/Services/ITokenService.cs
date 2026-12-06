namespace WebAPI.Services
{
    public interface ITokenService
    {
        string GenerateTokenAsync(string email, string password);
    }
}
