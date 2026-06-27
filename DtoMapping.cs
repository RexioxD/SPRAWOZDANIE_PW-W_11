using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab11.Dto
{
    public record ProductResponse(Guid Id, string Name, string Description, decimal Price, bool Available, string Sku);
    public record CustomerResponse(Guid Id, string FullName, string Email, string PhoneNumber, bool IsActive);
    public record OrderItemResponse(Guid ProductId, string ProductName, int Quantity, decimal UnitPrice, decimal Subtotal);
    public record OrderResponse(Guid Id, CustomerResponse Customer, DateTime OrderDate, string Status, List<OrderItemResponse> Items, decimal TotalAmount, int TotalItems);
    public record PagedResponse<T>(List<T> Items, int TotalCount, int Page, int PageSize)
    {
        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
        public bool HasNextPage => Page < TotalPages;
    }

    public class Product { public Guid Id { get; set; } public string Name { get; set; } = ""; public string Description { get; set; } = ""; public decimal SellingPrice { get; set; } public bool IsInStock { get; set; } public string Sku { get; set; } = ""; }
    public class Customer { public Guid Id { get; set; } public string FirstName { get; set; } = ""; public string LastName { get; set; } = ""; public string Email { get; set; } = ""; public string Phone { get; set; } = ""; public bool Active { get; set; } }
    public class OrderItem { public Guid Id { get; set; } public Product Product { get; set; } = null!; public int Quantity { get; set; } public decimal Price { get; set; } }
    public class Order { public Guid Id { get; set; } public Customer Customer { get; set; } = null!; public DateTime OrderDate { get; set; } public OrderStatus Status { get; set; } public List<OrderItem> Items { get; set; } = []; public decimal TotalAmount => Items.Sum(i => i.Quantity * i.Price); public int TotalItems => Items.Sum(i => i.Quantity); }
    public enum OrderStatus { Pending, Shipped, Delivered, Cancelled }

    public static class ManualMapper
    {
        public static ProductResponse ToResponse(this Product p) => new(p.Id, p.Name, p.Description, p.SellingPrice, p.IsInStock, p.Sku);
        public static CustomerResponse ToResponse(this Customer c) => new(c.Id, $"{c.FirstName} {c.LastName}", c.Email, c.Phone, c.Active);
        public static OrderItemResponse ToResponse(this OrderItem i) => new(i.Product.Id, i.Product.Name, i.Quantity, i.Price, i.Quantity * i.Price);
        public static OrderResponse ToResponse(this Order o) => new(o.Id, o.Customer.ToResponse(), o.OrderDate, o.Status.ToString(), o.Items.Select(i => i.ToResponse()).ToList(), o.TotalAmount, o.TotalItems);
    }
}
