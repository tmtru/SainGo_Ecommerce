using System;
using System.Collections.Generic;
using Infrastructure.Models;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace Infrastructure.Data;

public partial class SaingomartContext : DbContext
{
    public SaingomartContext()
    {
    }

    public SaingomartContext(DbContextOptions<SaingomartContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Banner> Banners { get; set; }

    public virtual DbSet<Brand> Brands { get; set; }

    public virtual DbSet<Cart> Carts { get; set; }

    public virtual DbSet<Cartitem> Cartitems { get; set; }

    public virtual DbSet<Coupon> Coupons { get; set; }

    public virtual DbSet<Couponapplicability> Couponapplicabilities { get; set; }

    public virtual DbSet<Inventory> Inventories { get; set; }

    public virtual DbSet<Logerror> Logerrors { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<Notificationpreference> Notificationpreferences { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<Orderitem> Orderitems { get; set; }

    public virtual DbSet<Orderstatus> Orderstatuses { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<Productmaincategory> Productmaincategories { get; set; }

    public virtual DbSet<Productreview> Productreviews { get; set; }

    public virtual DbSet<Productsubcategory> Productsubcategories { get; set; }

    public virtual DbSet<Productvariant> Productvariants { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Saleprogram> Saleprograms { get; set; }

    public virtual DbSet<Store> Stores { get; set; }

    public virtual DbSet<Storecategory> Storecategories { get; set; }

    public virtual DbSet<Storehour> Storehours { get; set; }

    public virtual DbSet<Storereview> Storereviews { get; set; }

    public virtual DbSet<Systemsetting> Systemsettings { get; set; }

    public virtual DbSet<Transaction> Transactions { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Useraddress> Useraddresses { get; set; }

    public virtual DbSet<Usercoupon> Usercoupons { get; set; }

    public virtual DbSet<Useremailverificationtoken> Useremailverificationtokens { get; set; }

    public virtual DbSet<Usertoken> Usertokens { get; set; }

//    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
//        => optionsBuilder.UseMySql("server=localhost;user=root;password=123;database=saingomart", ServerVersion.Parse("8.0.39-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_unicode_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Banner>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("banners");

            entity.HasIndex(e => e.IsActive, "IX_Banners_IsActive");

            entity.HasIndex(e => e.Position, "IX_Banners_Position");

            entity.Property(e => e.Id)
                .HasMaxLength(36)
                .HasColumnName("ID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.DeletedAt).HasColumnType("timestamp");
            entity.Property(e => e.DisplayOrder).HasDefaultValueSql("'0'");
            entity.Property(e => e.EndDate).HasColumnType("timestamp");
            entity.Property(e => e.ImageUrl).HasMaxLength(500);
            entity.Property(e => e.IsActive).HasDefaultValueSql("'1'");
            entity.Property(e => e.LinkUrl).HasMaxLength(500);
            entity.Property(e => e.Position).HasColumnType("enum('home_hero','home_deals','category_top')");
            entity.Property(e => e.StartDate).HasColumnType("timestamp");
            entity.Property(e => e.Title).HasMaxLength(255);
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
        });

        modelBuilder.Entity<Brand>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("brands");

            entity.HasIndex(e => e.Name, "IX_Brands_Name");

            entity.HasIndex(e => e.Slug, "IX_Brands_Slug").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(36)
                .HasColumnName("ID");
            entity.Property(e => e.ContactInfo).HasColumnType("text");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.DeletedAt).HasColumnType("timestamp");
            entity.Property(e => e.Description).HasColumnType("text");
            entity.Property(e => e.IsActive).HasDefaultValueSql("'1'");
            entity.Property(e => e.LogoUrl).HasMaxLength(500);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Slug).HasMaxLength(100);
            entity.Property(e => e.Website).HasMaxLength(255);
        });

        modelBuilder.Entity<Cart>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("carts");

            entity.HasIndex(e => e.StoreId, "FK_Carts_StoreID");

            entity.HasIndex(e => e.UserId, "IX_Carts_UserID");

            entity.HasIndex(e => new { e.UserId, e.StoreId }, "UQ_Carts_UserID_StoreID").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(36)
                .HasColumnName("ID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.DeletedAt).HasColumnType("timestamp");
            entity.Property(e => e.StoreId)
                .HasMaxLength(36)
                .HasColumnName("StoreID");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.UserId)
                .HasMaxLength(36)
                .HasColumnName("UserID");

            entity.HasOne(d => d.Store).WithMany(p => p.Carts)
                .HasForeignKey(d => d.StoreId)
                .HasConstraintName("FK_Carts_StoreID");

            entity.HasOne(d => d.User).WithMany(p => p.Carts)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Carts_UserID");
        });

        modelBuilder.Entity<Cartitem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("cartitems");

            entity.HasIndex(e => e.ProductVariantId, "FK_CartItems_ProductVariantID");

            entity.HasIndex(e => e.CartId, "IX_CartItems_CartID");

            entity.HasIndex(e => e.ProductId, "IX_CartItems_ProductID");

            entity.HasIndex(e => new { e.CartId, e.ProductId, e.ProductVariantId }, "UQ_CartItems_CartID_ProductID_VariantID").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(36)
                .HasColumnName("ID");
            entity.Property(e => e.CartId)
                .HasMaxLength(36)
                .HasColumnName("CartID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.DeletedAt).HasColumnType("timestamp");
            entity.Property(e => e.ProductId)
                .HasMaxLength(36)
                .HasColumnName("ProductID");
            entity.Property(e => e.ProductVariantId)
                .HasMaxLength(36)
                .HasColumnName("ProductVariantID");
            entity.Property(e => e.Quantity).HasDefaultValueSql("'1'");
            entity.Property(e => e.UnitPrice).HasPrecision(10, 2);
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");

            entity.HasOne(d => d.Cart).WithMany(p => p.Cartitems)
                .HasForeignKey(d => d.CartId)
                .HasConstraintName("FK_CartItems_CartID");

            entity.HasOne(d => d.Product).WithMany(p => p.Cartitems)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("FK_CartItems_ProductID");

            entity.HasOne(d => d.ProductVariant).WithMany(p => p.Cartitems)
                .HasForeignKey(d => d.ProductVariantId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_CartItems_ProductVariantID");
        });

        modelBuilder.Entity<Coupon>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("coupons");

            entity.HasIndex(e => e.Code, "Code");

            entity.HasIndex(e => e.ApplicableTo, "IX_Coupons_ApplicableTo");

            entity.HasIndex(e => new { e.StartDate, e.EndDate }, "IX_Coupons_StartDate_EndDate");

            entity.Property(e => e.Id)
                .HasMaxLength(36)
                .HasColumnName("ID");
            entity.Property(e => e.ApplicableTo).HasColumnType("enum('all_stores','specific_stores','specific_categories','specific_products')");
            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.DeletedAt).HasColumnType("timestamp");
            entity.Property(e => e.Description).HasColumnType("text");
            entity.Property(e => e.EndDate).HasColumnType("timestamp");
            entity.Property(e => e.IsActive).HasDefaultValueSql("'1'");
            entity.Property(e => e.MaxDiscountAmount).HasPrecision(10, 2);
            entity.Property(e => e.MinOrderAmount)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'");
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.PerUserLimit).HasDefaultValueSql("'1'");
            entity.Property(e => e.StartDate).HasColumnType("timestamp");
            entity.Property(e => e.Type).HasColumnType("enum('percentage','fixed_amount','free_shipping')");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.UsedCount).HasDefaultValueSql("'0'");
            entity.Property(e => e.Value).HasPrecision(10, 2);
        });

        modelBuilder.Entity<Couponapplicability>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("couponapplicability");

            entity.HasIndex(e => e.ApplicableItemId, "IX_CouponApplicability_ApplicableItemID");

            entity.HasIndex(e => e.CouponId, "IX_CouponApplicability_CouponID");

            entity.HasIndex(e => new { e.CouponId, e.ApplicableItemId, e.ItemType }, "UQ_CouponApplicability").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(36)
                .HasColumnName("ID");
            entity.Property(e => e.ApplicableItemId)
                .HasMaxLength(36)
                .HasColumnName("ApplicableItemID");
            entity.Property(e => e.CouponId)
                .HasMaxLength(36)
                .HasColumnName("CouponID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.ItemType).HasColumnType("enum('store','category','product')");

            entity.HasOne(d => d.Coupon).WithMany(p => p.Couponapplicabilities)
                .HasForeignKey(d => d.CouponId)
                .HasConstraintName("FK_CouponApplicability_CouponID");
        });

        modelBuilder.Entity<Inventory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("inventory");

            entity.HasIndex(e => e.ProductVariantId, "FK_Inventory_ProductVariantID");

            entity.HasIndex(e => e.ProductId, "IX_Inventory_ProductID");

            entity.HasIndex(e => e.Quantity, "IX_Inventory_Quantity");

            entity.HasIndex(e => e.StoreId, "IX_Inventory_StoreID");

            entity.Property(e => e.Id)
                .HasMaxLength(36)
                .HasColumnName("ID");
            entity.Property(e => e.AvailableQuantity).HasComputedColumnSql("`Quantity` - `ReservedQuantity`", false);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.LastRestockedAt).HasColumnType("timestamp");
            entity.Property(e => e.LastSoldAt).HasColumnType("timestamp");
            entity.Property(e => e.ProductId)
                .HasMaxLength(36)
                .HasColumnName("ProductID");
            entity.Property(e => e.ProductVariantId)
                .HasMaxLength(36)
                .HasColumnName("ProductVariantID");
            entity.Property(e => e.ReservedQuantity).HasDefaultValueSql("'0'");
            entity.Property(e => e.StoreId)
                .HasMaxLength(36)
                .HasColumnName("StoreID");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");

            entity.HasOne(d => d.Product).WithMany(p => p.Inventories)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Inventory_ProductID");

            entity.HasOne(d => d.ProductVariant).WithMany(p => p.Inventories)
                .HasForeignKey(d => d.ProductVariantId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Inventory_ProductVariantID");

            entity.HasOne(d => d.Store).WithMany(p => p.Inventories)
                .HasForeignKey(d => d.StoreId)
                .HasConstraintName("FK_Inventory_StoreID");
        });

        modelBuilder.Entity<Logerror>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("logerror");

            entity.Property(e => e.Id)
                .HasMaxLength(36)
                .HasColumnName("ID");
            entity.Property(e => e.CreateBy).HasMaxLength(255);
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.LogContent).HasMaxLength(10000);
            entity.Property(e => e.ProcessContent).HasMaxLength(4000);
            entity.Property(e => e.StatusId).HasColumnName("StatusID");
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("notifications");

            entity.HasIndex(e => e.IsRead, "IX_Notifications_IsRead");

            entity.HasIndex(e => new { e.RelatedId, e.RelatedTable }, "IX_Notifications_Related");

            entity.HasIndex(e => e.Type, "IX_Notifications_Type");

            entity.HasIndex(e => e.UserId, "IX_Notifications_UserID");

            entity.Property(e => e.Id)
                .HasMaxLength(36)
                .HasColumnName("ID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.DeletedAt).HasColumnType("timestamp");
            entity.Property(e => e.IsRead).HasDefaultValueSql("'0'");
            entity.Property(e => e.Message).HasColumnType("text");
            entity.Property(e => e.RelatedId)
                .HasMaxLength(36)
                .HasColumnName("RelatedID");
            entity.Property(e => e.RelatedTable).HasMaxLength(50);
            entity.Property(e => e.SendMethod)
                .HasDefaultValueSql("'in_app'")
                .HasColumnType("enum('in_app','email','sms','push')");
            entity.Property(e => e.Title).HasMaxLength(255);
            entity.Property(e => e.Type).HasMaxLength(50);
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.UserId)
                .HasMaxLength(36)
                .HasColumnName("UserID");

            entity.HasOne(d => d.User).WithMany(p => p.Notifications)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_Notifications_UserID");
        });

        modelBuilder.Entity<Notificationpreference>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("notificationpreferences");

            entity.HasIndex(e => e.UserId, "IX_NotificationPreferences_UserID");

            entity.HasIndex(e => new { e.UserId, e.NotificationType }, "UQ_NotificationPreferences_User_Type").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(36)
                .HasColumnName("ID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.NotificationType).HasMaxLength(50);
            entity.Property(e => e.ReceiveEmail).HasDefaultValueSql("'0'");
            entity.Property(e => e.ReceiveInApp).HasDefaultValueSql("'1'");
            entity.Property(e => e.ReceivePush).HasDefaultValueSql("'1'");
            entity.Property(e => e.ReceiveSms)
                .HasDefaultValueSql("'0'")
                .HasColumnName("ReceiveSMS");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.UserId)
                .HasMaxLength(36)
                .HasColumnName("UserID");

            entity.HasOne(d => d.User).WithMany(p => p.Notificationpreferences)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_NotificationPreferences_UserID");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("orders");

            entity.HasIndex(e => e.DeliveryAddressId, "FK_Orders_DeliveryAddressID");

            entity.HasIndex(e => e.CreatedAt, "IX_Orders_CreatedAt");

            entity.HasIndex(e => e.CustomerId, "IX_Orders_CustomerID");

            entity.HasIndex(e => e.PaymentStatus, "IX_Orders_PaymentStatus");

            entity.HasIndex(e => e.StatusId, "IX_Orders_StatusID");

            entity.HasIndex(e => e.StoreId, "IX_Orders_StoreID");

            entity.HasIndex(e => e.OrderNumber, "OrderNumber").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(36)
                .HasColumnName("ID");
            entity.Property(e => e.ActualDeliveryTime).HasColumnType("timestamp");
            entity.Property(e => e.CancellationReason).HasColumnType("text");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.CustomerId)
                .HasMaxLength(36)
                .HasColumnName("CustomerID");
            entity.Property(e => e.DeletedAt).HasColumnType("timestamp");
            entity.Property(e => e.DeliveryAddressId)
                .HasMaxLength(36)
                .HasColumnName("DeliveryAddressID");
            entity.Property(e => e.DeliveryAddressText).HasColumnType("text");
            entity.Property(e => e.DeliveryFee)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'");
            entity.Property(e => e.DeliveryNote).HasColumnType("text");
            entity.Property(e => e.DeliveryPhone).HasMaxLength(20);
            entity.Property(e => e.DeliveryType)
                .HasDefaultValueSql("'home_delivery'")
                .HasColumnType("enum('home_delivery','store_pickup')");
            entity.Property(e => e.DiscountAmount)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'");
            entity.Property(e => e.EstimatedDeliveryTime).HasColumnType("timestamp");
            entity.Property(e => e.OrderNumber).HasMaxLength(20);
            entity.Property(e => e.PaidAt).HasColumnType("timestamp");
            entity.Property(e => e.PaymentMethod)
                .HasMaxLength(10)
                .HasDefaultValueSql("'cash'");
            entity.Property(e => e.PaymentStatus)
                .HasDefaultValueSql("'pending'")
                .HasColumnType("enum('pending','paid','failed','refunded')");
            entity.Property(e => e.RequestedDeliveryTime).HasColumnType("timestamp");
            entity.Property(e => e.ServiceFee)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'");
            entity.Property(e => e.SpecialInstructions).HasColumnType("text");
            entity.Property(e => e.StatusId)
                .HasMaxLength(36)
                .HasColumnName("StatusID");
            entity.Property(e => e.StoreId)
                .HasMaxLength(36)
                .HasColumnName("StoreID");
            entity.Property(e => e.Subtotal).HasPrecision(10, 2);
            entity.Property(e => e.TaxAmount)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'");
            entity.Property(e => e.TotalAmount).HasPrecision(10, 2);
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");

            entity.HasOne(d => d.Customer).WithMany(p => p.Orders)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Orders_CustomerID");

            entity.HasOne(d => d.DeliveryAddress).WithMany(p => p.Orders)
                .HasForeignKey(d => d.DeliveryAddressId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Orders_DeliveryAddressID");

            entity.HasOne(d => d.Status).WithMany(p => p.Orders)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Orders_StatusID");

            entity.HasOne(d => d.Store).WithMany(p => p.Orders)
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Orders_StoreID");
        });

        modelBuilder.Entity<Orderitem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("orderitems");

            entity.HasIndex(e => e.ProductVariantId, "FK_OrderItems_ProductVariantID");

            entity.HasIndex(e => e.OrderId, "IX_OrderItems_OrderID");

            entity.HasIndex(e => e.ProductId, "IX_OrderItems_ProductID");

            entity.Property(e => e.Id)
                .HasMaxLength(36)
                .HasColumnName("ID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.DeletedAt).HasColumnType("timestamp");
            entity.Property(e => e.OrderId)
                .HasMaxLength(36)
                .HasColumnName("OrderID");
            entity.Property(e => e.ProductId)
                .HasMaxLength(36)
                .HasColumnName("ProductID");
            entity.Property(e => e.ProductName).HasMaxLength(255);
            entity.Property(e => e.ProductSku)
                .HasMaxLength(100)
                .HasColumnName("ProductSKU");
            entity.Property(e => e.ProductVariantId)
                .HasMaxLength(36)
                .HasColumnName("ProductVariantID");
            entity.Property(e => e.Quantity).HasDefaultValueSql("'1'");
            entity.Property(e => e.SpecialInstructions).HasColumnType("text");
            entity.Property(e => e.TotalPrice).HasPrecision(10, 2);
            entity.Property(e => e.UnitPrice).HasPrecision(10, 2);
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.VariantName).HasMaxLength(100);

            entity.HasOne(d => d.Order).WithMany(p => p.Orderitems)
                .HasForeignKey(d => d.OrderId)
                .HasConstraintName("FK_OrderItems_OrderID");

            entity.HasOne(d => d.Product).WithMany(p => p.Orderitems)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrderItems_ProductID");

            entity.HasOne(d => d.ProductVariant).WithMany(p => p.Orderitems)
                .HasForeignKey(d => d.ProductVariantId)
                .HasConstraintName("FK_OrderItems_ProductVariantID");
        });

        modelBuilder.Entity<Orderstatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("orderstatuses");

            entity.HasIndex(e => e.Name, "Name").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(36)
                .HasColumnName("ID");
            entity.Property(e => e.Color).HasMaxLength(7);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.DeletedAt).HasColumnType("timestamp");
            entity.Property(e => e.Description).HasColumnType("text");
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("products");

            entity.HasIndex(e => e.MainCategoryId, "FK_Products_MainCategoryID");

            entity.HasIndex(e => e.SubCategoryId, "FK_Products_SubCategoryID");

            entity.HasIndex(e => e.Barcode, "IX_Products_Barcode");

            entity.HasIndex(e => e.BasePrice, "IX_Products_BasePrice");

            entity.HasIndex(e => e.BrandId, "IX_Products_BrandID");

            entity.HasIndex(e => e.CurrentSaleProgramId, "IX_Products_CurrentSaleProgramID");

            entity.HasIndex(e => e.ExpiryDate, "IX_Products_ExpiryDate");

            entity.HasIndex(e => e.IsAvailable, "IX_Products_IsAvailable");

            entity.HasIndex(e => e.IsFeatured, "IX_Products_IsFeatured");

            entity.HasIndex(e => e.IsOnSale, "IX_Products_IsOnSale");

            entity.HasIndex(e => e.Sku, "IX_Products_SKU");

            entity.HasIndex(e => new { e.StoreId, e.MainCategoryId }, "IX_Products_StoreID_MainCategoryID");

            entity.HasIndex(e => new { e.StoreId, e.SubCategoryId }, "IX_Products_StoreID_SubCategoryID");

            entity.HasIndex(e => new { e.StoreId, e.Sku }, "UQ_Products_StoreID_SKU");

            entity.HasIndex(e => new { e.StoreId, e.Slug }, "UQ_Products_StoreID_Slug");

            entity.Property(e => e.Id)
                .HasMaxLength(36)
                .HasColumnName("ID");
            entity.Property(e => e.AverageRating)
                .HasPrecision(3, 2)
                .HasDefaultValueSql("'0.00'");
            entity.Property(e => e.Barcode).HasMaxLength(50);
            entity.Property(e => e.BasePrice).HasPrecision(10, 2);
            entity.Property(e => e.BrandId)
                .HasMaxLength(36)
                .HasColumnName("BrandID");
            entity.Property(e => e.CostPrice).HasPrecision(10, 2);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.CurrentSaleProgramId)
                .HasMaxLength(36)
                .HasColumnName("CurrentSaleProgramID");
            entity.Property(e => e.DeletedAt).HasColumnType("timestamp");
            entity.Property(e => e.Description).HasColumnType("text");
            entity.Property(e => e.Dimensions).HasMaxLength(50);
            entity.Property(e => e.DisplayOrder).HasDefaultValueSql("'0'");
            entity.Property(e => e.HasExpiryDate).HasDefaultValueSql("'0'");
            entity.Property(e => e.ImageUrls).HasColumnType("json");
            entity.Property(e => e.IsAvailable).HasDefaultValueSql("'1'");
            entity.Property(e => e.IsFeatured).HasDefaultValueSql("'0'");
            entity.Property(e => e.IsFreshProduct).HasDefaultValueSql("'0'");
            entity.Property(e => e.IsOnSale).HasComputedColumnSql("`CurrentSaleProgramID` is not null", false);
            entity.Property(e => e.IsOrganic).HasDefaultValueSql("'0'");
            entity.Property(e => e.LowStockThreshold).HasDefaultValueSql("'10'");
            entity.Property(e => e.MainCategoryId)
                .HasMaxLength(36)
                .HasColumnName("MainCategoryID");
            entity.Property(e => e.MaxOrderQuantity).HasDefaultValueSql("'999'");
            entity.Property(e => e.MetaDescription).HasColumnType("text");
            entity.Property(e => e.MetaTitle).HasMaxLength(255);
            entity.Property(e => e.MinOrderQuantity).HasDefaultValueSql("'1'");
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.SaleBadgeText).HasMaxLength(50);
            entity.Property(e => e.SalePrice).HasPrecision(10, 2);
            entity.Property(e => e.ShortDescription).HasMaxLength(500);
            entity.Property(e => e.Sku)
                .HasMaxLength(100)
                .HasColumnName("SKU");
            entity.Property(e => e.StoreId)
                .HasMaxLength(36)
                .HasColumnName("StoreID");
            entity.Property(e => e.SubCategoryId)
                .HasMaxLength(36)
                .HasColumnName("SubCategoryID");
            entity.Property(e => e.ThumbnailUrl).HasMaxLength(500);
            entity.Property(e => e.TotalReviews).HasDefaultValueSql("'0'");
            entity.Property(e => e.Unit)
                .HasMaxLength(20)
                .HasDefaultValueSql("'piece'");
            entity.Property(e => e.UnitSize).HasMaxLength(50);
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.Weight).HasPrecision(8, 3);

            entity.HasOne(d => d.Brand).WithMany(p => p.Products)
                .HasForeignKey(d => d.BrandId)
                .HasConstraintName("FK_Products_BrandID");

            entity.HasOne(d => d.CurrentSaleProgram).WithMany(p => p.Products)
                .HasForeignKey(d => d.CurrentSaleProgramId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Products_CurrentSaleProgramID");

            entity.HasOne(d => d.MainCategory).WithMany(p => p.Products)
                .HasForeignKey(d => d.MainCategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Products_MainCategoryID");

            entity.HasOne(d => d.Store).WithMany(p => p.Products)
                .HasForeignKey(d => d.StoreId)
                .HasConstraintName("FK_Products_StoreID");

            entity.HasOne(d => d.SubCategory).WithMany(p => p.Products)
                .HasForeignKey(d => d.SubCategoryId)
                .HasConstraintName("FK_Products_SubCategoryID");
        });

        modelBuilder.Entity<Productmaincategory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("productmaincategories");

            entity.HasIndex(e => e.DisplayOrder, "IX_ProductMainCategories_DisplayOrder");

            entity.HasIndex(e => e.Slug, "IX_ProductMainCategories_Slug");

            entity.Property(e => e.Id)
                .HasMaxLength(36)
                .HasColumnName("ID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.DeletedAt).HasColumnType("timestamp");
            entity.Property(e => e.Description).HasColumnType("text");
            entity.Property(e => e.DisplayOrder).HasDefaultValueSql("'0'");
            entity.Property(e => e.IconUrl).HasMaxLength(500);
            entity.Property(e => e.ImageUrl).HasMaxLength(500);
            entity.Property(e => e.IsActive).HasDefaultValueSql("'1'");
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Slug).HasMaxLength(100);
        });

        modelBuilder.Entity<Productreview>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("productreviews");

            entity.HasIndex(e => e.OrderId, "FK_ProductReviews_OrderID");

            entity.HasIndex(e => e.CustomerId, "IX_ProductReviews_CustomerID");

            entity.HasIndex(e => e.ProductId, "IX_ProductReviews_ProductID");

            entity.HasIndex(e => e.Rating, "IX_ProductReviews_Rating");

            entity.HasIndex(e => new { e.CustomerId, e.ProductId, e.OrderId }, "UQ_ProductReviews_Customer_Product_Order").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(36)
                .HasColumnName("ID");
            entity.Property(e => e.Comment).HasColumnType("text");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.CustomerId)
                .HasMaxLength(36)
                .HasColumnName("CustomerID");
            entity.Property(e => e.DeletedAt).HasColumnType("timestamp");
            entity.Property(e => e.ImageUrls).HasColumnType("json");
            entity.Property(e => e.IsVerifiedPurchase).HasDefaultValueSql("'0'");
            entity.Property(e => e.OrderId)
                .HasMaxLength(36)
                .HasColumnName("OrderID");
            entity.Property(e => e.ProductId)
                .HasMaxLength(36)
                .HasColumnName("ProductID");
            entity.Property(e => e.Title).HasMaxLength(255);
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");

            entity.HasOne(d => d.Customer).WithMany(p => p.Productreviews)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK_ProductReviews_CustomerID");

            entity.HasOne(d => d.Order).WithMany(p => p.Productreviews)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_ProductReviews_OrderID");

            entity.HasOne(d => d.Product).WithMany(p => p.Productreviews)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("FK_ProductReviews_ProductID");
        });

        modelBuilder.Entity<Productsubcategory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("productsubcategories");

            entity.HasIndex(e => e.DisplayOrder, "IX_ProductSubCategories_DisplayOrder");

            entity.HasIndex(e => e.MainCategoryId, "IX_ProductSubCategories_MainCategoryID");

            entity.HasIndex(e => new { e.MainCategoryId, e.Slug }, "UQ_ProductSubCategories_MainCategoryID_Slug").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(36)
                .HasColumnName("ID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.DeletedAt).HasColumnType("timestamp");
            entity.Property(e => e.Description).HasColumnType("text");
            entity.Property(e => e.DisplayOrder).HasDefaultValueSql("'0'");
            entity.Property(e => e.ImageUrl).HasMaxLength(500);
            entity.Property(e => e.IsActive).HasDefaultValueSql("'1'");
            entity.Property(e => e.MainCategoryId)
                .HasMaxLength(36)
                .HasColumnName("MainCategoryID");
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Slug).HasMaxLength(100);

            entity.HasOne(d => d.MainCategory).WithMany(p => p.Productsubcategories)
                .HasForeignKey(d => d.MainCategoryId)
                .HasConstraintName("FK_ProductSubCategories_MainCategoryID");
        });

        modelBuilder.Entity<Productvariant>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("productvariants");

            entity.HasIndex(e => new { e.AttributeName, e.AttributeValue }, "IX_ProductVariants_AttributeName_Value");

            entity.HasIndex(e => e.ProductId, "IX_ProductVariants_ProductID");

            entity.HasIndex(e => e.Sku, "IX_ProductVariants_SKU");

            entity.HasIndex(e => new { e.ProductId, e.Sku }, "UQ_ProductVariants_ProductID_SKU").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(36)
                .HasColumnName("ID");
            entity.Property(e => e.AttributeName).HasMaxLength(50);
            entity.Property(e => e.AttributeValue).HasMaxLength(50);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.DeletedAt).HasColumnType("timestamp");
            entity.Property(e => e.DisplayOrder).HasDefaultValueSql("'0'");
            entity.Property(e => e.ImageUrl).HasMaxLength(500);
            entity.Property(e => e.IsActive).HasDefaultValueSql("'1'");
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.PriceAdjustment)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'");
            entity.Property(e => e.ProductId)
                .HasMaxLength(36)
                .HasColumnName("ProductID");
            entity.Property(e => e.Sku)
                .HasMaxLength(100)
                .HasColumnName("SKU");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");

            entity.HasOne(d => d.Product).WithMany(p => p.Productvariants)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("FK_ProductVariants_ProductID");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PRIMARY");

            entity.ToTable("role");

            entity.Property(e => e.RoleId)
                .HasMaxLength(36)
                .HasColumnName("RoleID");
            entity.Property(e => e.CreateAt).HasColumnType("datetime");
            entity.Property(e => e.CreateBy).HasMaxLength(36);
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.IsDelete).HasColumnType("bit(1)");
            entity.Property(e => e.LastUpdate).HasColumnType("datetime");
            entity.Property(e => e.RoleName).HasMaxLength(255);
            entity.Property(e => e.UpdateBy).HasMaxLength(36);
        });

        modelBuilder.Entity<Saleprogram>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("saleprograms");

            entity.Property(e => e.Id)
                .HasMaxLength(36)
                .HasColumnName("ID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.DeletedAt).HasColumnType("timestamp");
            entity.Property(e => e.Description).HasColumnType("text");
            entity.Property(e => e.DiscountType).HasColumnType("enum('percentage','fixed_amount')");
            entity.Property(e => e.DiscountValue).HasPrecision(10, 2);
            entity.Property(e => e.EndDate).HasColumnType("timestamp");
            entity.Property(e => e.IsActive).HasDefaultValueSql("'1'");
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.PosterUrl).HasMaxLength(500);
            entity.Property(e => e.StartDate).HasColumnType("timestamp");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
        });

        modelBuilder.Entity<Store>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("stores");

            entity.HasIndex(e => e.CategoryId, "IX_Stores_CategoryID");

            entity.HasIndex(e => new { e.City, e.District }, "IX_Stores_City_District");

            entity.HasIndex(e => e.IsActive, "IX_Stores_IsActive");

            entity.HasIndex(e => e.OwnerId, "IX_Stores_OwnerID");

            entity.HasIndex(e => e.Slug, "Slug").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(36)
                .HasColumnName("ID");
            entity.Property(e => e.AverageRating)
                .HasPrecision(3, 2)
                .HasDefaultValueSql("'0.00'");
            entity.Property(e => e.CategoryId)
                .HasMaxLength(36)
                .HasColumnName("CategoryID");
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.ClosingTime).HasColumnType("time");
            entity.Property(e => e.CoverImageUrl).HasMaxLength(500);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.DeletedAt).HasColumnType("timestamp");
            entity.Property(e => e.DeliveryFee)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'");
            entity.Property(e => e.DeliveryRadius).HasDefaultValueSql("'10'");
            entity.Property(e => e.Description).HasColumnType("text");
            entity.Property(e => e.District).HasMaxLength(100);
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FullAddress).HasColumnType("text");
            entity.Property(e => e.IsActive).HasDefaultValueSql("'1'");
            entity.Property(e => e.IsVerified).HasDefaultValueSql("'0'");
            entity.Property(e => e.Latitude).HasPrecision(10, 8);
            entity.Property(e => e.LogoUrl).HasMaxLength(500);
            entity.Property(e => e.Longitude).HasPrecision(11, 8);
            entity.Property(e => e.MinOrderAmount)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("'0.00'");
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.OpeningTime).HasColumnType("time");
            entity.Property(e => e.OwnerId)
                .HasMaxLength(36)
                .HasColumnName("OwnerID");
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.TotalReviews).HasDefaultValueSql("'0'");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.Ward).HasMaxLength(100);

            entity.HasOne(d => d.Category).WithMany(p => p.Stores)
                .HasForeignKey(d => d.CategoryId)
                .HasConstraintName("FK_Stores_CategoryID");

            entity.HasOne(d => d.Owner).WithMany(p => p.Stores)
                .HasForeignKey(d => d.OwnerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Stores_OwnerID");
        });

        modelBuilder.Entity<Storecategory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("storecategories");

            entity.HasIndex(e => e.Name, "IX_StoreCategories_Name");

            entity.Property(e => e.Id)
                .HasMaxLength(36)
                .HasColumnName("ID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.DeletedAt).HasColumnType("timestamp");
            entity.Property(e => e.Description).HasColumnType("text");
            entity.Property(e => e.ImageUrl).HasMaxLength(500);
            entity.Property(e => e.IsActive).HasDefaultValueSql("'1'");
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Storehour>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("storehours");

            entity.HasIndex(e => new { e.StoreId, e.DayOfWeek }, "IX_StoreHours_StoreID_DayOfWeek").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(36)
                .HasColumnName("ID");
            entity.Property(e => e.ClosingTime).HasColumnType("time");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.DeletedAt).HasColumnType("timestamp");
            entity.Property(e => e.IsClosed).HasDefaultValueSql("'0'");
            entity.Property(e => e.OpeningTime).HasColumnType("time");
            entity.Property(e => e.StoreId)
                .HasMaxLength(36)
                .HasColumnName("StoreID");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");

            entity.HasOne(d => d.Store).WithMany(p => p.Storehours)
                .HasForeignKey(d => d.StoreId)
                .HasConstraintName("FK_StoreHours_StoreID");
        });

        modelBuilder.Entity<Storereview>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("storereviews");

            entity.HasIndex(e => e.OrderId, "FK_StoreReviews_OrderID");

            entity.HasIndex(e => e.CustomerId, "IX_StoreReviews_CustomerID");

            entity.HasIndex(e => e.Rating, "IX_StoreReviews_Rating");

            entity.HasIndex(e => e.StoreId, "IX_StoreReviews_StoreID");

            entity.HasIndex(e => new { e.CustomerId, e.OrderId }, "UQ_StoreReviews_Customer_Order").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(36)
                .HasColumnName("ID");
            entity.Property(e => e.Comment).HasColumnType("text");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.CustomerId)
                .HasMaxLength(36)
                .HasColumnName("CustomerID");
            entity.Property(e => e.DeletedAt).HasColumnType("timestamp");
            entity.Property(e => e.IsAnonymous).HasDefaultValueSql("'0'");
            entity.Property(e => e.OrderId)
                .HasMaxLength(36)
                .HasColumnName("OrderID");
            entity.Property(e => e.StoreId)
                .HasMaxLength(36)
                .HasColumnName("StoreID");
            entity.Property(e => e.StoreReply).HasColumnType("text");
            entity.Property(e => e.StoreReplyAt).HasColumnType("timestamp");
            entity.Property(e => e.Title).HasMaxLength(255);
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");

            entity.HasOne(d => d.Customer).WithMany(p => p.Storereviews)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK_StoreReviews_CustomerID");

            entity.HasOne(d => d.Order).WithMany(p => p.Storereviews)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_StoreReviews_OrderID");

            entity.HasOne(d => d.Store).WithMany(p => p.Storereviews)
                .HasForeignKey(d => d.StoreId)
                .HasConstraintName("FK_StoreReviews_StoreID");
        });

        modelBuilder.Entity<Systemsetting>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("systemsettings");

            entity.HasIndex(e => e.SettingKey, "IX_SystemSettings_SettingKey").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(36)
                .HasColumnName("ID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.Description).HasColumnType("text");
            entity.Property(e => e.IsEditable).HasDefaultValueSql("'1'");
            entity.Property(e => e.SettingKey).HasMaxLength(100);
            entity.Property(e => e.SettingValue).HasColumnType("text");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.ValueType).HasMaxLength(50);
        });

        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("transactions");

            entity.HasIndex(e => e.OrderId, "OrderID");

            entity.Property(e => e.Id)
                .HasMaxLength(36)
                .HasColumnName("ID");
            entity.Property(e => e.Amount).HasPrecision(10, 2);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.Gateway).HasMaxLength(50);
            entity.Property(e => e.Message).HasColumnType("text");
            entity.Property(e => e.OrderId)
                .HasMaxLength(36)
                .HasColumnName("OrderID");
            entity.Property(e => e.PaidAt).HasColumnType("timestamp");
            entity.Property(e => e.ResponseData).HasColumnType("text");
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.TransactionCode).HasMaxLength(100);

            entity.HasOne(d => d.Order).WithMany(p => p.Transactions)
                .HasForeignKey(d => d.OrderId)
                .HasConstraintName("transactions_ibfk_1");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PRIMARY");

            entity.ToTable("users");

            entity.HasIndex(e => e.RoleId, "RoleID_idx");

            entity.Property(e => e.UserId)
                .HasMaxLength(36)
                .HasColumnName("UserID");
            entity.Property(e => e.AvatarUrl).HasMaxLength(500);
            entity.Property(e => e.CreateBy).HasMaxLength(36);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FullName).HasMaxLength(255);
            entity.Property(e => e.Gender).HasColumnType("enum('male','female','other')");
            entity.Property(e => e.IsDeleted).HasColumnType("bit(1)");
            entity.Property(e => e.IsVerified).HasColumnType("bit(1)");
            entity.Property(e => e.LastLogin).HasColumnType("timestamp");
            entity.Property(e => e.LastUpdate).HasColumnType("datetime");
            entity.Property(e => e.PasswordHash).HasMaxLength(512);
            entity.Property(e => e.PasswordSalt).HasMaxLength(512);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.PhoneVerified).HasDefaultValueSql("'0'");
            entity.Property(e => e.RoleId)
                .HasMaxLength(36)
                .HasColumnName("RoleID");
            entity.Property(e => e.UpdateBy).HasMaxLength(36);
            entity.Property(e => e.UserName).HasMaxLength(255);

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("FK_Users_RoleID");
        });

        modelBuilder.Entity<Useraddress>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("useraddresses");

            entity.HasIndex(e => e.UserId, "UserID");

            entity.Property(e => e.Id)
                .HasMaxLength(36)
                .HasColumnName("ID");
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.DeletedAt).HasColumnType("timestamp");
            entity.Property(e => e.District).HasMaxLength(100);
            entity.Property(e => e.FullAddress).HasColumnType("text");
            entity.Property(e => e.IsDefault).HasDefaultValueSql("'0'");
            entity.Property(e => e.Latitude).HasPrecision(10, 8);
            entity.Property(e => e.Longitude).HasPrecision(11, 8);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.UserId)
                .HasMaxLength(36)
                .HasColumnName("UserID");
            entity.Property(e => e.Ward).HasMaxLength(100);

            entity.HasOne(d => d.User).WithMany(p => p.Useraddresses)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("useraddresses_ibfk_1");
        });

        modelBuilder.Entity<Usercoupon>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("usercoupons");

            entity.HasIndex(e => e.CouponId, "IX_UserCoupons_CouponID");

            entity.HasIndex(e => e.UserId, "IX_UserCoupons_UserID");

            entity.HasIndex(e => new { e.UserId, e.CouponId }, "UQ_UserCoupons_User_Coupon").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(36)
                .HasColumnName("ID");
            entity.Property(e => e.CouponId)
                .HasMaxLength(36)
                .HasColumnName("CouponID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.LastUsedAt).HasColumnType("timestamp");
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.UsageCount).HasDefaultValueSql("'0'");
            entity.Property(e => e.UserId)
                .HasMaxLength(36)
                .HasColumnName("UserID");

            entity.HasOne(d => d.Coupon).WithMany(p => p.Usercoupons)
                .HasForeignKey(d => d.CouponId)
                .HasConstraintName("FK_UserCoupons_CouponID");

            entity.HasOne(d => d.User).WithMany(p => p.Usercoupons)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_UserCoupons_UserID");
        });

        modelBuilder.Entity<Useremailverificationtoken>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("useremailverificationtoken");

            entity.HasIndex(e => e.UserId, "IDX_UserId");

            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.ExpiryDate).HasColumnType("datetime");
            entity.Property(e => e.Token).HasMaxLength(255);
            entity.Property(e => e.UserId).HasMaxLength(36);

            entity.HasOne(d => d.User).WithMany(p => p.Useremailverificationtokens)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_VerificationToken_User");
        });

        modelBuilder.Entity<Usertoken>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("usertoken");

            entity.HasIndex(e => e.UserId, "UserID_idx");

            entity.Property(e => e.Id)
                .HasMaxLength(36)
                .HasColumnName("ID");
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.CreatedByIp).HasMaxLength(255);
            entity.Property(e => e.ExpiryDate).HasColumnType("datetime");
            entity.Property(e => e.IsRevoked).HasColumnType("bit(1)");
            entity.Property(e => e.Token).HasMaxLength(50);
            entity.Property(e => e.UserId)
                .HasMaxLength(36)
                .HasColumnName("UserID");

            entity.HasOne(d => d.User).WithMany(p => p.Usertokens)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserToken_UserID");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
