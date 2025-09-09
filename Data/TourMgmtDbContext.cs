using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using TourMgmtAPI.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace TourMgmtAPI.Data;

public class TourMgmtDbContext : IdentityDbContext<IdentityUser>
{
    public TourMgmtDbContext()
    {
    }

    public TourMgmtDbContext(DbContextOptions<TourMgmtDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Bus> Buses { get; set; }

    public virtual DbSet<Trip> Trips { get; set; }

    public virtual DbSet<TripMaster> TripMasters { get; set; }

//    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
//        => optionsBuilder.UseSqlServer("Server=WIN11;Database=TourMgmtDb;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Bus>(entity =>
        {
            entity.HasKey(e => e.BusId).HasName("PK_Buses_BusId");

            entity.HasIndex(e => e.RegistrationNumber, "UQ_Buses_RegistrationNumber").IsUnique();

            entity.Property(e => e.FuelType).HasMaxLength(20);
            entity.Property(e => e.Manufacturer).HasMaxLength(50);
            entity.Property(e => e.RegistrationNumber).HasMaxLength(20);
        });

        modelBuilder.Entity<Trip>(entity =>
        {
            entity.HasKey(e => e.TripId).HasName("PK_Trips_TripId");

            entity.Property(e => e.CostOfTrip).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.DestinationLocation).HasMaxLength(100);
            entity.Property(e => e.NameOfTrip).HasMaxLength(100);
            entity.Property(e => e.StartingLocation).HasMaxLength(100);
        });

        modelBuilder.Entity<TripMaster>(entity =>
        {
            entity.HasKey(e => e.TripMasterId).HasName("PK_TripMaster_TripMasterId");

            entity.ToTable("TripMaster");

            entity.Property(e => e.ConductorName).HasMaxLength(100);
            entity.Property(e => e.DriverName).HasMaxLength(100);

            entity.HasOne(d => d.Bus).WithMany(p => p.TripMasters).HasForeignKey(d => d.BusId);

            entity.HasOne(d => d.Trip).WithMany(p => p.TripMasters).HasForeignKey(d => d.TripId);
        });

        //OnModelCreatingPartial(modelBuilder);
    }

    //partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
