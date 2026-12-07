namespace WebAPI.Services
{
    public interface ITokenService
    {
        string GenerateTokenAsync(string email, string role,int id,string name);
    }
}
