using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using AB.Settings.Model.Entity.Models;

#nullable disable

namespace AB.Settings.Model.Entity.Context
{
    public partial class settingsContext : DbContext
    {
        public settingsContext()
        {
        }

        public settingsContext(DbContextOptions<settingsContext> options)
            : base(options)
        {
        }

        public virtual DbSet<set_applications> set_applications { get; set; }
        public virtual DbSet<set_modules> set_modules { get; set; }
        public virtual DbSet<set_settings> set_settings { get; set; }
        public virtual DbSet<set_settingsvalues> set_settingsvalues { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(System.Configuration.ConfigurationManager.AppSettings["settingsConnectionString"]);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<set_applications>(entity =>
            {
                entity.HasKey(e => e.applications_id);

                entity.Property(e => e.applications_name)
                    .IsRequired()
                    .HasMaxLength(128)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<set_modules>(entity =>
            {
                entity.HasKey(e => e.modules_id);

                entity.Property(e => e.modules_name)
                    .IsRequired()
                    .HasMaxLength(128)
                    .IsUnicode(false);

                entity.HasOne(d => d.applications)
                    .WithMany(p => p.set_modules)
                    .HasForeignKey(d => d.applications_id)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_set_modules_set_applications");
            });

            modelBuilder.Entity<set_settings>(entity =>
            {
                entity.HasKey(e => e.settings_id);

                entity.Property(e => e.settings_description).HasColumnType("text");

                entity.Property(e => e.settings_name)
                    .IsRequired()
                    .HasMaxLength(128)
                    .IsUnicode(false);

                entity.HasOne(d => d.modules)
                    .WithMany(p => p.set_settings)
                    .HasForeignKey(d => d.modules_id)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_set_settings_set_modules");
            });

            modelBuilder.Entity<set_settingsvalues>(entity =>
            {
                entity.HasKey(e => e.settingsvalues_id);

                entity.Property(e => e.settingsvalues_logusername)
                    .HasMaxLength(256)
                    .IsUnicode(false);

                entity.Property(e => e.settingsvalues_notes).HasColumnType("text");

                entity.Property(e => e.settingsvalues_value).HasColumnType("text");

                entity.HasOne(d => d.settings)
                    .WithMany(p => p.set_settingsvalues)
                    .HasForeignKey(d => d.settings_id)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_set_settingsvalues_set_settings");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
