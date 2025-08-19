using LazyLearn.DataLayer.DataBase.DomainClasses;
using System.Collections.Generic;


namespace LazyLearn.DataLayer.Services.InterFaces
{
    public interface IOrderService
    {
        int AddOrder(int userId, int courseId);
        bool IsUserInCourse(int userId, int courseId);
        void UpdatePriceOrder(int orderId);

        Order GetOrderForUserPanel(int userId, int orderId);
        Order GetOrderById(int orderId);

        bool FinalyOrder(int userId, int orderId);

        List<Order> GetUserOrders(int userId);

        void UpdateOrder(Order order);

        #region DisCount

        //DiscountUseType UseDiscount(int orderId, string code);
        //void AddDiscount(Discount discount);

        //List<Discount> GetAllDiscounts();
        //Discount GetDiscountById(int discountId);
        //void UpdateDiscount(Discount discount);

        #endregion
    }
}
