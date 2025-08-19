using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LazyLearn.DataLayer.DataTransferObjects;
using LazyLearn.DataLayer.Services.InterFaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestSharp;

namespace LazyLearn.Web.Controllers
{

    [Authorize]
    public class WalletController : Controller
    {
        private IUserService _userService;

        public WalletController(IUserService userService)
        {
            _userService = userService;
        }




        public IActionResult Index()
        {
            ViewBag.ListWallet = _userService.GetWalletUser(int.Parse(User.Identity.Name));
            return View();
        }
       
        [Route("UserPanel/Wallet")]
        [HttpPost]
        public ActionResult Index(ChargeWalletViewModel charge)
        {
            ViewBag.ListWallet = _userService.GetWalletUser(int.Parse(User.Identity.Name));
            if (!ModelState.IsValid)
            {
                ViewBag.ListWallet = _userService.GetWalletUser(int.Parse(User.Identity.Name));
                return View(charge);
            }

            int walletId = _userService.ChargeWallet(int.Parse(User.Identity.Name), charge.Amount, "شارژ حساب",false);
            string merchant = "50289d79-2771-4b5a-a516-eed002c0822f";
            string amount = (charge.Amount*10).ToString();
            string authority;
            string description = "خرید تستی ";
            string callbackurl = @"https://funkilington.ir/Onlinepayment/" + walletId.ToString();
            string callbackurlTest = @"https://localhost:44306/Onlinepayment/" + walletId.ToString();
            #region Online Payment
            //string callbackURL = @"https://funkilington.ir/Onlinepayment/" + walletId.ToString();
            //string test = @"https://localhost:44306/Onlinepayment/" + walletId.ToString();

            //var payment = new Zarinpal.Payment("50289d79-2771-4b5a-a516-eed002c0822f", charge.Amount);

            //var res = payment.PaymentRequest("شارژ کیف پول", callbackURL, "sooroo6@yahoo.com", "09101694099");

            //if (res.Result.Status == 100)
            //{
            //    return Redirect(@"https://zarinpal.com/pg/StartPay/" + res.Result.Authority);
            //}


            #endregion
            #region Payment2
            try
            {
                string[] metadata = new string[2];
                metadata[0] = "[mobile: 09121234567]";
                metadata[1] = "[email: info.test@gmail.com]";

                //be dalil in ke metadata be sorate araye ast va do meghdare mobile va email dar metadata gharar mmigirad
                //shoma mitavanid in maghadir ra az kharidar begirid va set konid dar gheir in sorat khali ersal konid

                string requesturl;
                requesturl = @"https://api.zarinpal.com/pg/v4/payment/request.json?merchant_id=" +
                    merchant + "&amount=" + amount +
                    "&callback_url=" + callbackurl+
                    "&description=" + description +
                    "&metadata[0]=" + metadata[0] + "& metadata[1]=" + metadata[1];
                ;
                var options = new RestClientOptions(requesturl)
                {
                    MaxTimeout = 5000 // Timeout in milliseconds (e.g., 5 seconds)
                };

                var client = new RestClient(options);

              

                var request = new RestRequest(Method.Post.ToString());

                request.AddHeader("accept", "application/json");

                request.AddHeader("content-type", "application/json");

                RestResponse requestresponse = client.Execute(request);

                Newtonsoft.Json.Linq.JObject jo = Newtonsoft.Json.Linq.JObject.Parse(requestresponse.Content);
                string errorscode = jo["errors"].ToString();

                Newtonsoft.Json.Linq.JObject jodata = Newtonsoft.Json.Linq.JObject.Parse(requestresponse.Content);
                string dataauth = jodata["data"].ToString();

                authority = requestresponse.ResponseUri.Authority;
                if (authority != "[]")
                {


                    authority = jodata["data"]["authority"].ToString();
                    string gatewayUrl = "https://www.zarinpal.com/pg/StartPay/" + authority;
                    return Redirect(gatewayUrl);

                }
                else
                {

                    //return BadRequest();
                    return BadRequest("error ");


                }


            }

            catch (Exception ex)
            {
                throw new Exception(ex.Message);


            }
         
        }
            #endregion




        
    }
}