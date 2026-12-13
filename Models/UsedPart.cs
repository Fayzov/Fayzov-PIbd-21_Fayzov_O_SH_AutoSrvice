using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoService.Models
{
    [Table("used_parts")]
    public class UsedPart
    {
        [Key]
        [Column("id")]
        public int Id { get; protected internal set; }

        [Required]
        [Column("appointment_id")]
        public int AppointmentId { get; protected internal set; }

        [ForeignKey(nameof(AppointmentId))]
        [Browsable(false)]
        public Appointment? Appointment { get; protected internal set; }

        [Required]
        [Column("car_part_id")]
        public int CarPartId { get; protected internal set; }

        [ForeignKey(nameof(CarPartId))]
        [Browsable(false)]
        public CarPart? CarPart { get; protected internal set; }

        [Required]
        [Column("quantity")]
        public int Quantity { get; protected internal set; }

        protected UsedPart() { }

        private UsedPart(int appointmentId, int carPartId, int quantity)
        {
            AppointmentId = appointmentId;
            CarPartId = carPartId;
            Quantity = quantity;
        }

        public static UsedPart Create(int? appointmentId, int? carPartId, int? quantity)
        {
            if (appointmentId == null) throw new ArgumentNullException(nameof(appointmentId), "ID записи не может быть null.");
            if (carPartId == null) throw new ArgumentNullException(nameof(carPartId), "ID запчасти не может быть null.");
            if (quantity == null) throw new ArgumentNullException(nameof(quantity), "Количество не может быть null.");

            if (appointmentId <= 0) throw new ArgumentException("Некорректный ID записи.");
            if (carPartId <= 0) throw new ArgumentException("Некорректный ID запчасти.");
            if (quantity <= 0) throw new ArgumentException("Количество запчастей должно быть больше нуля.");

            return new UsedPart(appointmentId.Value, carPartId.Value, quantity.Value);
        }

        internal void SetId(int id) => Id = id;
    }
}