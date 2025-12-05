using Server.Services;
using Microsoft.AspNetCore.Mvc;

namespace ServerApi.Controllers.AppUser
{

    [Route("api/[controller]")]
    [ApiController]
    public class AppController : ControllerBase
    {
        #region Constructor
        private readonly IApp_User_Service           _userService;
        private readonly ILogger<AppController>      _loggerService;
        public AppController
        (
            IApp_User_Service userService, ILogger<AppController> loggerService
        )
        {
            _userService   = userService;
            _loggerService = loggerService;
        }
        #endregion
    }
}
