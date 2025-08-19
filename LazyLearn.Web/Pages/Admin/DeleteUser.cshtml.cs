using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LazyLearn.DataLayer.DataTransferObjects;
using LazyLearn.DataLayer.Services.InterFaces;
using LazyLearn.Web.Utilities.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LazyLearn.Web.Pages.Admin
{
    [Authorize]
    [PermissionChecker(1)]
    public class DeleteUserModel : PageModel
    {
        private IUserService _userService;

        public DeleteUserModel(IUserService userService)
        {
            _userService = userService;
        }

        public UserInformationViewModel InformationUserViewModel { get; set; }
        public void OnGet(int id)
        {
            ViewData["UserId"] = id;
            InformationUserViewModel = _userService.GetUserInformationById(id);
        }

        public IActionResult OnPost(int UserId)
        {
            _userService.DeleteUserById(UserId);
            return RedirectToPage("UserIndex");
        }
    }
}
