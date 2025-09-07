using Microsoft.EntityFrameworkCore;
using Agency.Shared.Domain.Entities;

namespace Agency.Shared.Domain.Data;

public class AgencyDbContext : DbContext
{
    public AgencyDbContext(DbContextOptions<AgencyDbContext> options) : base(options)
    {
    }

    // Core Entities
    public DbSet<AgencyEntity> Agencies { get; set; }
    public DbSet<UserEntity> Users { get; set; }
    public DbSet<InventoryEntity> Inventories { get; set; }
    public DbSet<InventoryAttributeEntity> InventoryAttributes { get; set; }
    public DbSet<CustomerEntity> Customers { get; set; }
    public DbSet<CustomerInteractionEntity> CustomerInteractions { get; set; }
    public DbSet<TransactionEntity> Transactions { get; set; }
    public DbSet<TransactionActivityEntity> TransactionActivities { get; set; }

    // Business Service Entities
    public DbSet<CrmEntity> CrmRecords { get; set; }
    public DbSet<CrmActivityEntity> CrmActivities { get; set; }
    public DbSet<MarketingEntity> MarketingCampaigns { get; set; }
    public DbSet<MarketingItemEntity> MarketingItems { get; set; }
    public DbSet<NotificationEntity> Notifications { get; set; }
    public DbSet<NotificationChannelEntity> NotificationChannels { get; set; }
    public DbSet<DocumentEntity> Documents { get; set; }
    public DbSet<DocumentSignatureEntity> DocumentSignatures { get; set; }
    public DbSet<WorkflowEntity> Workflows { get; set; }
    public DbSet<WorkflowStageEntity> WorkflowStages { get; set; }
    public DbSet<AnalyticsEntity> Analytics { get; set; }

    // Real Estate Domain Entities
    public DbSet<PropertyEntity> Properties { get; set; }
    public DbSet<PropertyDocumentEntity> PropertyDocuments { get; set; }
    public DbSet<PropertyImageEntity> PropertyImages { get; set; }
    public DbSet<PropertyTransactionEntity> PropertyTransactions { get; set; }
    public DbSet<ValuationEntity> Valuations { get; set; }
    public DbSet<AppointmentEntity> Appointments { get; set; }

    // Import/Export Domain Entities
    public DbSet<ProductEntity> Products { get; set; }
    public DbSet<ProductAttributeEntity> ProductAttributes { get; set; }
    public DbSet<SupplierEntity> Suppliers { get; set; }
    public DbSet<ShipmentEntity> Shipments { get; set; }
    public DbSet<CustomsDocumentEntity> CustomsDocuments { get; set; }
    public DbSet<ContainerEntity> Containers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure entity relationships and constraints
        ConfigureCoreEntities(modelBuilder);
        ConfigureBusinessEntities(modelBuilder);
        ConfigureRealEstateEntities(modelBuilder);
        ConfigureImportExportEntities(modelBuilder);

