using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LazyLearn.DataLayer.DataBase.DomainClasses
{
    public class User
    {
        public User()
        {

        }



        [Key]
        public int UserId { get; set; }



        [Display(Name = "نام کاربری")]
        [Required(ErrorMessage = "لطفا {0} را وارد کنید")]
        [MaxLength(200, ErrorMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد .")]
        public string UserName { get; set; }



        [Display(Name = "ایمیل")]
        [Required(ErrorMessage = "لطفا {0} را وارد کنید")]
        [MaxLength(200, ErrorMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد .")]
        [EmailAddress(ErrorMessage = "ایمیل وارد شده معتبر نمی باشد")]
        public string UserEmail { get; set; }



        [Display(Name = "کلمه عبور")]
        [Required(ErrorMessage = "لطفا {0} را وارد کنید")]
        [MaxLength(200, ErrorMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد .")]
        public string UserPassword { get; set; }



        [Display(Name = "کد فعال سازی")]
        [MaxLength(50, ErrorMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد .")]
        public string UserActiveCode { get; set; }



        [Display(Name = "وضعیت")]
        public bool IsActive { get; set; }



        [Display(Name = "وضعیت")]
        public bool IsDeleted { get; set; }



        [Display(Name = "آواتار")]
        [MaxLength(200, ErrorMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد .")]
        public string UserAvatar { get; set; }



        [Display(Name = "تاریخ ثبت نام")]
        public DateTime UserRegisterDate { get; set; }





        #region Relations
        public virtual List<UserRole> UserRoles { get; set; }
        public virtual List<Wallet> Wallets { get; set; }
        public virtual List<Course> Courses { get; set; }
        public virtual List<Order> Orders { get; set; }
        public virtual List<UserCourse> UserCourses { get; set; }
        //public List<UserDiscountCode> UserDiscountCodes { get; set; }


        #endregion
    }
}
