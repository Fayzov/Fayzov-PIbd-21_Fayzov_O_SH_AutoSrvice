using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoService.Models
{
    [Table("appointments")]
    public class Appointment
    {
        [Key]
        [Column("id")]
        public int Id { get; protected internal set; }

        [Required]
        [Column("car_id")]
        public int CarId { get; protected internal set; }

        [ForeignKey(nameof(CarId))]
        [Browsable(false)]
        public Car? Car { get; protected internal set; }

        [Required]
        [Column("mechanic_id")]
        public int MechanicId { get; protected internal set; }

        [ForeignKey(nameof(MechanicId))]
        [Browsable(false)]
        public Mechanic? Mechanic { get; protected internal set; }

        [Required]
        [Column("appointment_date")]
        public DateTime AppointmentDate { get; protected internal set; }

        [Browsable(false)]
        public ICollection<PerformedWork> PerformedWorks { get; protected internal set; } = new List<PerformedWork>();

        [Browsable(false)]
        public ICollection<UsedPart> UsedParts { get; protected internal set; } = new List<UsedPart>();

        protected Appointment() { }

        private Appointment(int carId, int mechanicId, DateTime appointmentDate)
        {
            CarId = carId;
            MechanicId = mechanicId;
            AppointmentDate = appointmentDate;
        }

        public static Appointment Create(int? carId, int? mechanicId, DateTime? appointmentDate)
        {
            if (carId == null) throw new ArgumentNullException(nameof(carId), "ID автомобиля не может быть null.");
            if (mechanicId == null) throw new ArgumentNullException(nameof(mechanicId), "ID механика не может быть null.");
            if (appointmentDate == null) throw new ArgumentNullException(nameof(appointmentDate), "Дата не может быть null.");

            if (carId <= 0) throw new ArgumentException("Некорректный ID автомобиля.");
            if (mechanicId <= 0) throw new ArgumentException("Некорректный ID механика.");
            if (appointmentDate == default) throw new ArgumentException("Дата записи не может быть пустой.");

            return new Appointment(carId.Value, mechanicId.Value, appointmentDate.Value);
        }

        internal void SetId(int id) => Id = id;
    }
}