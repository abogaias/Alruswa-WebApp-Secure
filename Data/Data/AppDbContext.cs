using Microsoft.EntityFrameworkCore;
using Alruswa.WebApp.Models;

namespace Alruswa.WebApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

            public DbSet<Client> Clients { get; set; }
            public DbSet<Shipment> Shipments { get; set; }
            public DbSet<Invoice> Invoices { get; set; }
            public DbSet<Port> Ports { get; set; }
            public DbSet<Supplier> Suppliers { get; set; }
            public DbSet<Vessel> Vessels { get; set; }
            public DbSet<Agent> Agents { get; set; }
            public DbSet<Line> Lines { get; set; }
            public DbSet<Customer> Customers { get; set; }
            protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
                base.OnModelCreating(modelBuilder);

                modelBuilder.Entity<Port>(entity =>
                {
                
                    entity.HasIndex(p => p.Name).IsUnique();
                });
                // تكوين الشحنات
                modelBuilder.Entity<Shipment>(entity =>
                {
                    entity.HasKey(s => s.ShipmentId);
                    
                    entity.HasIndex(s => s.MasterBillNo).IsUnique();
                    
                    entity.HasOne(s => s.Supplier)
                        .WithMany(sup => sup.Shipments)
                        .HasForeignKey(s => s.SupplierId)
                        .OnDelete(DeleteBehavior.Restrict);

                    entity.HasOne(s => s.LoadingPort)
                        .WithMany(p => p.LoadingShipments)
                        .HasForeignKey(s => s.LoadingPortId)
                        .OnDelete(DeleteBehavior.Restrict);

                    entity.HasOne(s => s.TransitPort)
                        .WithMany(p => p.TransitShipments)
                        .HasForeignKey(s => s.TransitPortId)
                        .OnDelete(DeleteBehavior.Restrict);

                    entity.HasOne(s => s.ArrivalPort)
                        .WithMany(p => p.ArrivalShipments)
                        .HasForeignKey(s => s.ArrivalPortId)
                        .OnDelete(DeleteBehavior.Restrict);

                    entity.HasOne(s => s.Vessel)
                        .WithMany(v => v.Shipments)
                        .HasForeignKey(s => s.VesselId)
                        .OnDelete(DeleteBehavior.Restrict);

                    entity.HasOne(s => s.Agent)
                        .WithMany(a => a.Shipments)
                        .HasForeignKey(s => s.AgentId)
                        .OnDelete(DeleteBehavior.Restrict);

                    entity.HasOne(s => s.Line)
                        .WithMany(l => l.Shipments)
                        .HasForeignKey(s => s.LineId)
                        .OnDelete(DeleteBehavior.Restrict);

                    entity.HasOne(s => s.Customer)
                        .WithMany(c => c.Shipments)
                        .HasForeignKey(s => s.CustomerId)
                        .OnDelete(DeleteBehavior.Restrict);
                });

                // تكوين السفن
                modelBuilder.Entity<Vessel>(entity =>
                {
                    entity.HasKey(v => v.VesselId);
                    entity.HasIndex(v => v.VesselNameEn).IsUnique();
                });

                // تكوين الوكلاء
                modelBuilder.Entity<Agent>(entity =>
                {
                    entity.HasKey(a => a.AgentId);
                    entity.HasIndex(a => a.AgentNameEn).IsUnique();
                });

                // تكوين الخطوط الملاحية
                modelBuilder.Entity<Line>(entity =>
                {
                    entity.HasKey(l => l.LineId);
                    entity.HasIndex(l => l.LineNameEn).IsUnique();
                });

                // تكوين العملاء
                modelBuilder.Entity<Customer>(entity =>
                {
                    entity.HasKey(c => c.CustomerId);
                    entity.HasIndex(c => c.CustomerNameEn).IsUnique();
                });

              // تكوين العميل
                 modelBuilder.Entity<Client>(entity =>
                {
                    entity.HasIndex(c => c.Name).IsUnique();
                });
                    // تكوين العميل
                modelBuilder.Entity<Supplier>(entity =>
                {
                    entity.HasIndex(s => s.Name).IsUnique();
                
                  // تكوين الخصائص العشرية لـ MySQL
                });

               

                // تكوين الفواتير
                modelBuilder.Entity<Invoice>(entity =>
                {
                    entity.HasIndex(i => i.InvoiceNumber).IsUnique();
                    
                    entity.Property(i => i.Amount)
                        .HasPrecision(18, 2);
                    entity.Property(i => i.PaidAmount)
                        .HasPrecision(18, 2);
                    
                    entity.HasOne(i => i.Client)
                        .WithMany(c => c.Invoices)
                        .HasForeignKey(i => i.ClientId)
                        .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
    
}