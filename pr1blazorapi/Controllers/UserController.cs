using Microsoft.AspNetCore.Mvc;
using pr1blazorapi.Interfaces;
using pr1blazorapi.Requests;

namespace pr1blazorapi.Controllers
{
    public class UserController : Controller
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost]
        [Route("registration")]
        public async Task<IActionResult> RegistrationUser(CreateNewUser newUser)
        {
            return await _userService.RegistrationUser(newUser);
        }

        [HttpPost]
        [Route("authorize")]
        public async Task<IActionResult> AuthUser([FromBody] AuthUser authUser)
        {
            return await _userService.AuthUser(authUser);
        }

        [HttpPost]
        [Route("createNewUser")]
        public async Task<IActionResult> CreateNewUser([FromBody] CreateNewUser newUser)
        {
            return await _userService.CreateNewUser(newUser);
        }

        [HttpGet]
        [Route("getAllUser")]
        public async Task<IActionResult> GetAllUser()
        {
            return await _userService.GetAllUser();
        }

        [HttpPut]
        [Route("updateUser")]
        public async Task<IActionResult> UpdateUser([FromBody] UpdateUser user)
        {
            return await _userService.UpdateUser(user);
        }

        [HttpDelete]
        [Route("deleteUser/{user_id}")]
        public async Task<IActionResult> DeleteUser(int user_id)
        {
            return await _userService.DeleteUser(user_id);
        }
    }
}
