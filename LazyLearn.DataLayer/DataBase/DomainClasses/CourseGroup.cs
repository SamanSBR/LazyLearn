using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LazyLearn.DataLayer.DataBase.DomainClasses
{
    public class CourseGroup
    {
        [Key]
        public int CourseGroupId { get; set; }

        [Display(Name = "عنوان گروه")]
        [Required(ErrorMessage = "لطفا {0} را وارد کنید")]
        [MaxLength(200, ErrorMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد .")]
        public string GroupTitle { get; set; }
        [Display(Name = "حذف شده ؟")]
        public bool IsDelete { get; set; }

        [Display(Name = "گروه اصلی")]
        public int? ParentId { get; set; }

        [ForeignKey("ParentId")]
        public virtual List<CourseGroup> CourseGroups { get; set; }

        [InverseProperty("CourseGroup")]
        public virtual List<Course> Courses { get; set; }

        [InverseProperty("Group")]
        public virtual List<Course> SubGroup { get; set; }
    }

}
