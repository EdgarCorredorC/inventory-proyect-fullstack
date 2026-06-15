using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace InventoryAPI.Models;

public partial class InventoryDbContext : DbContext
{
    public InventoryDbContext()
    {
    }

    public InventoryDbContext(DbContextOptions<InventoryDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Tbmovementstype> Tbmovementstypes { get; set; }

    public virtual DbSet<Tbproduct> Tbproducts { get; set; }

    public virtual DbSet<Tbproductsmovement> Tbproductsmovements { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            // EF Core busca automáticamente la sección en appsettings.json
            optionsBuilder.UseNpgsql("Name=ConnectionStrings:DefaultConnection");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tbmovementstype>(entity =>
        {
            entity.HasKey(e => e.Idmovementstype).HasName("tbmovementstype_pkey");

            entity.ToTable("tbmovementstype");

            entity.Property(e => e.Idmovementstype)
                .ValueGeneratedNever()
                .HasColumnName("idmovementstype");
            entity.Property(e => e.Movementtype)
                .HasMaxLength(5)
                .HasColumnName("movementtype");
        });

        modelBuilder.Entity<Tbproduct>(entity =>
        {
            entity.HasKey(e => e.Idproduct).HasName("tbproducts_pkey");

            entity.ToTable("tbproducts");

            entity.Property(e => e.Idproduct).HasColumnName("idproduct");
            entity.Property(e => e.Nameproduct)
                .HasMaxLength(100)
                .HasColumnName("nameproduct");
            entity.Property(e => e.Stockproduct).HasColumnName("stockproduct");
        });

        modelBuilder.Entity<Tbproductsmovement>(entity =>
        {
            entity.HasKey(e => e.Idproductsmovements).HasName("tbproductsmovements_pkey");

            entity.ToTable("tbproductsmovements");

            entity.Property(e => e.Idproductsmovements).HasColumnName("idproductsmovements");
            entity.Property(e => e.Movementdate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("movementdate");
            entity.Property(e => e.Movementstypeid).HasColumnName("movementstypeid");
            entity.Property(e => e.Productid).HasColumnName("productid");
            entity.Property(e => e.Quantity).HasColumnName("quantity");

            entity.HasOne(d => d.Movementstype).WithMany(p => p.Tbproductsmovements)
                .HasForeignKey(d => d.Movementstypeid)
                .HasConstraintName("fkmovementstype");

            entity.HasOne(d => d.Product).WithMany(p => p.Tbproductsmovements)
                .HasForeignKey(d => d.Productid)
                .HasConstraintName("fkproducts");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
