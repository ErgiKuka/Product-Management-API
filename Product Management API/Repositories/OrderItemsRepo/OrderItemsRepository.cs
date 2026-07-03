using Product_Management_API.Data;
using Microsoft.EntityFrameworkCore;
using Product_Management_API.Data.Entities;

namespace Product_Management_API.Repositories.OrderItemsRepo
{
    public class OrderItemsRepository : IOrderItemsRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger<OrderItemsRepository> _logger;

        public OrderItemsRepository(AppDbContext context, ILogger<OrderItemsRepository> logger)
        {
            _context = context;
            _logger = logger;
        }
        public async Task AddOrderItemsAsync(OrderItems oi)
        {
            await _context.OrderItems.AddAsync(oi);
        }

        public void DeleteOrderItems(OrderItems oi)
        {
            _context.OrderItems.Remove(oi);
        }

        public async Task<IEnumerable<OrderItems>> GetAllOrderItemsAsync()
        {
            var query = _context.OrderItems.Include(p => p.Orders)
                                           .Include(p => p.Product)
                                           .AsQueryable();

            return await query.ToListAsync();
        }

        public async Task<OrderItems> GetOrderItemsByIdAsync(int orderItemsId)
        {
            return await _context.OrderItems.Include(p => p.Orders)
                                            .Include(p => p.Product)
                                            .ThenInclude(p => p.OrderItems)
                                            .FirstOrDefaultAsync(oi => oi.OrderItemId == orderItemsId);
        }

        public void UpdateOrderItems(OrderItems oi)
        {
            _context.OrderItems.Update(oi);
        }
    }
}
