using LazyLearn.DataLayer.DataBase.Context;
using LazyLearn.DataLayer.DataBase.DomainClasses;
using LazyLearn.DataLayer.DataTransferObjects;
using LazyLearn.DataLayer.Services.InterFaces;
using LazyLearn.DataLayer.Utilities.Convertors;
using LazyLearn.DataLayer.Utilities.Generators;
using LazyLearn.DataLayer.Utilities.Security;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;


namespace LazyLearn.DataLayer.Services
{
    public class CourseService : ICourseService
    {
        private LazyLearnContext _db;

        public CourseService(LazyLearnContext db)
        {
            _db = db;
        }

        public List<CourseGroup> GetAllGroup()
        {
            return _db.CourseGroups.ToList();
        }

        public List<SelectListItem> GetGroupForManageCourse()
        {
            return _db.CourseGroups.Where(g => g.ParentId == null)
                .Select(g => new SelectListItem()
                {
                    Text = g.GroupTitle,
                    Value = g.CourseGroupId.ToString()
                }).ToList();
        }

        public List<SelectListItem> GetSubGroupForManageCourse(int groupId)
        {
            return _db.CourseGroups.Where(g => g.ParentId == groupId)
                .Select(g => new SelectListItem()
                {
                    Text = g.GroupTitle,
                    Value = g.CourseGroupId.ToString()
                }).ToList();
        }

        public List<SelectListItem> GetTeachers()
        {
            return _db.UserRoles.Where(r => r.RoleId == 4).Include(r => r.User)
                .Select(u => new SelectListItem()
                {
                    Value = u.UserId.ToString(),
                    Text = u.User.UserName
                }).ToList();
        }

        public List<SelectListItem> GetLevels()
        {
            return _db.CourseLevels.Select(l => new SelectListItem()
            {
                Value = l.CourseLevelId.ToString(),
                Text = l.LevelTitle
            }).ToList();

        }

        public List<SelectListItem> GetStatues()
        {
            return _db.CourseStatuses.Select(s => new SelectListItem()
            {
                Value = s.CourseStatusId.ToString(),
                Text = s.StatusTitle
            }).ToList();
        }

        public List<ShowCourseForAdminViewModel> GetCoursesForAdmin()
        {
            return _db.Courses.Select(c => new ShowCourseForAdminViewModel()
            {
                CourseId = c.CourseId,
                ImageName = c.CourseImageName,
                Title = c.CourseTitle,
                EpisodeCount = c.CourseEpisodes.Count
            }).ToList();
        }

        public int AddCourse(Course course, IFormFile imgCourse, IFormFile courseDemo)
        {
            course.CreateDate = DateTime.Now;
            course.CourseLevel = _db.CourseLevels.Where(c => c.CourseLevelId == course.CourseLevelId).FirstOrDefault();
            course.UserCourses = _db.UserCourses.Where(u => u.CourseId == course.CourseId).ToList();
            course.CourseGroup = _db.CourseGroups.Where(c => c.CourseGroupId == course.CourseGroupId).FirstOrDefault();
            course.User = _db.Users.Where(u => u.UserId == course.TeacherId).FirstOrDefault();
            course.CourseStatus = _db.CourseStatuses.Where(s => s.CourseStatusId == course.CourseStatusId).FirstOrDefault();
            course.CourseImageName = "no-photo.jpg";
            //TODO Check Image
            if (imgCourse != null)
            {
                course.CourseImageName = UniqCodeGenerator.GetFileName() + Path.GetExtension(imgCourse.FileName);
                string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot//course//image", course.CourseImageName);

                using (var stream = new FileStream(imagePath, FileMode.Create))
                {
                    imgCourse.CopyTo(stream);
                }

                ImageConvertor imgResizer = new ImageConvertor();
                string thumbPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/course/thumb", course.CourseImageName);

                imgResizer.Image_resize(imagePath, thumbPath, 150);
            }

            if (courseDemo != null)
            {
                course.DemoFileName = UniqCodeGenerator.GetFileName() + Path.GetExtension(courseDemo.FileName);
                string demoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/course/demoes", course.DemoFileName);
                using (var stream = new FileStream(demoPath, FileMode.Create))
                {
                    courseDemo.CopyTo(stream);
                }
            }

            _db.Add(course);
            _db.SaveChanges();

            return course.CourseId;
        }

        public Course GetCourseById(int courseId)
        {
            return _db.Courses.Find(courseId);
        }

        public void UpdateCourse(Course course, IFormFile imgCourse, IFormFile courseDemo)
        {
            course.UpdateDate = DateTime.Now;

            if (imgCourse != null && imgCourse.IsImage())
            {
                if (course.CourseImageName != "no-photo.jpg")
                {
                    string deleteimagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/course/image", course.CourseImageName);
                    if (File.Exists(deleteimagePath))
                    {
                        File.Delete(deleteimagePath);
                    }

                    string deletethumbPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/course/thumb", course.CourseImageName);
                    if (File.Exists(deletethumbPath))
                    {
                        File.Delete(deletethumbPath);
                    }
                }
                course.CourseImageName = UniqCodeGenerator.GetFileName() + Path.GetExtension(imgCourse.FileName);
                string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/course/image", course.CourseImageName);

                using (var stream = new FileStream(imagePath, FileMode.Create))
                {
                    imgCourse.CopyTo(stream);
                }

                ImageConvertor imgResizer = new ImageConvertor();
                string thumbPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/course/thumb", course.CourseImageName);

                imgResizer.Image_resize(imagePath, thumbPath, 150);
            }

            if (courseDemo != null)
            {
                if (course.DemoFileName != null)
                {
                    string deleteDemoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/course/demoes", course.DemoFileName);
                    if (File.Exists(deleteDemoPath))
                    {
                        File.Delete(deleteDemoPath);
                    }
                }
                course.DemoFileName = UniqCodeGenerator.GetFileName() + Path.GetExtension(courseDemo.FileName);
                string demoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/course/demoes", course.DemoFileName);
                using (var stream = new FileStream(demoPath, FileMode.Create))
                {
                    courseDemo.CopyTo(stream);
                }
            }

            _db.Courses.Update(course);
            _db.SaveChanges();
        }

