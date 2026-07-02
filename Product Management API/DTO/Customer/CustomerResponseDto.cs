using Product_Management_API.DTO.OrderItems;
using Product_Management_API.DTO.Orders;

namespace Product_Management_API.DTO.Customer
{
    public class CustomerResponseDto
    {
        public int CustomerId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string? PhoneNumber { get; set; }

        public ICollection<OrdersResponseDto> Orders { get; set; } = new List<OrdersResponseDto>();
        //public ICollection<OrderItemsResponseDto> OrderItems { get; set; } = new List<OrderItemsResponseDto>(); 
    }
    
}
