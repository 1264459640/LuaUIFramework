
using System.Threading.Tasks;
using API.UserAuth;
using UnityEngine;

namespace Modules.UserAuth
{
    public class AuthService : IAuthService
    {
        public async Task<bool> Login(string username)
        {
            Debug.Log("Login");
            await Task.Delay(3000);
            if (string.IsNullOrEmpty(username))
            {
                return false;
            }
            if (username == "admin")
            {
                return true;
            }
            return false;
        }
    }
}