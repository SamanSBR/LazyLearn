using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LazyLearn.DataLayer.Services.InterFaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace LazyLearn.Web.Controllers
{
   
    [Authorize]
    public class MyOrdersController : Controller
    {
        private IOrderService _orderService;

        public MyOrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        public IActionResult Index()
        {
            return View(_orderService.GetUserOrders(int.Parse(User.Identity.Name)));
        }
        [Route("ShowOrder/{id}")]
        public IActionResult ShowOrder(int id,bool finaly=false,string type="")
        {
            var order = _orderService.GetOrderForUserPanel(int.Parse(User.Identity.Name), id);

            if (order == null)
            {
                return NotFound();
            }

            ViewBag.typeDiscount = type;
            ViewBag.finaly = finaly;
            return View(order);
        }

        public IActionResult FinalyOrder(int id)
        {
            if (_orderService.FinalyOrder(int.Parse(User.Identity.Name),id))
            {
                return Redirect("/ShowOrder/" + id + "?finaly=true");
            }

            return BadRequest();
        }

        //public IActionResult UseDiscount(int orderId, string code)
        //{
        //    DiscountUseType type = _orderService.UseDiscount(orderId, code);
        //    return Redirect("/UserPanel/MyOrders/ShowOrder/" + orderId + "?type=" + type.ToString());
        //}
    }
}