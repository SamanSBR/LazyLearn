using System.ComponentModel.DataAnnotations;

namespace LazyLearn.DataLayer.DataTransferObjects
{
    public class LogInViewModel
    {
        [Display(Name = "ایمیل")]
        [Required(ErrorMessage = "لطفا {0} را وارد کنید")]
        [MaxLength(200, ErrorMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد .")]
        [EmailAddress(ErrorMessage = "ایمیل وارد شده معتبر نمی باشد")]
        public string UserEmail { get; set; }


        [Display(Name = "کلمه عبور")]
        [Required(ErrorMessage = "لطفا {0} را وارد کنید")]
        [MaxLength(200, ErrorMessage = "{0} نمی تواند بیشتر از {1} کاراکتر باشد .")]

        public string UserPassword { get; set; }


        [Display(Name = "من را به خاطر بسپار")]
        public bool RememberMe { get; set; }
        public string CaptchaInput { get; set; }

    }
}
