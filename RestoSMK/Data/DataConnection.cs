using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using RestoSMK.Models;

namespace RestoSMK.Data;

public partial class DataConnection : DbContext
{
    public DataConnection()
    {
    }

    public DataConnection(DbContextOptions<DataConnection> options)
        : base(options)
    {
    }

    public virtual DbSet<DetailTransaksi> DetailTransaksis { get; set; }

    public virtual DbSet<Meja> Mejas { get; set; }

    public virtual DbSet<Menu> Menus { get; set; }

    public virtual DbSet<Transaksi> Transaksis { get; set; }

    public virtual DbSet<Transit> Transits { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=RestoSMK;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DetailTransaksi>(entity =>
        {
            entity.HasKey(e => e.DetailId).HasName("PK__detail_t__38E9A22421BAE9C3");

            entity.ToTable("detail_transaksi");

            entity.Property(e => e.DetailId).HasColumnName("detail_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Harga)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("harga");
            entity.Property(e => e.MenuId).HasColumnName("menu_id");
            entity.Property(e => e.Qty).HasColumnName("qty");
            entity.Property(e => e.TransaksiId).HasColumnName("transaksi_id");

            entity.HasOne(d => d.Menu).WithMany(p => p.DetailTransaksis)
                .HasForeignKey(d => d.MenuId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_detail_menu");

            entity.HasOne(d => d.Transaksi).WithMany(p => p.DetailTransaksis)
                .HasForeignKey(d => d.TransaksiId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_detail_transaksi");
        });

        modelBuilder.Entity<Meja>(entity =>
        {
            entity.HasKey(e => e.MejaId).HasName("PK__meja__1FECF34A98D64F95");

            entity.ToTable("meja");

            entity.HasIndex(e => e.NoMeja, "UQ__meja__52053DE68EBEA8F9").IsUnique();

            entity.Property(e => e.MejaId).HasColumnName("meja_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Kapasitas)
                .HasDefaultValue(2)
                .HasColumnName("kapasitas");
            entity.Property(e => e.NoMeja).HasColumnName("no_meja");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("status");
        });

        modelBuilder.Entity<Menu>(entity =>
        {
            entity.HasKey(e => e.MenuId).HasName("PK__menu__4CA0FADCC544BAE9");

            entity.ToTable("menu");

            entity.Property(e => e.MenuId).HasColumnName("menu_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Foto).HasColumnName("foto");
            entity.Property(e => e.Harga)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("harga");
            entity.Property(e => e.NamaMenu)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nama_menu");
            entity.Property(e => e.Stok).HasColumnName("stok");
        });

        modelBuilder.Entity<Transaksi>(entity =>
        {
            entity.HasKey(e => e.TransaksiId).HasName("PK__transaks__6E0C94867CE3BD5F");

            entity.ToTable("transaksi");

            entity.HasIndex(e => e.KodeBooking, "UQ__transaks__D4DD7E38C3AEEFA8").IsUnique();

            entity.Property(e => e.TransaksiId).HasColumnName("transaksi_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Kekurangan)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("kekurangan");
            entity.Property(e => e.KodeBooking)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("kode_booking");
            entity.Property(e => e.MejaId).HasColumnName("meja_id");
            entity.Property(e => e.MetodePembayaranDp)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("metode_pembayaran_dp");
            entity.Property(e => e.MetodePembayaranTrx)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("metode_pembayaran_trx");
            entity.Property(e => e.NominalDp)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("nominal_dp");
            entity.Property(e => e.StatusPembayaranDp)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("status_pembayaran_dp");
            entity.Property(e => e.StatusTransaksi)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("status_transaksi");
            entity.Property(e => e.TglJamTrx)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("tgl_jam_trx");
            entity.Property(e => e.TotalBayar)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_bayar");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Meja).WithMany(p => p.Transaksis)
                .HasForeignKey(d => d.MejaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_transaksi_meja");

            entity.HasOne(d => d.User).WithMany(p => p.Transaksis)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_transaksi_users");
        });

        modelBuilder.Entity<Transit>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("transit");

            entity.Property(e => e.Kolom1)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("kolom1");
            entity.Property(e => e.Kolom2).HasColumnName("kolom2");
            entity.Property(e => e.Kolom3)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("kolom3");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__users__B9BE370F95C7214D");

            entity.ToTable("users");

            entity.HasIndex(e => e.Email, "UQ__users__AB6E6164C7B76036").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.Alamat)
                .HasColumnType("text")
                .HasColumnName("alamat");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.Nama)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nama");
            entity.Property(e => e.NoHp)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("no_hp");
            entity.Property(e => e.Password)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("password");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("status");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
