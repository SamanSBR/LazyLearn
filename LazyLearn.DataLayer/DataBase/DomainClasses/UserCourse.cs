using System.ComponentModel.DataAnnotations;

namespace LazyLearn.DataLayer.DataBase.DomainClasses
{
    public class UserCourse
    {
        [Key]
        public int UserCourseId { get; set; }
        public int UserId { get; set; }
        public int CourseId { get; set; }


        public Course Course { get; set; }
        public User User { get; set; }
    }
}
