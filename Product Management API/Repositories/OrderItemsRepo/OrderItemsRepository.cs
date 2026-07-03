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
        public async Task AddOrderAsync(OrderItems oi)
        {
            await _context.OrderItems.AddAsync(oi);
        }

        public void DeleteOrder(OrderItems oi)
        {
            _context.OrderItems.Remove(oi);
        }

        public async Task<IEnumerable<OrderItems>> GetAllOrdersAsync()
        {
            var query = _context.OrderItems.Include(p => p.Orders)
                                           .Include(p => p.Product)
                                           .AsQueryable();

            return await query.ToListAsync();
        }

        public async Task<OrderItems> GetOrderByIdAsync(int orderItemsId)
        {
            return await _context.OrderItems.Include(p => p.Orders)
                                            .Include(p => p.Product)
                                            .FirstOrDefaultAsync(oi => oi.OrderItemId == orderItemsId);
        }

        public void UpdateOrder(OrderItems oi)
        {
            _context.OrderItems.Update(oi);
        }
    }
}
