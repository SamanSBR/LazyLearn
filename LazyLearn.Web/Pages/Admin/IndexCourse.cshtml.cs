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
    public class IndexCourseModel : PageModel
    {
        private ICourseService _courseService;

        public IndexCourseModel(ICourseService courseService)
        {
            _courseService = courseService;
        }

        public List<ShowCourseForAdminViewModel> ListCourse { get; set; }

        public void OnGet()
        {
            ListCourse = _courseService.GetCoursesForAdmin();
        }
    }
}