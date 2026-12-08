using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LinqControlWork.Variant2_Shop;

[Table("customers")]
public class ShopClient
{
    [Key]
    [Column("id")]
    public int ClientId { get; set; }

    [Column("name")]
    public string ClientName { get; set; } = string.Empty;

    [Column("city")]
    public string CityName { get; set; } = string.Empty;

    public List<ClientOrder> ClientOrders { get; set; } = new();
}

[Table("products")]
public class StoreProduct
{
    [Key]
    [Column("id")]
    public int ProductId { get; set; }

    [Column("name")]
    public string ProductTitle { get; set; } = string.Empty;

    [Column("category")]
    public string CategoryTitle { get; set; } = string.Empty;

    [Column("price")]
    public decimal UnitPrice { get; set; }
}

[Table("orders")]
public class ClientOrder
{
    [Key]
    [Column("id")]
    public int OrderId { get; set; }

    [Column("customer_id")]
    public int ClientId { get; set; }

    [Column("order_date")]
    public DateTime CreatedAt { get; set; }

    [ForeignKey(nameof(ClientId))]
    public ShopClient? Client { get; set; }

    public List<OrderLineItem> LineItems { get; set; } = new();
}

[Table("order_items")]
public class OrderLineItem
{
    [Key]
    [Column("id")]
    public int LineItemId { get; set; }

    [Column("order_id")]
    public int OrderId { get; set; }

    [Column("product_id")]
    public int ProductId { get; set; }

    [Column("qty")]
    public int Quantity { get; set; }

    [ForeignKey(nameof(OrderId))]
    public ClientOrder? Order { get; set; }

    [ForeignKey(nameof(ProductId))]
    public StoreProduct? Product { get; set; }
}

public class StorefrontSession : DbContext
{
    public DbSet<ShopClient> Customers { get; set; }
    public DbSet<StoreProduct> Products { get; set; }
    public DbSet<ClientOrder> Orders { get; set; }
    public DbSet<OrderLineItem> OrderItems { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=shop_db;Username=postgres;Password=1234");
    }
}