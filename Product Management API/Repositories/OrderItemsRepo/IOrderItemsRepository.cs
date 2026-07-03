using Product_Management_API.Data.Entities;

namespace Product_Management_API.Repositories.OrderItemsRepo
{
    public interface IOrderItemsRepository
    {
        Task<IEnumerable<OrderItems>> GetAllOrderItemsAsync();
        Task<OrderItems> GetOrderItemsByIdAsync(int orderItemsId);
        Task AddOrderItemsAsync(OrderItems oi);
        void UpdateOrderItems(OrderItems oi);
        void DeleteOrderItems(OrderItems oi);
    }
}
