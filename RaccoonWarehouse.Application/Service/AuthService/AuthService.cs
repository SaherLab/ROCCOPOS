using RaccoonWarehouse.Core.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace RaccoonWarehouse.Application.Service.AuthService
{
    
    public class AuthService: IAuthService
    {
        public IUOW _uOW { get; set; }

        public AuthService(IUOW uOW)
        {
            _uOW = uOW;
     
        }

        public async Task<bool> AuthenticateAsync(string username, string password)
        {
            // Example authentication logic
            var user = await _uOW.Users.GetAllWithFilteringAndInclude(u=>u.PhoneNumber==username || u.Name==username);

            if (user == null)
            {
                return false;
            }
            // Here you would normally hash the password and compare
            if (user.FirstOrDefault().Password == password)
            {
                return true;
            }
            return false;
        }

    }
    public interface IAuthService
    {
        Task<bool> AuthenticateAsync(string username, string password);
    }
}
