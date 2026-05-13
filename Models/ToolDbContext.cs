using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using QuanLyMuonTB_65134382.Models;

namespace QuanLyMuonTB_65134382.Data
{
    public class ToolDbContext : DbContext
    {
        public ToolDbContext() : base("name=ToolDbContext") { }

        public DbSet<CHITIETPHIEUMUON> CHITIETPHIEUMUONs { get; set; }
        public DbSet<CHITIETPHIEUSUA> CHITIETPHIEUSUAs { get; set; }
        public DbSet<DONGTHIETBI> DONGTHIETBIs { get; set; }
        public DbSet<KHOA> KHOAs { get; set; }
        public DbSet<NGANH> NGANHs { get; set; }
        public DbSet<NHANVIEN> NHANVIENs { get; set; }
        public DbSet<PHIEUMUON> PHIEUMUONs { get; set; }
        public DbSet<PHIEUSUA> PHIEUSUAs { get; set; }
        public DbSet<PHONG> PHONGs { get; set; }
        public DbSet<SINHVIEN> SINHVIENs { get; set; }
        public DbSet<TAIKHOAN> TAIKHOANs { get; set; }
        public DbSet<THIETBI> THIETBIs { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();

            modelBuilder.Entity<CHITIETPHIEUMUON>()
                .HasKey(ct => new { ct.MAPM, ct.MATB });

            modelBuilder.Entity<CHITIETPHIEUMUON>()
                .HasRequired(ct => ct.PHIEUMUON)
                .WithMany(pm => pm.CHITIETPHIEUMUONs)
                .HasForeignKey(ct => ct.MAPM);

            modelBuilder.Entity<CHITIETPHIEUMUON>()
                .HasRequired(ct => ct.THIETBI)
                .WithMany(tb => tb.CHITIETPHIEUMUONs)
                .HasForeignKey(ct => ct.MATB);

            modelBuilder.Entity<CHITIETPHIEUSUA>()
                .HasKey(ct => new { ct.MAPS, ct.MATB });

            modelBuilder.Entity<THIETBI>().HasKey(tb => tb.MATB);

            modelBuilder.Entity<THIETBI>()
                .HasRequired(tb => tb.DONGTHIETBI)
                .WithMany(d => d.THIETBIs)
                .HasForeignKey(tb => tb.MADONGTB);

            modelBuilder.Entity<THIETBI>()
                .HasRequired(tb => tb.PHONG)
                .WithMany(p => p.THIETBIs)
                .HasForeignKey(tb => tb.MAP);

            modelBuilder.Entity<PHIEUMUON>().HasKey(pm => pm.MAPM);

            modelBuilder.Entity<PHIEUMUON>()
                .HasRequired(pm => pm.NHANVIEN)
                .WithMany(nv => nv.PHIEUMUONs)
                .HasForeignKey(pm => pm.MANV);

            modelBuilder.Entity<PHIEUMUON>()
                .HasRequired(pm => pm.SINHVIEN)
                .WithMany(sv => sv.PHIEUMUONs)
                .HasForeignKey(pm => pm.MASV);

            modelBuilder.Entity<PHIEUSUA>().HasKey(ps => ps.MAPS);

            modelBuilder.Entity<SINHVIEN>().HasKey(sv => sv.MASV);

            modelBuilder.Entity<SINHVIEN>()
                .HasRequired(sv => sv.KHOA)
                .WithMany(k => k.SINHVIENs)
                .HasForeignKey(sv => sv.MAKHOA);

            modelBuilder.Entity<SINHVIEN>()
                .HasRequired(sv => sv.NGANH)
                .WithMany(n => n.SINHVIENs)
                .HasForeignKey(sv => sv.MANGANH);

            modelBuilder.Entity<NHANVIEN>().HasKey(nv => nv.MANV);

            modelBuilder.Entity<KHOA>().HasKey(k => k.MAKHOA);

            modelBuilder.Entity<NGANH>().HasKey(n => n.MANGANH);

            modelBuilder.Entity<PHONG>().HasKey(p => p.MAP);

            modelBuilder.Entity<DONGTHIETBI>().HasKey(d => d.MADONGTB);

            modelBuilder.Entity<TAIKHOAN>().HasKey(tk => tk.TENDANGNHAP);

            modelBuilder.Entity<TAIKHOAN>()
                .HasOptional(tk => tk.NHANVIEN)
                .WithMany(nv => nv.TAIKHOANs) 
                .HasForeignKey(tk => tk.MANV); 

            // Cấu hình liên kết với SINHVIEN
            modelBuilder.Entity<TAIKHOAN>()
                .HasOptional(tk => tk.SINHVIEN)
                .WithMany(sv => sv.TAIKHOANs) 
                .HasForeignKey(tk => tk.MASV); 
        }
    }
}
