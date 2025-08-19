using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LazyLearn.DataLayer.DataBase.DomainClasses;
using LazyLearn.DataLayer.Services.InterFaces;
using LazyLearn.Web.Utilities.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;


namespace LazyLearn.Web.Pages.Admin
{
    [Authorize]
    [PermissionChecker(1)]
    public class IndexEpisodeModel : PageModel
    {
        private ICourseService _courseService;

        public IndexEpisodeModel(ICourseService courseService)
        {
            _courseService = courseService;
        }

        public List<CourseEpisode> CourseEpisodes { get; set; }
        public void OnGet(int id)
        {
            ViewData["CourseId"] = id;
            CourseEpisodes = _courseService.GetListEpisodeCorse(id);
        }
    }
}