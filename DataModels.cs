using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class User
{
    [Key]
    public int Id { get; set; }
    [Required]
    public string Role { get; set; } = null!;
    [Required]
    public string FullName { get; set; } = null!;
    [Required]
    public string Login { get; set; } = null!;
    [Required]
    public string Password { get; set; } = null!;
}

public class PickupPoint
{
    [Key]
    public int Id { get; set; }
    [Required]
    [Column(TypeName = "nvarchar(200)")]
    public string Address { get; set; } = null!;
}

public class Order
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    [Required]
    public DateTime OrderDate { get; set; }

    [Required]
    public DateTime DeliveryDate { get; set; }

    [Required]
    public int PickupPointId { get; set; }
    public PickupPoint PickupPoint { get; set; } = null!;

    [Required]
    public string CustomerFullName { get; set; } = null!;

    [Required]
    public int PickupCode { get; set; }

    [Required]
    public string Status { get; set; } = null!;

    public List<OrderItem> Items { get; set; } = new List<OrderItem>();
}

public class OrderItem
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;

    [Required]
    [StringLength(10)]
    public string ProductArticle { get; set; } = null!;
    public Product Product { get; set; } = null!;

    [Required]
    public int Quantity { get; set; }
}

public class Product
{
    [Key]
    [StringLength(10)]
    public string Article { get; set; } = null!;

    [Required]
    public string Name { get; set; } = null!;

    [Required]
    public string Unit { get; set; } = null!;

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    [Required]
    public string Supplier { get; set; } = null!;

    [Required]
    public string Manufacturer { get; set; } = null!;

    [Required]
    public string Category { get; set; } = null!;

    [Required]
    public int Discount { get; set; }

    [Required]
    public int StockQuantity { get; set; }

    public string? Description { get; set; }
    public string? PhotoPath { get; set; }

    public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}