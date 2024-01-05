/*using LibraryManagementSystemBackendAPI.Models;

namespace LibraryManagementSystemBackendAPI.Utils
{
    public class LoginUtils 
    {
        private readonly DataContext _dataContext;
        public LoginUtils(DataContext dataContext)
        {
            _dataContext = dataContext;
        }

        public String userValidation(String userName, String password) {
            var userAuthStatus = "";


                var user = (from u in _dataContext.Users
                               where u.UserName == userName
                            select u).Single();

            if (user == null)
            {
                userAuthStatus = "X";
            }
            else {

                if (user.Password == password)
                {
                    userAuthStatus = "S";
                }
                else { 
                    userAuthStatus = "F";
                }

            }

            return userAuthStatus;
        }   
    
    }
}
*/