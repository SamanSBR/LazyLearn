using LazyLearn.DataLayer.DataBase.Context;
using LazyLearn.DataLayer.DataBase.DomainClasses;
using LazyLearn.DataLayer.Services.InterFaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LazyLearn.DataLayer.Services
{
    public class OrderService : IOrderService
    {
        private LazyLearnContext _db;
        private IUserService _userService;

        public OrderService(LazyLearnContext db, IUserService userService)
        {
            _db = db;
            _userService = userService;
        }

        public int AddOrder(int userId, int courseId)
        {


            Order order = _db.Orders
                .FirstOrDefault(o => o.UserId == userId && !o.IsFinaly);

            var course = _db.Courses.Find(courseId);

            if (order == null)
            {
                order = new Order()
                {
                    UserId = userId,
                    IsFinaly = false,
                    CreateDate = DateTime.Now,
                    OrderSum = course.CoursePrice,
                    OrderDetails = new List<OrderDetail>()
                    {
                        new OrderDetail()
                        {
                            CourseId = courseId,
                            Count = 1,
                            Price = course.CoursePrice
                        }
                    }
                };
                _db.Orders.Add(order);
                _db.SaveChanges();
            }
            else
            {
                OrderDetail detail = _db.OrderDetails
                    .FirstOrDefault(d => d.OrderId == order.OrderId && d.CourseId == courseId);
                if (detail != null)
                {
                    detail.Count += 1;
                    _db.OrderDetails.Update(detail);
                }
                else
                {
                    detail = new OrderDetail()
                    {
                        OrderId = order.OrderId,
                        Count = 1,
                        CourseId = courseId,
                        Price = course.CoursePrice,
                    };
                    _db.OrderDetails.Add(detail);
                }

                _db.SaveChanges();
                UpdatePriceOrder(order.OrderId);
            }


            return order.OrderId;

        }

        public void UpdatePriceOrder(int orderId)
        {
            var order = _db.Orders.Find(orderId);
            order.OrderSum = _db.OrderDetails.Where(d => d.OrderId == orderId).Sum(d => d.Price);
            _db.Orders.Update(order);
            _db.SaveChanges();
        }

        public Order GetOrderForUserPanel(int userId, int orderId)
        {


            return _db.Orders.Include(o => o.OrderDetails).ThenInclude(od => od.Course)
                .FirstOrDefault(o => o.UserId == userId && o.OrderId == orderId);
        }

        public Order GetOrderById(int orderId)
        {
            return _db.Orders.Find(orderId);
        }

        public bool FinalyOrder(int userId, int orderId)
        {

            var order = _db.Orders.Include(o => o.OrderDetails).ThenInclude(od => od.Course)
                .FirstOrDefault(o => o.OrderId == orderId && o.UserId == userId);

            if (order == null || order.IsFinaly)
            {
                return false;
            }

            if (_userService.BalanceUserWallet(userId) >= order.OrderSum)
            {
                order.IsFinaly = true;
                _userService.AddWallet(new Wallet()
                {
                    Amount = order.OrderSum,
                    CreateDate = DateTime.Now,
                    IsPay = true,
                    Description = "فاکتور شما #" + order.OrderId,
                    UserId = userId,
                    TypeId = 2
                });
                _db.Orders.Update(order);

                foreach (var detail in order.OrderDetails)
                {
                    _db.UserCourses.Add(new UserCourse()
                    {
                        CourseId = detail.CourseId,
                        UserId = userId
                    });
                }

                _db.SaveChanges();
                return true;
            }

            return false;
        }

        public List<Order> GetUserOrders(int userId)
        {


            return _db.Orders.Where(o => o.UserId == userId).ToList();
        }

        public void UpdateOrder(Order order)
        {
            _db.Orders.Update(order);
            _db.SaveChanges();
        }

        public bool IsUserInCourse(int userId, int courseId)
        {

            if (_db.UserCourses.Any(u => u.UserId == userId && u.CourseId == courseId))
                return true;
            return false;
        }

        //public DiscountUseType UseDiscount(int orderId, string code)
        //{
        //    var discount = _db.Discounts.SingleOrDefault(d => d.DiscountCode == code);

        //    if (discount == null)
        //        return DiscountUseType.NotFound;

        //    if (discount.StartDate != null && discount.StartDate < DateTime.Now)
        //        return DiscountUseType.ExpierDate;

        //    if (discount.EndDate != null && discount.EndDate >= DateTime.Now)
        //        return DiscountUseType.ExpierDate;


        //    if (discount.UsableCount != null && discount.UsableCount < 1)
        //        return DiscountUseType.Finished;

        //    var order = GetOrderById(orderId);

        //    if (_db.UserDiscountCodes.Any(d => d.UserId == order.UserId && d.DiscountId == discount.DiscountId))
        //        return DiscountUseType.UserUsed;

        //    int percent = (order.OrderSum * discount.DiscountPercent) / 100;
        //    order.OrderSum = order.OrderSum - percent ;

        //    UpdateOrder(order);

        //    if (discount.UsableCount != null)
        //    {
        //        discount.UsableCount -= 1;
        //    }

        //    _db.Discounts.Update(discount);
        //    _db.UserDiscountCodes.Add(new UserDiscountCode()
        //    {
        //        UserId = order.UserId,
        //        DiscountId = discount.DiscountId
        //    });
        //    _db.SaveChanges();



        //    return DiscountUseType.Success;
        //}

        //public void AddDiscount(Discount discount)
        //{
        //    _db.Discounts.Add(discount);
        //    _db.SaveChanges();
        //}

        //public List<Discount> GetAllDiscounts()
        //{
        //    return _db.Discounts.ToList();
        //}

        //public Discount GetDiscountById(int discountId)
        //{
        //    return _db.Discounts.Find(discountId);
        //}

        //public void UpdateDiscount(Discount discount)
        //{
        //    _db.Discounts.Update(discount);
        //    _db.SaveChanges();
        //}
    }
}
