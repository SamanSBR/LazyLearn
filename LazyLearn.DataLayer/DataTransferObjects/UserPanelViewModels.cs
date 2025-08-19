using System;
using System.ComponentModel.DataAnnotations;

namespace LazyLearn.DataLayer.DataTransferObjects
{
    public class UserInformationViewModel
    {
        public string UserName { get; set; }
        public string UserEmail { get; set; }
        public DateTime UserRegisterDate { get; set; }
        public int Wallet { get; set; }
    }

    public class SideBarUserPanelViewModel
    {
        public string UserName { get; set; }
        public DateTime UserRegisterDate { get; set; }
        public string UserAvatar { get; set; }
        public string UserActiveCode { get; set; }
    }

    public class EditProfileViewModel
    {
        //[Display(Name = "نام کاربری")]
        //[Required(ErrorMessage = "لطفا {0} را وارد کنید")]
        //[MaxLength(200, ErrorMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد .")]
        //public string UserName { get; set; }

        //[Display(Name = "ایمیل")]
        //[Required(ErrorMessage = "لطفا {0} را وارد کنید")]
        //[MaxLength(200, ErrorMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد .")]
        //[EmailAddress(ErrorMessage = "ایمیل وارد شده معتبر نمی باشد")]
        //public string UserEmail { get; set; }
        public int UserId { get; set; }
        public Microsoft.AspNetCore.Http.IFormFile UserAvatarFile { get; set; }

        public string AvatarName { get; set; }
    }

    public class ChangePasswordViewModel
    {
        //[Display(Name = "کلمه عبور فعلی")]
        //[Required(ErrorMessage = "لطفا {0} را وارد کنید")]
        //[MaxLength(200, ErrorMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد .")]
        //public string OldPassword { get; set; }


        [Display(Name = "کلمه عبور")]
        [Required(ErrorMessage = "لطفا {0} را وارد کنید")]
        [MaxLength(200, ErrorMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد .")]
        public string Password { get; set; }

        [Display(Name = "تکرار کلمه عبور")]
        [Required(ErrorMessage = "لطفا {0} را وارد کنید")]
        [MaxLength(200, ErrorMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد .")]
        [Compare("Password", ErrorMessage = "کلمه های عبور مغایرت دارند")]
        public string RePassword { get; set; }

        public string ActiveCode { get; set; }
    }
}
