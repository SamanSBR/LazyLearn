using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LazyLearn.DataLayer.DataBase.DomainClasses
{
    public class CourseLevel
    {
        public CourseLevel()
        {

        }
        [Key]
        public int CourseLevelId { get; set; }

        [MaxLength(150)]
        [Required]
        public string LevelTitle { get; set; }

        public virtual List<Course> Courses { get; set; }
    }
}
