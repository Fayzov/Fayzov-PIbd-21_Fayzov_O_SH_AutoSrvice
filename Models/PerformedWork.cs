using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoService.Models
{
    [Table("performed_works")]
    public class PerformedWork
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
        [Column("work_type_id")]
        public int WorkTypeId { get; protected internal set; }

        [ForeignKey(nameof(WorkTypeId))]
        [Browsable(false)]
        public WorkType? WorkType { get; protected internal set; }

        [Required]
        [Column("actual_hours")]
        public decimal ActualHours { get; protected internal set; }

        [Required]
        [Column("total_price")]
        public decimal TotalPrice { get; protected internal set; }

        protected PerformedWork() { }

        private PerformedWork(int appointmentId, int workTypeId, decimal actualHours, decimal totalPrice)
        {
            AppointmentId = appointmentId;
            WorkTypeId = workTypeId;
            ActualHours = actualHours;
            TotalPrice = totalPrice;
        }

        public static PerformedWork Create(int? appointmentId, int? workTypeId, decimal? actualHours, decimal? totalPrice)
        {
            if (appointmentId == null) throw new ArgumentNullException(nameof(appointmentId), "ID записи не может быть null.");
            if (workTypeId == null) throw new ArgumentNullException(nameof(workTypeId), "ID вида работы не может быть null.");
            if (actualHours == null) throw new ArgumentNullException(nameof(actualHours), "Фактические часы не могут быть null.");
            if (totalPrice == null) throw new ArgumentNullException(nameof(totalPrice), "Стоимость не может быть null.");

            if (appointmentId <= 0) throw new ArgumentException("Некорректный ID записи.");
            if (workTypeId <= 0) throw new ArgumentException("Некорректный ID вида работы.");
            if (actualHours < 0) throw new ArgumentException("Фактические часы не могут быть отрицательными.");
            if (totalPrice < 0) throw new ArgumentException("Стоимость не может быть отрицательной.");

            return new PerformedWork(appointmentId.Value, workTypeId.Value, actualHours.Value, totalPrice.Value);
        }

        internal void SetId(int id) => Id = id;
    }
}