        public Tuple<List<ShowCourseListItemViewModel>, int> GetCourse(int pageId = 1, string filter = ""
            , string getType = "all", string orderByType = "date",
            int startPrice = 0, int endPrice = 0, List<int> selectedGroups = null, int take = 0)
        {
            if (take == 0)
                take = 8;

            IQueryable<Course> result = _db.Courses;

            if (!string.IsNullOrEmpty(filter))
            {
                result = result.Where(c => c.CourseTitle.Contains(filter) || c.Tags.Contains(filter));
            }

            switch (getType)
            {
                case "all":
                    break;
                case "price":
                    {
                        result = result.Where(c => c.CoursePrice != 0);
                        break;
                    }
                case "free":
                    {
                        result = result.Where(c => c.CoursePrice == 0);
                        break;
                    }

            }

            switch (orderByType)
            {
                case "date":
                    {
                        result = result.OrderByDescending(c => c.CreateDate);
                        break;
                    }
                case "updatedate":
                    {
                        result = result.OrderByDescending(c => c.UpdateDate);
                        break;
                    }
            }

            if (startPrice > 0)
            {
                result = result.Where(c => c.CoursePrice > startPrice);
            }

            if (endPrice > 0)
            {
                result = result.Where(c => c.CoursePrice < startPrice);
            }


            if (selectedGroups != null && selectedGroups.Any())
            {
                foreach (int groupId in selectedGroups)
                {
                    result = result.Where(c => c.CourseGroupId == groupId || c.SubGroup == groupId);
                }

            }

            int skip = (pageId - 1) * take;

            //int pageCount = result.Include(c => c.CourseEpisodes).Select(c => new ShowCourseListItemViewModel()
            //{
            //    CourseId = c.CourseId,
            //    ImageName = c.CourseImageName,
            //    Price = c.CoursePrice,
            //    Title = c.CourseTitle,
            //    TotalTime = new TimeSpan(c.CourseEpisodes.Sum(e => e.EpisodeTime.Ticks))
            //}).Count() / take;
            int PageCount = 0;
            PageCount = result.Count() / take;
            var query = result.Select(c => new ShowCourseListItemViewModel()
            {
                CourseId = c.CourseId,
                ImageName = c.CourseImageName,
                Price = c.CoursePrice,
                Title = c.CourseTitle,
                TotalTime = new TimeSpan(20)
            }).ToList();

            return Tuple.Create(query, PageCount);
        }

        public Course GetCourseForShow(int courseId)
        {
            return _db.Courses.Include(c => c.CourseEpisodes)
                .Include(c => c.CourseStatus).Include(c => c.CourseLevel)
                .Include(c => c.User)
                .FirstOrDefault(c => c.CourseId == courseId);
            //var course = _db.Courses.Where(c => c.CourseId == courseId).FirstOrDefault();
            //course.CourseLevel = _db.CourseLevels.Where(c => c.CourseLevelId == course.CourseLevelId).FirstOrDefault();
            //course.UserCourses = _db.UserCourses.Where(u => u.CourseId == course.CourseId).ToList();
            //course.CourseGroup = _db.CourseGroups.Where(c => c.CourseGroupId == course.CourseGroupId).FirstOrDefault();
            //course.User = _db.Users.Where(u => u.UserId == course.TeacherId).FirstOrDefault();
            //course.CourseStatus = _db.CourseStatuses.Where(s => s.CourseStatusId == course.CourseStatusId).FirstOrDefault();
            //return course;
        }

        public List<CourseEpisode> GetListEpisodeCorse(int courseId)
        {
            return _db.CourseEpisodes.Where(e => e.CourseId == courseId).ToList();
        }

        public bool CheckExistFile(string fileName)
        {
            string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/courseFiles", fileName);
            return File.Exists(path);
        }

        public int AddEpisode(CourseEpisode episode, IFormFile episodeFile)
        {
            episode.EpisodeFileName = episodeFile.FileName;

            string filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/courseFiles", episode.EpisodeFileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                episodeFile.CopyTo(stream);
            }

            _db.CourseEpisodes.Add(episode);
            _db.SaveChanges();
            return episode.EpisodeId;
        }

        public CourseEpisode GetEpisodeById(int episodeId)
        {
            return _db.CourseEpisodes.Find(episodeId);
        }

        public void EditEpisode(CourseEpisode episode, IFormFile episodeFile)
        {
            if (episodeFile != null)
            {
                string deleteFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/courseFiles", episode.EpisodeFileName);
                File.Delete(deleteFilePath);

                episode.EpisodeFileName = episodeFile.FileName;
                string filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/courseFiles", episode.EpisodeFileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    episodeFile.CopyTo(stream);
                }
            }

            _db.CourseEpisodes.Update(episode);
            _db.SaveChanges();
        }
    }
}
