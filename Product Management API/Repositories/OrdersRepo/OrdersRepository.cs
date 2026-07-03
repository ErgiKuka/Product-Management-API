using Product_Management_API.Data;
using Microsoft.EntityFrameworkCore;
using Product_Management_API.Data.Entities;

namespace Product_Management_API.Repositories.OrdersRepo
{
    public class OrdersRepository : IOrdersRepository
    {
        private readonly AppDbContext _context;

        public OrdersRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddOrderAsync(Orders orders)
        {
            await _context.Orders.AddAsync(orders);
        }

        public async Task<IEnumerable<Orders>> GetOrdersByCustomerIdAsync(int customerId)
        {
            return await _context.Orders.Where(o => o.CustomerId == customerId)
                                        .ToListAsync();
        }
        public void DeleteOrder(Orders orders)
        {
            _context.Orders.Remove(orders);
        }

        public async Task<IEnumerable<Orders>> GetAllOrdersAsync(int? customerId)
        {
            var query = _context.Orders.Include(p => p.Customer)
                                        .Include(p => p.OrderItems)
                                        .ThenInclude(oi => oi.Product)
                                        .AsQueryable();

            if (customerId.HasValue)
            {
                query = query.Where(p => p.CustomerId == customerId.Value);
            }

            return await query.ToListAsync();
        }

        public async Task<Orders> GetOrderByIdAsync(int ordersId)
        {
            return await _context.Orders.Include(o => o.Customer)
                                        .Include(o => o.OrderItems)
                                        .ThenInclude(oi => oi.Product)
                                        .FirstOrDefaultAsync(o => o.OrderId == ordersId);
        }

        public void UpdateOrder(Orders orders)
        {
            _context.Orders.Update(orders);
        }

        public async Task<List<OrderItems>> GetOrderItemsByProductIdAsync(int productId)
        {
            return await _context.OrderItems.Include(o => o.Orders)
                                            .Where(o => o.ProductId == productId)
                                            .ToListAsync();
        }
    }
}
