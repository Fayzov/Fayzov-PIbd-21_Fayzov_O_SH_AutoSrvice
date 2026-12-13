using System;
using System.ComponentModel;

namespace AutoService.Models
{
    public class UsedPartDisplayItem
    {
        public int Id { get; set; }

        [DisplayName("Запись на ремонт")]
        public string AppointmentInfo { get; set; } = string.Empty;

        [DisplayName("Запчасть")]
        public string CarPartInfo { get; set; } = string.Empty;

        [DisplayName("Количество")]
        public int Quantity { get; set; }
    }
}
