using Microsoft.EntityFrameworkCore;
using AutoService.Models;

namespace AutoService.Data
{
    public class DataContext : DbContext
    {
        public DbSet<Client> Clients { get; set; }
        public DbSet<Car> Cars { get; set; }
        public DbSet<Mechanic> Mechanics { get; set; }
        public DbSet<WorkType> WorkTypes { get; set; }
        public DbSet<CarPart> CarParts { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<PerformedWork> PerformedWorks { get; set; }
        public DbSet<UsedPart> UsedParts { get; set; }

        public DataContext()
        {
        }

        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=autoservice_db;Username=postgres;Password=asdf1234");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Связь один-ко-многим: Client -> Car
            modelBuilder.Entity<Car>()
                .HasOne(c => c.Client)
                .WithMany(cl => cl.Cars)
                .HasForeignKey(c => c.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            // Связь один-ко-многим: Car -> Appointment
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Car)
                .WithMany(c => c.Appointments)
                .HasForeignKey(a => a.CarId)
                .OnDelete(DeleteBehavior.Restrict);

            // Связь один-ко-многим: Mechanic -> Appointment
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Mechanic)
                .WithMany(m => m.Appointments)
                .HasForeignKey(a => a.MechanicId)
                .OnDelete(DeleteBehavior.Restrict);

            // Настройка даты без часового пояса для корректной работы DateTimePicker с PostgreSQL
            modelBuilder.Entity<Appointment>()
                .Property(a => a.AppointmentDate)
                .HasColumnType("timestamp without time zone");

            // Связь многие-ко-многим через промежуточную таблицу PerformedWork (Appointment <-> WorkType)
            modelBuilder.Entity<PerformedWork>()
                .HasOne(pw => pw.Appointment)
                .WithMany(a => a.PerformedWorks)
                .HasForeignKey(pw => pw.AppointmentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PerformedWork>()
                .HasOne(pw => pw.WorkType)
                .WithMany(wt => wt.PerformedWorks)
                .HasForeignKey(pw => pw.WorkTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Связь многие-ко-многим через промежуточную таблицу UsedPart (Appointment <-> CarPart)
            modelBuilder.Entity<UsedPart>()
                .HasOne(up => up.Appointment)
                .WithMany(a => a.UsedParts)
                .HasForeignKey(up => up.AppointmentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UsedPart>()
                .HasOne(up => up.CarPart)
                .WithMany(cp => cp.UsedParts)
                .HasForeignKey(up => up.CarPartId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
