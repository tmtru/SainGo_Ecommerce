using System;
using System.Collections.Generic;

namespace Infrastructure.Models;

public partial class Order
{
    public string Id { get; set; } = null!;

    public string OrderNumber { get; set; } = null!;

    public string CustomerId { get; set; } = null!;

    public string StoreId { get; set; } = null!;

    public string StatusId { get; set; } = null!;

    public string? DeliveryType { get; set; }

    public string? DeliveryAddressId { get; set; }

    public string? DeliveryAddressText { get; set; }

    public string? DeliveryPhone { get; set; }

    public string? DeliveryNote { get; set; }

    public DateTime? RequestedDeliveryTime { get; set; }

    public DateTime? EstimatedDeliveryTime { get; set; }

    public DateTime? ActualDeliveryTime { get; set; }

    public decimal Subtotal { get; set; }

    public decimal? DeliveryFee { get; set; }

    public decimal? ServiceFee { get; set; }

    public decimal? DiscountAmount { get; set; }

    public decimal? TaxAmount { get; set; }

    public decimal TotalAmount { get; set; }

    public string? PaymentMethod { get; set; }

    public string? PaymentStatus { get; set; }

    public DateTime? PaidAt { get; set; }

    public string? SpecialInstructions { get; set; }

    public string? CancellationReason { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }

    public virtual User Customer { get; set; } = null!;

    public virtual Useraddress? DeliveryAddress { get; set; }

    public virtual ICollection<Orderitem> Orderitems { get; set; } = new List<Orderitem>();

    public virtual ICollection<Productreview> Productreviews { get; set; } = new List<Productreview>();

    public virtual Orderstatus Status { get; set; } = null!;

    public virtual Store Store { get; set; } = null!;

    public virtual ICollection<Storereview> Storereviews { get; set; } = new List<Storereview>();

    public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
