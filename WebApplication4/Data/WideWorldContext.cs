using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using WebApplication4.Models;

namespace WebApplication4.Data;

public partial class WideWorldContext : DbContext
{
    public WideWorldContext()
    {
    }

    public WideWorldContext(DbContextOptions<WideWorldContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Customer> Customers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=ConnectionStrings:WWIConString");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("Latin1_General_100_CI_AS");

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.CustomerId).HasName("PK_Sales_Customers");

            entity
                .ToTable("Customers", "Sales")
                .ToTable(tb => tb.IsTemporal(ttb =>
                    {
                        ttb.UseHistoryTable("Customers_Archive", "Sales");
                        ttb
                            .HasPeriodStart("ValidFrom")
                            .HasColumnName("ValidFrom");
                        ttb
                            .HasPeriodEnd("ValidTo")
                            .HasColumnName("ValidTo");
                    }));

            entity.HasIndex(e => e.AlternateContactPersonId, "FK_Sales_Customers_AlternateContactPersonID");

            entity.HasIndex(e => e.BuyingGroupId, "FK_Sales_Customers_BuyingGroupID");

            entity.HasIndex(e => e.CustomerCategoryId, "FK_Sales_Customers_CustomerCategoryID");

            entity.HasIndex(e => e.DeliveryCityId, "FK_Sales_Customers_DeliveryCityID");

            entity.HasIndex(e => e.DeliveryMethodId, "FK_Sales_Customers_DeliveryMethodID");

            entity.HasIndex(e => e.PostalCityId, "FK_Sales_Customers_PostalCityID");

            entity.HasIndex(e => e.PrimaryContactPersonId, "FK_Sales_Customers_PrimaryContactPersonID");

            entity.HasIndex(e => new { e.IsOnCreditHold, e.CustomerId, e.BillToCustomerId }, "IX_Sales_Customers_Perf_20160301_06");

            entity.HasIndex(e => e.CustomerName, "UQ_Sales_Customers_CustomerName").IsUnique();

            entity.Property(e => e.CustomerId)
                .HasDefaultValueSql("(NEXT VALUE FOR [Sequences].[CustomerID])", "DF_Sales_Customers_CustomerID")
                .HasColumnName("CustomerID");
            entity.Property(e => e.AlternateContactPersonId).HasColumnName("AlternateContactPersonID");
            entity.Property(e => e.BillToCustomerId).HasColumnName("BillToCustomerID");
            entity.Property(e => e.BuyingGroupId).HasColumnName("BuyingGroupID");
            entity.Property(e => e.CreditLimit).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CustomerCategoryId).HasColumnName("CustomerCategoryID");
            entity.Property(e => e.CustomerName).HasMaxLength(100);
            entity.Property(e => e.DeliveryAddressLine1).HasMaxLength(60);
            entity.Property(e => e.DeliveryAddressLine2).HasMaxLength(60);
            entity.Property(e => e.DeliveryCityId).HasColumnName("DeliveryCityID");
            entity.Property(e => e.DeliveryMethodId).HasColumnName("DeliveryMethodID");
            entity.Property(e => e.DeliveryPostalCode).HasMaxLength(10);
            entity.Property(e => e.DeliveryRun).HasMaxLength(5);
            entity.Property(e => e.FaxNumber).HasMaxLength(20);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.PostalAddressLine1).HasMaxLength(60);
            entity.Property(e => e.PostalAddressLine2).HasMaxLength(60);
            entity.Property(e => e.PostalCityId).HasColumnName("PostalCityID");
            entity.Property(e => e.PostalPostalCode).HasMaxLength(10);
            entity.Property(e => e.PrimaryContactPersonId).HasColumnName("PrimaryContactPersonID");
            entity.Property(e => e.RunPosition).HasMaxLength(5);
            entity.Property(e => e.StandardDiscountPercentage).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.WebsiteUrl)
                .HasMaxLength(256)
                .HasColumnName("WebsiteURL");

            entity.HasOne(d => d.BillToCustomer).WithMany(p => p.InverseBillToCustomer)
                .HasForeignKey(d => d.BillToCustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Sales_Customers_BillToCustomerID_Sales_Customers");
        });
        modelBuilder.HasSequence<int>("BuyingGroupID", "Sequences").StartsAt(3L);
        modelBuilder.HasSequence<int>("CityID", "Sequences").StartsAt(38187L);
        modelBuilder.HasSequence<int>("ColorID", "Sequences").StartsAt(37L);
        modelBuilder.HasSequence<int>("CountryID", "Sequences").StartsAt(242L);
        modelBuilder.HasSequence<int>("CustomerCategoryID", "Sequences").StartsAt(9L);
        modelBuilder.HasSequence<int>("CustomerID", "Sequences").StartsAt(1062L);
        modelBuilder.HasSequence<int>("DeliveryMethodID", "Sequences").StartsAt(11L);
        modelBuilder.HasSequence<int>("InvoiceID", "Sequences").StartsAt(70511L);
        modelBuilder.HasSequence<int>("InvoiceLineID", "Sequences").StartsAt(228266L);
        modelBuilder.HasSequence<int>("OrderID", "Sequences").StartsAt(73596L);
        modelBuilder.HasSequence<int>("OrderLineID", "Sequences").StartsAt(231413L);
        modelBuilder.HasSequence<int>("PackageTypeID", "Sequences").StartsAt(15L);
        modelBuilder.HasSequence<int>("PaymentMethodID", "Sequences").StartsAt(5L);
        modelBuilder.HasSequence<int>("PersonID", "Sequences").StartsAt(3262L);
        modelBuilder.HasSequence<int>("PurchaseOrderID", "Sequences").StartsAt(2075L);
        modelBuilder.HasSequence<int>("PurchaseOrderLineID", "Sequences").StartsAt(8368L);
        modelBuilder.HasSequence<int>("SpecialDealID", "Sequences").StartsAt(3L);
        modelBuilder.HasSequence<int>("StateProvinceID", "Sequences").StartsAt(54L);
        modelBuilder.HasSequence<int>("StockGroupID", "Sequences").StartsAt(11L);
        modelBuilder.HasSequence<int>("StockItemID", "Sequences").StartsAt(228L);
        modelBuilder.HasSequence<int>("StockItemStockGroupID", "Sequences").StartsAt(443L);
        modelBuilder.HasSequence<int>("SupplierCategoryID", "Sequences").StartsAt(10L);
        modelBuilder.HasSequence<int>("SupplierID", "Sequences").StartsAt(14L);
        modelBuilder.HasSequence<int>("SystemParameterID", "Sequences").StartsAt(2L);
        modelBuilder.HasSequence<int>("TransactionID", "Sequences").StartsAt(336253L);
        modelBuilder.HasSequence<int>("TransactionTypeID", "Sequences").StartsAt(14L);

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
