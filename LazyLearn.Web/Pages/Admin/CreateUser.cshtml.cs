using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LazyLearn.DataLayer.DataTransferObjects;
using LazyLearn.DataLayer.Services.Interfaces;
using LazyLearn.DataLayer.Services.InterFaces;
using LazyLearn.Web.Utilities.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LazyLearn.Web.Pages.Admin
{
    [Authorize]
    [PermissionChecker(1)]
    public class CreateUserModel : PageModel
    {

        private IUserService _userService;
        private IPermissionService _permissionService;

        public CreateUserModel(IUserService userService, IPermissionService permissionService)
        {
            _userService = userService;
            _permissionService = permissionService;
        }



        [BindProperty]
        public CreateUserViewModel CreateUserViewModel { get; set; }

        public void OnGet()
        {
            ViewData["Roles"] = _permissionService.GetRoles();
        }

        public IActionResult OnPost(List<int> SelectedRoles)
        {
            if (!ModelState.IsValid)
                return Page();

            int userId = _userService.AddUserFromAdmin(CreateUserViewModel);

            //Add Roles
            _permissionService.AddRolesToUser(SelectedRoles, userId);


            return Redirect("/Admin/UserIndex");
        }
    }
}
