using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace TkachevLaba2.Models;

public partial class ServiceCenterContext : DbContext
{
    public ServiceCenterContext()
    {
    }

    public ServiceCenterContext(DbContextOptions<ServiceCenterContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Client> Clients { get; set; }
    public virtual DbSet<Manager> Managers { get; set; }
    public virtual DbSet<Master> Masters { get; set; }
    public virtual DbSet<Operator> Operators { get; set; }
    public virtual DbSet<Part> Parts { get; set; }
    public virtual DbSet<Request> Requests { get; set; }
    public virtual DbSet<RequestPart> RequestParts { get; set; }
    public virtual DbSet<RequestStatus> RequestStatuses { get; set; }
    public virtual DbSet<TechModel> TechModels { get; set; }
    public virtual DbSet<TechType> TechTypes { get; set; }
    public virtual DbSet<Work> Works { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer("Server=DBSRV\\vip2024;Database=Laba1tkachevKudinov;Trusted_Connection=true;TrustServerCertificate=true;");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__client__3214EC273D512BA0");
            entity.ToTable("client");
            entity.Property(e => e.Id).ValueGeneratedNever().HasColumnName("ID");
            entity.Property(e => e.Fio).HasMaxLength(100).HasColumnName("fio");
            entity.Property(e => e.Login).HasMaxLength(50).HasColumnName("login");
            entity.Property(e => e.Password).HasMaxLength(50).HasColumnName("password");
            entity.Property(e => e.Phone).HasMaxLength(20).HasColumnName("phone");
        });

        modelBuilder.Entity<Manager>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__manager__3214EC2790A56EA6");
            entity.ToTable("manager");
            entity.Property(e => e.Id).ValueGeneratedNever().HasColumnName("ID");
            entity.Property(e => e.Fio).HasMaxLength(100).HasColumnName("fio");
            entity.Property(e => e.Login).HasMaxLength(50).HasColumnName("login");
            entity.Property(e => e.Password).HasMaxLength(50).HasColumnName("password");
            entity.Property(e => e.Phone).HasMaxLength(20).HasColumnName("phone");
        });

        modelBuilder.Entity<Master>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__master__3214EC27F4101112");
            entity.ToTable("master");
            entity.Property(e => e.Id).ValueGeneratedNever().HasColumnName("ID");
            entity.Property(e => e.Fio).HasMaxLength(100).HasColumnName("fio");
            entity.Property(e => e.Login).HasMaxLength(50).HasColumnName("login");
            entity.Property(e => e.Password).HasMaxLength(50).HasColumnName("password");
            entity.Property(e => e.Phone).HasMaxLength(20).HasColumnName("phone");
        });

        modelBuilder.Entity<Operator>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__operator__3214EC27738CCCA6");
            entity.ToTable("operator");
            entity.Property(e => e.Id).ValueGeneratedNever().HasColumnName("ID");
            entity.Property(e => e.Fio).HasMaxLength(100).HasColumnName("fio");
            entity.Property(e => e.Login).HasMaxLength(50).HasColumnName("login");
            entity.Property(e => e.Password).HasMaxLength(50).HasColumnName("password");
            entity.Property(e => e.Phone).HasMaxLength(20).HasColumnName("phone");
        });

        modelBuilder.Entity<Part>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__parts__3214EC27D7315B06");
            entity.ToTable("parts");
            entity.Property(e => e.Id).ValueGeneratedNever().HasColumnName("ID");
            entity.Property(e => e.Value).HasMaxLength(200);
        });

        modelBuilder.Entity<Request>(entity =>
        {
            entity.HasKey(e => e.RequestId).HasName("PK__request__E3C5DE512F2D4A32");
            entity.ToTable("request");
            entity.Property(e => e.RequestId).ValueGeneratedNever().HasColumnName("requestID");
            entity.Property(e => e.ClientId).HasColumnName("clientID");
            entity.Property(e => e.CompletionDate).HasColumnName("completionDate");
            entity.Property(e => e.HomeTechModel).HasColumnName("homeTechModel");
            entity.Property(e => e.ProblemDescryption).HasMaxLength(500).HasColumnName("problemDescryption");
            entity.Property(e => e.RequestStatus).HasColumnName("requestStatus");
            entity.Property(e => e.StartDate).HasColumnName("startDate");

            entity.HasOne(d => d.Client).WithMany(p => p.Requests)
                .HasForeignKey(d => d.ClientId)
                .HasConstraintName("FK__request__clientI__5441852A");

            entity.HasOne(d => d.HomeTechModelNavigation).WithMany(p => p.Requests)
                .HasForeignKey(d => d.HomeTechModel)
                .HasConstraintName("FK__request__homeTec__52593CB8");

            entity.HasOne(d => d.RequestStatusNavigation).WithMany(p => p.Requests)
                .HasForeignKey(d => d.RequestStatus)
                .HasConstraintName("FK__request__request__534D60F1");
        });

        modelBuilder.Entity<RequestPart>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__requestP__3214EC27AFD2F090");
            entity.ToTable("requestParts");
            entity.Property(e => e.Id).ValueGeneratedNever().HasColumnName("ID");
            entity.Property(e => e.PartId).HasColumnName("partID");
            entity.Property(e => e.RequestId).HasColumnName("requestID");

            entity.HasOne(d => d.Part).WithMany(p => p.RequestParts)
                .HasForeignKey(d => d.PartId)
                .HasConstraintName("FK__requestPa__partI__5BE2A6F2");

            entity.HasOne(d => d.Request).WithMany(p => p.RequestParts)
                .HasForeignKey(d => d.RequestId)
                .HasConstraintName("FK__requestPa__reque__5AEE82B9");
        });

        modelBuilder.Entity<RequestStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__requestS__3214EC275E78A29B");
            entity.ToTable("requestStatus");
            entity.Property(e => e.Id).ValueGeneratedNever().HasColumnName("ID");
            entity.Property(e => e.Value).HasMaxLength(50);
        });

        modelBuilder.Entity<TechModel>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__techMode__3214EC27502EA8F6");
            entity.ToTable("techModel");
            entity.Property(e => e.Id).ValueGeneratedNever().HasColumnName("ID");
            entity.Property(e => e.TechType).HasColumnName("techType");
            entity.Property(e => e.Value).HasMaxLength(100);

            entity.HasOne(d => d.TechTypeNavigation).WithMany(p => p.TechModels)
                .HasForeignKey(d => d.TechType)
                .HasConstraintName("FK__techModel__techT__440B1D61");
        });

        modelBuilder.Entity<TechType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__techType__3214EC2788FD984F");
            entity.ToTable("techType");
            entity.Property(e => e.Id).ValueGeneratedNever().HasColumnName("ID");
            entity.Property(e => e.Value).HasMaxLength(50);
        });

        modelBuilder.Entity<Work>(entity =>
        {
            entity.HasKey(e => e.CommentId).HasName("PK__work__CDDE91BDEE016053");
            entity.ToTable("work");
            entity.Property(e => e.CommentId).ValueGeneratedNever().HasColumnName("commentID");
            entity.Property(e => e.MasterId).HasColumnName("masterID");
            entity.Property(e => e.Message).HasMaxLength(500).HasColumnName("message");
            entity.Property(e => e.RequestId).HasColumnName("requestID");

            entity.HasOne(d => d.Master).WithMany(p => p.Works)
                .HasForeignKey(d => d.MasterId)
                .HasConstraintName("FK__work__masterID__571DF1D5");

            entity.HasOne(d => d.Request).WithMany(p => p.Works)
                .HasForeignKey(d => d.RequestId)
                .HasConstraintName("FK__work__requestID__5812160E");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}