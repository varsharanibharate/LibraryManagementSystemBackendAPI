using LibraryManagementSystemBackendAPI.Models;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystemBackendAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginsController : ControllerBase
    {
        private readonly DataContext _dataContext;
        public LoginsController(DataContext dataContext)
        {
            _dataContext = dataContext;

        }

        [HttpPost]
        public async Task<ActionResult<Login>> PostLogin(Login login)
        {
            var userAuthStatus = "";

            var user = (from u in _dataContext.Users
                        where u.UserName == login.UserName
                        select u).FirstOrDefault();

            if (user == null)
            {
                userAuthStatus = "X";
            }
            else
            {

                if (user.Password == login.Password)
                {
                    userAuthStatus = "S";
                }
                else
                {
                    userAuthStatus = "F";
                }

            }

            return Ok(userAuthStatus);

        }


    }
}