        // Configure indexes for performance
        ConfigureIndexes(modelBuilder);
    }

    private void ConfigureCoreEntities(ModelBuilder modelBuilder)
    {
        // Agency Configuration
        modelBuilder.Entity<AgencyEntity>(entity =>
        {
            entity.HasIndex(e => e.Name);
            entity.HasIndex(e => e.BusinessDomain);
            entity.HasIndex(e => e.IsActive);
        });

        // User Configuration
        modelBuilder.Entity<UserEntity>(entity =>
        {
            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasIndex(e => e.AgencyId);
            entity.HasIndex(e => e.Role);
            entity.HasIndex(e => e.IsActive);

            entity.HasOne(e => e.Agency)
                  .WithMany(e => e.Users)
                  .HasForeignKey(e => e.AgencyId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.CreatedByUser)
                  .WithMany(e => e.CreatedUsers)
                  .HasForeignKey(e => e.CreatedBy)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        // Inventory Configuration
        modelBuilder.Entity<InventoryEntity>(entity =>
        {
            entity.HasIndex(e => e.AgencyId);
            entity.HasIndex(e => e.Domain);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.PostedBy);
            entity.HasIndex(e => e.CreatedAt);

            entity.HasOne(e => e.Agency)
                  .WithMany(e => e.Inventories)
                  .HasForeignKey(e => e.AgencyId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.PostedByUser)
                  .WithMany(e => e.PostedInventories)
                  .HasForeignKey(e => e.PostedBy)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Customer Configuration
        modelBuilder.Entity<CustomerEntity>(entity =>
        {
            entity.HasIndex(e => e.AgencyId);
            entity.HasIndex(e => e.Domain);
            entity.HasIndex(e => e.AssignedBroker);

            entity.HasOne(e => e.Agency)
                  .WithMany(e => e.Customers)
                  .HasForeignKey(e => e.AgencyId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.AssignedBrokerUser)
                  .WithMany()
                  .HasForeignKey(e => e.AssignedBroker)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        // Transaction Configuration
        modelBuilder.Entity<TransactionEntity>(entity =>
        {
            entity.HasIndex(e => e.AgencyId);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.BrokerId);
            entity.HasIndex(e => e.CreatedAt);

            entity.HasOne(e => e.Agency)
                  .WithMany(e => e.Transactions)
                  .HasForeignKey(e => e.AgencyId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Inventory)
                  .WithMany(e => e.Transactions)
                  .HasForeignKey(e => e.InventoryId)
                  .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.Customer)
                  .WithMany(e => e.Transactions)
                  .HasForeignKey(e => e.CustomerId)
                  .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.Broker)
                  .WithMany(e => e.BrokerTransactions)
                  .HasForeignKey(e => e.BrokerId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private void ConfigureBusinessEntities(ModelBuilder modelBuilder)
    {
        // CRM Configuration
        modelBuilder.Entity<CrmEntity>(entity =>
        {
            entity.HasIndex(e => e.AgencyId);
            entity.HasIndex(e => e.CustomerId);
            entity.HasIndex(e => e.LeadStatus);
            entity.HasIndex(e => e.Priority);

            entity.HasOne(e => e.Customer)
                  .WithMany(e => e.CrmRecords)
                  .HasForeignKey(e => e.CustomerId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Marketing Configuration
        modelBuilder.Entity<MarketingEntity>(entity =>
        {
            entity.HasIndex(e => e.AgencyId);
            entity.HasIndex(e => e.Type);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.StartDate);
        });

        // Notification Configuration
        modelBuilder.Entity<NotificationEntity>(entity =>
        {
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.Type);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.CreatedAt);

            entity.HasOne(e => e.User)
                  .WithMany()
                  .HasForeignKey(e => e.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Document Configuration
        modelBuilder.Entity<DocumentEntity>(entity =>
        {
            entity.HasIndex(e => e.AgencyId);
            entity.HasIndex(e => e.Type);
            entity.HasIndex(e => e.CreatedAt);
        });

        // Workflow Configuration
        modelBuilder.Entity<WorkflowEntity>(entity =>
        {
            entity.HasIndex(e => e.AgencyId);
            entity.HasIndex(e => e.Status);
        });
    }

    private void ConfigureRealEstateEntities(ModelBuilder modelBuilder)
    {
        // Property Configuration
        modelBuilder.Entity<PropertyEntity>(entity =>
        {
            entity.HasIndex(e => e.InventoryId).IsUnique();
            entity.HasIndex(e => e.Address);
            entity.HasIndex(e => e.Price);
            entity.HasIndex(e => e.Area);

            entity.HasOne(e => e.Inventory)
                  .WithOne(e => e.Property)
                  .HasForeignKey<PropertyEntity>(e => e.InventoryId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Property Transaction Configuration
        modelBuilder.Entity<PropertyTransactionEntity>(entity =>
        {
            entity.HasIndex(e => e.TransactionId).IsUnique();
            entity.HasIndex(e => e.PropertyId);
            entity.HasIndex(e => e.TransactionType);
            entity.HasIndex(e => e.Status);

            entity.HasOne(e => e.Transaction)
                  .WithOne(e => e.PropertyTransaction)
                  .HasForeignKey<PropertyTransactionEntity>(e => e.TransactionId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Property)
                  .WithMany(e => e.Transactions)
                  .HasForeignKey(e => e.PropertyId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Appointment Configuration
        modelBuilder.Entity<AppointmentEntity>(entity =>
        {
            entity.HasIndex(e => e.PropertyId);
            entity.HasIndex(e => e.CustomerId);
            entity.HasIndex(e => e.BrokerId);
            entity.HasIndex(e => e.AppointmentTime);
            entity.HasIndex(e => e.Status);

            entity.HasOne(e => e.Property)
                  .WithMany(e => e.Appointments)
                  .HasForeignKey(e => e.PropertyId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Customer)
                  .WithMany(e => e.Appointments)
                  .HasForeignKey(e => e.CustomerId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Broker)
                  .WithMany()
                  .HasForeignKey(e => e.BrokerId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private void ConfigureImportExportEntities(ModelBuilder modelBuilder)
    {
        // Product Configuration
        modelBuilder.Entity<ProductEntity>(entity =>
        {
            entity.HasIndex(e => e.InventoryId).IsUnique();
            entity.HasIndex(e => e.Sku);
            entity.HasIndex(e => e.Origin);

            entity.HasOne(e => e.Inventory)
                  .WithOne(e => e.Product)
                  .HasForeignKey<ProductEntity>(e => e.InventoryId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Supplier Configuration
        modelBuilder.Entity<SupplierEntity>(entity =>
        {
            entity.HasIndex(e => e.AgencyId);
            entity.HasIndex(e => e.Name);
            entity.HasIndex(e => e.Category);
            entity.HasIndex(e => e.Rating);
        });

        // Shipment Configuration
        modelBuilder.Entity<ShipmentEntity>(entity =>
        {
            entity.HasIndex(e => e.ProductId);
            entity.HasIndex(e => e.SupplierId);
            entity.HasIndex(e => e.ShipmentNumber);
            entity.HasIndex(e => e.TrackingNumber);
            entity.HasIndex(e => e.DepartureDate);
            entity.HasIndex(e => e.ArrivalDate);

            entity.HasOne(e => e.Product)
                  .WithMany(e => e.Shipments)
                  .HasForeignKey(e => e.ProductId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Supplier)
                  .WithMany(e => e.Shipments)
                  .HasForeignKey(e => e.SupplierId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private void ConfigureIndexes(ModelBuilder modelBuilder)
    {
        // Additional composite indexes for performance
        modelBuilder.Entity<InventoryEntity>()
            .HasIndex(e => new { e.AgencyId, e.Domain, e.Status });

        modelBuilder.Entity<TransactionEntity>()
            .HasIndex(e => new { e.AgencyId, e.Status, e.CreatedAt });

        modelBuilder.Entity<CustomerEntity>()
            .HasIndex(e => new { e.AgencyId, e.Domain, e.AssignedBroker });

        modelBuilder.Entity<PropertyEntity>()
            .HasIndex(e => new { e.Price, e.Area });

        modelBuilder.Entity<AppointmentEntity>()
            .HasIndex(e => new { e.BrokerId, e.AppointmentTime, e.Status });
    }
}
