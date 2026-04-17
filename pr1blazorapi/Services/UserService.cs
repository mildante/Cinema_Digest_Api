using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pr1blazorapi.Data;
using pr1blazorapi.Interfaces;
using pr1blazorapi.Models;
using pr1blazorapi.Requests;

namespace pr1blazorapi.Services
{
    public class UserService : IUserService
    {
        private readonly ContextDb _ContextDb;

        public UserService(ContextDb ContextDb)
        {
            _ContextDb = ContextDb;
        }

        public async Task<IActionResult> RegistrationUser(CreateNewUser userModel)
        {
            var isEmailUnique = await _ContextDb.Users.AnyAsync(x => x.email == userModel.email);

            if (!isEmailUnique)
                return new OkObjectResult(new { status = false });

            var newUser = new User()
            {
                name = userModel.name,
                email = userModel.email,
                password = userModel.password,
                description = userModel.description,
                id_role = 2
            };

            await _ContextDb.AddAsync(newUser);
            await _ContextDb.SaveChangesAsync();

            return new OkObjectResult(new
            {
                status = true
            });

        }

        public async Task<IActionResult> AuthUser(AuthUser authUserModel)
        {
            var user = await _ContextDb.Users.FirstOrDefaultAsync(x => x.email == authUserModel.email && x.password == authUserModel.password);

            if (user == null)
                return new OkObjectResult(new { status = false });

            return new OkObjectResult(new
            {
                status = true,
                user = user
            });
        }

        public async Task<IActionResult> GetAllUser()
        {
            var listUser = await _ContextDb.Users.ToListAsync();

            return new OkObjectResult(new
            {
                status = true,
                list = listUser
            });
        }

        public async Task<IActionResult> CreateNewUser(CreateNewUser userModel)
        {
            var newUser = new User()
            {
                name = userModel.name,
                email = userModel.email,
                password = userModel.password,
                description = userModel.description,
                id_role = 2
            };

            await _ContextDb.AddAsync(newUser);
            await _ContextDb.SaveChangesAsync();

            return new OkObjectResult(new
            {
                status = true
            });
        }

        public async Task<IActionResult> UpdateUser(UpdateUser userModel)
        {
            var user = await _ContextDb.Users.FirstOrDefaultAsync(x => x.id_user == userModel.id_user);
            if (user == null)
                return new OkObjectResult(new { status = false });

            user.name = userModel.name;
            user.email = userModel.email;
            user.password = userModel.password;
            user.description = userModel.description;

            _ContextDb.Update(user);
            await _ContextDb.SaveChangesAsync();

            return new OkObjectResult(new
            {
                status = true
            });
        }

        public async Task<IActionResult> DeleteUser(int user_id)
        {
            var user = await _ContextDb.Users.FirstOrDefaultAsync(x => x.id_user == user_id);

            if (user == null)
                return new OkObjectResult(new { status = false });

            if (user.id_role == 1)
                return new OkObjectResult(new { status = false });

            _ContextDb.Remove(user);
            await _ContextDb.SaveChangesAsync();

            return new OkObjectResult(new
            {
                status = true
            });

        }
    }
}
