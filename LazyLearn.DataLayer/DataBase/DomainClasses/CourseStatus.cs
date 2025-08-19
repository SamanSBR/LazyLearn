using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LazyLearn.DataLayer.DataBase.DomainClasses
{
    public class CourseStatus
    {
        [Key]
        public int CourseStatusId { get; set; }

        [Required]
        [MaxLength(150)]
        public string StatusTitle { get; set; }

        public virtual List<Course> Courses { get; set; }

    }
}
