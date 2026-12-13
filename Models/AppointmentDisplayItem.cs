using System;
using System.ComponentModel;

namespace AutoService.Models
{
    public class AppointmentDisplayItem
    {
        public int Id { get; set; }

        [DisplayName("Автомобиль")]
        public string CarInfo { get; set; } = string.Empty;

        [DisplayName("Механик")]
        public string MechanicInfo { get; set; } = string.Empty;

        [DisplayName("Дата и время записи")]
        public DateTime AppointmentDate { get; set; }
    }
}
