using System;
using System.ComponentModel;

namespace AutoService.Models
{
    public class PerformedWorkDisplayItem
    {
        public int Id { get; set; }

        [DisplayName("Запись на ремонт")]
        public string AppointmentInfo { get; set; } = string.Empty;

        [DisplayName("Вид работы")]
        public string WorkTypeInfo { get; set; } = string.Empty;

        [DisplayName("Фактические часы")]
        public decimal ActualHours { get; set; }

        [DisplayName("Итоговая стоимость")]
        public decimal TotalPrice { get; set; }
    }
}
