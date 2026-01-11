using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace API.UserAuth
{
    public interface IAuthService
    {
        Task<bool> Login(string username);
    }
}