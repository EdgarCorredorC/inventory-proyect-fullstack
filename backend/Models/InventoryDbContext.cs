using InventoryApi.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace InventoryAPI.Models;

// Aplicamos el modificador 'partial' para permitir extender el contexto en otros archivos sin alterar el núcleo generado
public partial class InventoryDbContext : DbContext
{
    // Constructor vacío requerido por las herramientas de diseño de Entity Framework Core (ej. Migraciones CLI)
    public InventoryDbContext()
    {
    }

    // Constructor principal que recibe la configuración del contenedor de dependencias (IoC) del Program.cs
    public InventoryDbContext(DbContextOptions<InventoryDbContext> options)
        : base(options)
    {
    }

    // DEFINICIÓN DEL CATÁLOGO DE ENTIDADES (DbSet) - Actúan como repositorios lógicos de cada tabla
    public virtual DbSet<Tbmovementstype> Tbmovementstypes { get; set; }
    public virtual DbSet<Tbproduct> Tbproducts { get; set; }
    public virtual DbSet<Tbproductsmovement> Tbproductsmovements { get; set; }
    public virtual DbSet<Tbrol> Tbrol { get; set; }
    public virtual DbSet<Tbuser> Tbusers { get; set; }
    public DbSet<Tbuserchange> Tbuserchanges { get; set; } // Historial de auditoría para el Super Admin

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Mecanismo de contingencia segura: Si el contexto no fue configurado externamente,
        // EF Core busca automáticamente la sección en appsettings.json de forma interna
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseNpgsql("Name=ConnectionStrings:DefaultConnection");
        }
    }

    // Configuración avanzada del modelo mediante Fluent API (Patrón de diseño imperativo)
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configuración formal para Tipos de Movimiento (Kárdex)
        modelBuilder.Entity<Tbmovementstype>(entity =>
        {
            entity.HasKey(e => e.Idmovementstype).HasName("tbmovementstype_pkey");
            entity.ToTable("tbmovementstype");

            entity.Property(e => e.Idmovementstype).ValueGeneratedNever().HasColumnName("idmovementstype");
            entity.Property(e => e.Movementtype).HasMaxLength(5).HasColumnName("movementtype");
        });

        // Configuración formal para Productos del Inventario
        modelBuilder.Entity<Tbproduct>(entity =>
        {
            entity.HasKey(e => e.Idproduct).HasName("tbproducts_pkey");
            entity.ToTable("tbproducts"); // Mapeo explícito a minúsculas para compatibilidad estricta con PostgreSQL

            entity.Property(e => e.Idproduct).HasColumnName("idproduct");
            entity.Property(e => e.Nameproduct).HasMaxLength(100).HasColumnName("nameproduct");
            entity.Property(e => e.Stockproduct).HasColumnName("stockproduct");
            entity.Property(e => e.Isactive).HasColumnName("isactive"); // Columna para borrado lógico instalada en la migración
            entity.Property(e => e.Lastmodifieduserid).HasColumnName("lastmodifieduserid"); // Columna de auditoría técnica
        });

        // Configuración formal para Movimientos de Inventario (Tabla transaccional relacional)
        modelBuilder.Entity<Tbproductsmovement>(entity =>
        {
            entity.HasKey(e => e.Idproductsmovements).HasName("tbproductsmovements_pkey");
            entity.ToTable("tbproductsmovements");

            entity.Property(e => e.Idproductsmovements).HasColumnName("idproductsmovements");
            entity.Property(e => e.Movementdate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP") // Delegación del cálculo del tiempo al motor de la base de datos
                .HasColumnType("timestamp without time zone")
                .HasColumnName("movementdate");

            entity.Property(e => e.Movementstypeid).HasColumnName("movementstypeid");
            entity.Property(e => e.Productid).HasColumnName("productid");
            entity.Property(e => e.Quantity).HasColumnName("quantity");

            // Configuración de la relación de Integridad Referencial 1:N (Tipo de Movimiento)
            entity.HasOne(d => d.Movementstype).WithMany(p => p.Tbproductsmovements)
                .HasForeignKey(d => d.Movementstypeid)
                .HasConstraintName("fkmovementstype");

            // Configuración de la relación de Integridad Referencial 1:N (Producto)
            entity.HasOne(d => d.Product).WithMany(p => p.Tbproductsmovements)
                .HasForeignKey(d => d.Productid)
                .HasConstraintName("fkproducts");
        });

        // Configuración formal para la tabla de Roles (tbrol)
        modelBuilder.Entity<Tbrol>(entity =>
        {
            entity.HasKey(e => e.Idrol).HasName("tbrol_pkey");
            entity.ToTable("tbrol");
            entity.Property(e => e.Idrol).HasColumnName("idrol");
            entity.Property(e => e.Rolname).HasColumnName("rolname").HasMaxLength(30).IsRequired();
        });

        // Configuración formal para la tabla de Usuarios (tbusers)
        modelBuilder.Entity<Tbuser>(entity =>
        {
            entity.HasKey(e => e.Iduser).HasName("tbusers_pkey");
            entity.ToTable("tbusers");
            entity.Property(e => e.Iduser).HasColumnName("iduser");
            entity.Property(e => e.Username).HasColumnName("username").HasMaxLength(50).IsRequired();
            entity.Property(e => e.Passwordhash).HasColumnName("passwordhash").IsRequired();
            entity.Property(e => e.RoleId).HasColumnName("roleid").IsRequired();
            entity.Property(e => e.Isactive).HasColumnName("isactive").HasDefaultValue(true);

            // Vinculación formal de la llave foránea con restricción de eliminación en cascada
            // DeleteBehavior.Restrict previene que se borre un rol si existen usuarios asociados a él (Seguridad relacional)
            entity.HasOne(d => d.Rol)
                  .WithMany()
                  .HasForeignKey(d => d.RoleId)
                  .OnDelete(DeleteBehavior.Restrict)
                  .HasConstraintName("fkUsersRol");
        });

        // Configuración formal para la tabla de cambios en usuarios (tbuserschanges)
        modelBuilder.Entity<Tbuserchange>(entity =>
        {
            entity.ToTable("tbuserschanges");
            entity.HasKey(e => e.Idchange);

            entity.Property(e => e.Idchange).HasColumnName("idchange");
            entity.Property(e => e.Changeduserid).HasColumnName("changeduserid");
            entity.Property(e => e.Adminuserid).HasColumnName("adminuserid");
            entity.Property(e => e.Previousroleid).HasColumnName("previousroleid");
            entity.Property(e => e.Newroleid).HasColumnName("newroleid");
            entity.Property(e => e.Changedate).HasColumnName("changedate").HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        // Gancho para lógica parcial de inicialización en extensiones externas del modelo
        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
