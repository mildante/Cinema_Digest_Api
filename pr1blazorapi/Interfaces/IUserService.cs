using Microsoft.AspNetCore.Mvc;
using pr1blazorapi.Requests;

namespace pr1blazorapi.Interfaces
{
    public interface IUserService
    {
        Task<IActionResult> RegistrationUser(CreateNewUser userModel);
        Task<IActionResult> AuthUser(AuthUser authUserModel);
        Task<IActionResult> GetAllUser();
        Task<IActionResult> CreateNewUser(CreateNewUser userModel);
        Task<IActionResult> UpdateUser(UpdateUser userModel);
        Task<IActionResult> DeleteUser(int user_id);

    }
}
