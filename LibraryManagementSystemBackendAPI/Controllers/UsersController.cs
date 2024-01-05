using LibraryManagementSystemBackendAPI.Models;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystemBackendAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
  //  [EnableCors("AllowOrigin")]
    public class UsersController : ControllerBase
    {
        private readonly DataContext _dataContext;
        public UsersController(DataContext dataContext)
        {
            _dataContext = dataContext;
        }

        // Get Method
        [HttpGet]
        public async Task<ActionResult<User>> GetUsers()
        {
            if (_dataContext == null)
                return NotFound();
            return Ok(await _dataContext.Users.ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetUser(int id)
        {
            var dbUser = await _dataContext.Users.FindAsync(id);
            if (dbUser == null)
                return NotFound();
            return dbUser;
        }
         
        //Post Method
        [HttpPost]

        public async Task<ActionResult<User>> PostUser(User user)
        {
            _dataContext.Users.Add(user);
            await _dataContext.SaveChangesAsync();
            return Ok(await _dataContext.Users.ToListAsync());
        }

        //Put Method
        [HttpPut]

        public async Task<ActionResult<User>> UpdateBook(User user)
        {
            var dbUser = await _dataContext.Users.FindAsync(user.Id);
            if (dbUser == null)
                return NotFound();
            dbUser.FirstName = user.FirstName;
            dbUser.LastName = user.LastName;
            dbUser.ContactNumber = user.ContactNumber;
            dbUser.Email = user.Email;
            dbUser.Password = user.Password;
            await _dataContext.SaveChangesAsync();
            return Ok(await _dataContext.Users.ToListAsync());
        }

        //Delete Method
        [HttpDelete]

        public async Task<ActionResult<User>> DeleteUser(int id)
        {
            var dbUser = await _dataContext.Users.FindAsync(id);
            if (dbUser == null)
                return NotFound();
            _dataContext.Users.Remove(dbUser);
            await _dataContext.SaveChangesAsync();

            return Ok(await _dataContext.Users.ToListAsync());
        }
    }
}
