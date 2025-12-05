using Server.Domains;
using Server.Repositories;
namespace Server.Services;

public class App_User_Service:Base_Service<App_User>, IApp_User_Service
{
    private readonly IApp_User_Repo           _repo;
    private readonly IJwt_Service             _jwtService;
    private readonly Password_Hashing_Service _hasherService;
    public App_User_Service
    (
        IApp_User_Repo repo, IJwt_Service jwt, Password_Hashing_Service hasher
    ) : base(repo)
    {
        _repo          = repo;
        _jwtService    = jwt;
        _hasherService = hasher;

    }

    // --------------------------
    // REGISTER
    // --------------------------
    public async Task<App_User> Register(RegisterDto dto)
    {
        // Check if email exists using predicate (repo already has Find)
        var existingUser = await _repo.Find(x => x.Email == dto.Email);

        if (existingUser != null)
            throw new Exception("Email already registered.");

        var user = new App_User
        {
            Email        = dto.Email,
            FullName     = dto.FullName,
            PasswordHash = _hasher.HashPassword(dto.Password),
            CreatedAt    = DateTime.UtcNow
        };

        await _repo.Add(user);
        await _repo.Save();

        return user;
    }

    // --------------------------
    // LOGIN
    // --------------------------
    public async Task<string> Login(LoginDto dto)
    {
        var user = await _repo.Find(x => x.Email == dto.Email);

        if (user == null)
            throw new Exception("Invalid email or password.");

        if (!_hasher.VerifyPassword(dto.Password, user.PasswordHash))
            throw new Exception("Invalid email or password.");

        return _jwt.GenerateToken(user);
    }

}