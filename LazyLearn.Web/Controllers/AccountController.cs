using LazyLearn.DataLayer.DataBase.Context;
using LazyLearn.DataLayer.DataBase.DomainClasses;
using LazyLearn.DataLayer.DataTransferObjects;
using LazyLearn.DataLayer.Services.InterFaces;
using LazyLearn.DataLayer.Utilities.Convertors;
using LazyLearn.Web.Utilities.Generators;
using LazyLearn.Web.Utilities.Security;
using LazyLearn.Web.Utilities.Senders;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Razor;
using RestSharp;
using RestSharp.Extensions;
using RestSharp.Interceptors;
using RestSharp.Authenticators;
using RestSharp.Serializers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace LazyLearn.Web.Controllers
{

    public class AccountController : Controller
    {


        private IUserService _UserService;
        private IViewRenderService _viewRenderService;
        private CaptchaService _captchaService=new CaptchaService ();
        public AccountController(IViewRenderService viewRenderService, IUserService userService)
        {
            _viewRenderService = viewRenderService;
            _UserService = userService;
        }
        #region Register
        [HttpGet]
        public IActionResult GetCaptchaImage()
        {
            var captcha = _captchaService.GenerateCaptcha();
            HttpContext.Session.SetString("CaptchaCode", captcha.Code);
            return File(captcha.Image, "image/png");
        }

        [Route("Register")]
        public IActionResult Register()
        {
            return View();

        }


        [Route("Register")]

        [HttpPost]
        public IActionResult Register(RegisterViewModel registerViewModel)
        {
            var captchaCode = HttpContext.Session.GetString("CaptchaCode");
            if (!_captchaService.ValidateCaptcha(registerViewModel.CaptchaInput, captchaCode))
            {
                ModelState.AddModelError("CaptchaInput", "CAPTCHA verification failed");
                return View(registerViewModel);
            }
            if (!ModelState.IsValid)
                return View(registerViewModel);
            if (_UserService.IsExistUserName(registerViewModel.UserName))
            {
                ModelState.AddModelError("UserName", "نام کاربری تکرای است");
                return View(registerViewModel);
            }
            if (_UserService.IsExistUserName(registerViewModel.UserName))
            {
                ModelState.AddModelError("UserEmail", "ایمیل  تکرای است");
                return View(registerViewModel);
            }
            User user = new User()
            {
                UserEmail = registerViewModel.UserEmail,
                IsActive = false,
                IsDeleted = false,
                UserName = registerViewModel.UserName,
                UserActiveCode = UniqCodeGenerator.GetActiveCode(),
                UserPassword = PasswordHelper.EncodePasswordMd5(registerViewModel.UserPassword),
                UserAvatar = "defaultAvatar.png",
                UserRegisterDate = DateTime.Now
            };
            _UserService.AddUser(user);
            //TODO Send Active Email

            SendEmail.Send(user.UserEmail, "ActiveMail", _viewRenderService.RenderToStringAsync("_ActiveEmail", user));
            return View("RegisterIsSucced", user);
        }
        #endregion
        #region LogIn
        [Route("LogIn")]
        public IActionResult LogIn()
        {
            return View();
        }
        [HttpPost]
        [Route("LogIn")]

        public IActionResult LogIn(LogInViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);
            var captchaCode = HttpContext.Session.GetString("CaptchaCode");
            if (!_captchaService.ValidateCaptcha(model.CaptchaInput, captchaCode))
            {
                ModelState.AddModelError("CaptchaInput", "CAPTCHA verification failed");
                return View(model);
            }
            var user = _UserService.LogInUser(model);
            if (user == null)
            {
                ModelState.AddModelError("UserEmail", "کاربری با مشخصات وارد شده یافت نشد");
                return View(model);
            }
            else
            {
                if (user.IsActive == false)
                {
                    ModelState.AddModelError("UserEmail", "حساب کاربری شما فعال نمی باشد");
                    return View(model);
                }
                var claims = new List<Claim>()
                    {
                     new Claim(ClaimTypes.NameIdentifier,user.UserName),
                        new Claim(ClaimTypes.Name,user.UserId.ToString())

                    };
                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                var properties = new AuthenticationProperties
                {
                    IsPersistent = model.RememberMe
                };
                HttpContext.SignInAsync(principal, properties);

                ViewBag.IsSuccess = true;
                return View();

            }




        }






        #endregion
        #region LogOut
        [Route("LogOut")]
        public IActionResult LogOut()
        {
            HttpContext.SignOutAsync();
            return Redirect("/LogIn");
        }
        #endregion
        #region Active User
        public IActionResult ActiveUser(string id) // id is ActiveCode
        {
            var user = _UserService.GetUserByActiveCode(id);

            if (user == null)
            {
                return NotFound(); // it must changed 
            }
            else
            {
                if (user.IsActive)
                {
                    return Content("its Alredy Active");
                }
                else
                {
                    if (_UserService.ActiveUser(user))
                    {

                        return View("LogIn"); // it must changed 
                    }
                    else
                    {
                        return NotFound(); ; // it must changed 
                    }
                }
            }
        }
        #endregion
        #region ForgotPassword
        [Route("ForgetPassWord")]
        public IActionResult ForgetPassWord()
        {
            return View();
        }
        [HttpPost]
        [Route("ForgetPassWord")]
        public IActionResult ForgetPassWord(ForgetPassWordViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return View(viewModel);
            var captchaCode = HttpContext.Session.GetString("CaptchaCode");
            if (!_captchaService.ValidateCaptcha(viewModel.CaptchaInput, captchaCode))
            {
                ModelState.AddModelError("CaptchaInput", "CAPTCHA verification failed");
                return View(viewModel);
            }
            if (!_UserService.IsExistEmail(viewModel.UserEmail))
            {
                ModelState.AddModelError("UserEmail", "کاربری با مشخصات وارد شده یافت نشد");
                return View(viewModel);
            }
            else
            {
                string activeCode = _UserService.GetActiveCodeByEmail(viewModel.UserEmail);
                //TODO Send Email
                SendEmail.Send(viewModel.UserEmail, "ForgetPassWord", _viewRenderService.RenderToStringAsync("_ForgetPassWordEmail", activeCode));
                return View("ForgetPassEmailSent", viewModel);
            }
        }
        #endregion
        #region ChangedPassWord

        public IActionResult ChangedPassWord(string id) // Id Is Active Code
        {


            return View(new ChangePasswordViewModel() { ActiveCode = id });
        }

        [HttpPost]
        public IActionResult ChangedPassWord(ChangePasswordViewModel viewModel)
        {

            if (_UserService.ChangedPassWord(viewModel))
                ViewBag.IsSuccess = true;
            return View();
        }
        #endregion
        #region OnlinePayMent

        [Route("OnlinePayment/{id}")]
        public IActionResult OnlinePayment(int id)
        {
            if (HttpContext.Request.Query["Status"] != "" &&
                 HttpContext.Request.Query["Status"].ToString().ToLower() == "ok"
                     && HttpContext.Request.Query["Authority"] != "")
            {
                string authority = HttpContext.Request.Query["Authority"].ToString();
                string merchant = "50289d79-2771-4b5a-a516-eed002c0822f";
                string amount = (_UserService.GetWalletByWalletId(id).Amount*10).ToString();
                var wallet = _UserService.GetWalletByWalletId(id);

                // string authorityverify;

                try
                {




                    string url =@"https://api.zarinpal.com/pg/v4/payment/verify.json?merchant_id=" +
                        merchant + "&amount="
                        + amount + "&authority="
                        + authority;

                    var options = new RestClientOptions(url)
                    {
                        MaxTimeout = 5000 // Timeout in milliseconds (e.g., 5 seconds)
                    };
                    var client = new RestSharp.RestClient(options);
                 

                    var request = new RestRequest(Method.Post.ToString());

                    request.AddHeader("accept", "application/json");

                    request.AddHeader("content-type", "application/json");

                    RestResponse response = client.Execute(request);


                    Newtonsoft.Json.Linq.JObject jodata = Newtonsoft.Json.Linq.JObject.Parse(response.Content);
                    string data = jodata["data"].ToString();

                    Newtonsoft.Json.Linq.JObject jo = Newtonsoft.Json.Linq.JObject.Parse(response.Content);
                    string errors = jo["errors"].ToString();

                    if (data != "[]")
                    {
                        string refid = jodata["data"]["ref_id"].ToString();
                        ViewBag.code = refid;
                        ViewBag.IsSuccess = true;
                        wallet.IsPay = true;
                        _UserService.UpdateWallet(wallet);
                        return View();
                    }
                    else if (errors != "[]")
                    {

                        string errorscode = jo["errors"]["code"].ToString();
                        return BadRequest($"error code {errorscode}");

                    }


                }
                catch (Exception ex)
                {

                    throw new Exception(ex.Message);
                }
                return NotFound();
            }
            return View();
            #endregion
        }
    }
}

