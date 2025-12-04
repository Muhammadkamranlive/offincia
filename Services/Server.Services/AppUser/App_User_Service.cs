using Server.Domains;
using Server.Repositories;

namespace Server.Services;

public class App_User_Service:Base_Service<App_User>, IApp_User_Service
{
    private readonly IApp_User_Repo _repo;
    public App_User_Service(IApp_User_Repo repo):base(repo)
    {
        _repo = repo;
    }
}