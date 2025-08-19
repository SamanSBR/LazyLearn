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
    public class UserIndexModel : PageModel
    {
       
        private IUserService _service;
        public UserIndexModel(IUserService userService)
        {
            _service = userService;
        }
        public UserForAdminViewModel UserForAdminViewModel { get; set; }
        public void OnGet(int pageId = 1, string filterUserName = "", string filterEmail = "")
        {
            UserForAdminViewModel = _service.GetUsersForAdmin(pageId, filterEmail, filterUserName);
        }

    }
}
