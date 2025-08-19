using LazyLearn.DataLayer.DataTransferObjects;
using LazyLearn.DataLayer.Services.InterFaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LazyLearn.Web.Controllers
{
    public class UserPanelController : Controller
    {
        private IUserService _userService;
       
        public UserPanelController(IUserService userService)
        {
            _userService = userService;
        }
        [Authorize]
        public IActionResult Index()
        {
            int Id = Convert.ToInt32(User.Identity.Name);
            return View(_userService.GetUserInformationById(Id));
        }

        [HttpPost]
        public async Task<IActionResult> ChangeAvatar(IFormFile picUp)
        {
            var userId = int.Parse(User.Identity.Name);
            if (picUp == null)
                return View("index", _userService.GetUserInformationById(userId));
            
          await  _userService.ChangeUserAvatar(new EditProfileViewModel()
            { UserId = userId, AvatarName = picUp.FileName, UserAvatarFile = picUp });
            return View("Index", _userService.GetUserInformationById(userId));
        }
    }
}
