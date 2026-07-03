using AutoMapper;
using Product_Management_API.Data.Entities;
using Product_Management_API.DTO.OrderItems;
using Product_Management_API.UOW;

namespace Product_Management_API.Services.OrderItemsService
{
    public class OrderItemsService : IOrderItemsService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<OrderItemsService> _logger;
        private readonly IMapper _mapper;

        public OrderItemsService(IUnitOfWork unitOfWork
                            , ILogger<OrderItemsService> logger
                            , IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }

        public async Task<OrderItemsResponseDto> AddItemToOrderAsync(OrderItemsCreateDto dto)
        {
            Orders? order = await _unitOfWork.Orders.GetOrderByIdAsync(dto.OrderId);
            if (order == null)
            {
                _logger.LogWarning("Order with ID {dto.OrderId} not found.", dto.OrderId);
                throw new KeyNotFoundException($"Order with ID {dto.OrderId} not found.");
            }

            Product? product = await _unitOfWork.Product.GetByIdAsync(dto.ProductId);
            if (product == null)
            {
                _logger.LogWarning("Product with ID {dto.ProductId} not found.", dto.ProductId);
                throw new KeyNotFoundException($"Product with ID {dto.ProductId} not found.");
            }

            var orderItem = new OrderItems
            {
                OrderId = dto.OrderId,
                ProductId = dto.ProductId,
                ProductName = product.ProductName,
                Quantity = dto.Quantity,
                UnitPrice = product.Price,
            };

            await _unitOfWork.OrderItems.AddOrderItemsAsync(orderItem);
            _logger.LogInformation("OrderItem added to Order with ID {dto.OrderId}.", dto.OrderId);
            CalculateTotalAmmount(dto.OrderId);
            _logger.LogInformation("Total amount for Order with ID {dto.OrderId} recalculated.", dto.OrderId);
            await _unitOfWork.CompleteAsync();
            return _mapper.Map<OrderItemsResponseDto>(orderItem);
        }

        public async Task DeleteOrderItemAsync(int id)
        {
            var orderid = await _unitOfWork.OrderItems.GetOrderItemsByIdAsync(id);
            if (orderid == null)
            {
                _logger.LogWarning("OrderItem with ID {id} not found for deletion.", id);
                throw new KeyNotFoundException($"OrderItem with ID {id} not found.");
            }
            _unitOfWork.OrderItems.DeleteOrderItems(orderid);
            await _unitOfWork.CompleteAsync();
            _logger.LogInformation("OrderItem with ID {id} has been deleted.", id);
        }

        public async Task<OrderItemsResponseDto> GetOrderItemByIdAsync(int id)
        {
            var orderItem = await _unitOfWork.OrderItems.GetOrderItemsByIdAsync(id);
            if (orderItem == null)
            {
                _logger.LogWarning("OrderItem with ID {id} not found.", id);
                throw new KeyNotFoundException($"OrderItem with ID {id} not found.");
            }
            _logger.LogInformation("OrderItem with ID {id} retrieved successfully.", id);
            return _mapper.Map<OrderItemsResponseDto>(orderItem);
        }

        public async Task<IEnumerable<OrderItemsResponseDto>> GetOrderItemsAsync()
        {
            var orderItems = await _unitOfWork.OrderItems.GetAllOrderItemsAsync();
            _logger.LogInformation("Retrived {OrderItems} from database.", orderItems.Count());

            return _mapper.Map<IEnumerable<OrderItemsResponseDto>>(orderItems).ToList();
        }

        public async Task UpdateOrderItemAsync(int id, OrderItemsUpdateDto dto)
        {
            var orderItem = await _unitOfWork.OrderItems.GetOrderItemsByIdAsync(id);
            if (orderItem == null)
            {
                _logger.LogWarning("OrderItem with ID {id} not found for update.", id);
                throw new KeyNotFoundException($"OrderItem with ID {id} not found.");
            }

            orderItem.Quantity = dto.Quantity;
            orderItem.ProductId = dto.ProductId;
            orderItem.OrderId = dto.OrderId;
            _logger.LogInformation("OrderItem with ID {id} updated with new values.", id);
            CalculateTotalAmmount(dto.OrderId);
            _logger.LogInformation("Total amount for Order with ID {dto.OrderId} recalculated after update.", dto.OrderId);
            _unitOfWork.OrderItems.UpdateOrderItems(orderItem);
            _logger.LogInformation("Total amount for Order with ID {dto.OrderId} recalculated after update.", dto.OrderId);
            await _unitOfWork.CompleteAsync();
            _logger.LogInformation("OrderItem with ID {id} updated successfully.", id);
        }

        public async Task CalculateTotalAmmount(int id)
        {
            _logger.LogInformation("Calculating total amount for OrderItem with ID {id}.", id);
            Orders? order = await _unitOfWork.Orders.GetOrderByIdAsync(id);
            if (order == null)
            {
                _logger.LogWarning("OrderItem with ID {id} not found for total amount calculation.", id);
                throw new KeyNotFoundException($"OrderItem with ID {id} not found.");
            }

            order.TotalAmount = order.OrderItems.Sum(item => item.Quantity * item.UnitPrice);

            _unitOfWork.Orders.UpdateOrder(order);
            _logger.LogInformation("Total amount for Order with ID {dto.OrderId} recalculated.", order.OrderId);
        }
    }
}