using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoService.Models
{
    [Table("cars")]
    public class Car
    {
        [Key]
        [Column("id")]
        public int Id { get; protected internal set; }

        [Required]
        [Column("client_id")]
        [DisplayName("ID клиента")]
        public int ClientId { get; protected internal set; }

        [ForeignKey(nameof(ClientId))]
        [Browsable(false)]
        public Client? Client { get; protected internal set; }

        [Required]
        [Column("brand")]
        [DisplayName("Марка")]
        public string Brand { get; protected internal set; } = string.Empty;

        [Required]
        [Column("model")]
        [DisplayName("Модель")]
        public string Model { get; protected internal set; } = string.Empty;

        [Required]
        [Column("car_numbers")]
        [DisplayName("Госномер")]
        public string CarNumbers { get; protected internal set; } = string.Empty;

        [Browsable(false)]
        public ICollection<Appointment> Appointments { get; protected internal set; } = new List<Appointment>();

        protected Car() { }

        private Car(int clientId, string brand, string model, string carNumbers)
        {
            ClientId = clientId;
            Brand = brand;
            Model = model;
            CarNumbers = carNumbers;
        }

        public static Car Create(int? clientId, string? brand, string? model, string? carNumbers)
        {
            if (clientId == null) throw new ArgumentNullException(nameof(clientId), "ID клиента не может быть null.");
            if (brand == null) throw new ArgumentNullException(nameof(brand), "Марка не может быть null.");
            if (model == null) throw new ArgumentNullException(nameof(model), "Модель не может быть null.");
            if (carNumbers == null) throw new ArgumentNullException(nameof(carNumbers), "Номер авто не может быть null.");

            if (clientId <= 0) throw new ArgumentException("Некорректный ID клиента.");
            if (string.IsNullOrWhiteSpace(brand)) throw new ArgumentException("Марка не может быть пустой.");
            if (string.IsNullOrWhiteSpace(model)) throw new ArgumentException("Модель не может быть пустой.");
            if (string.IsNullOrWhiteSpace(carNumbers)) throw new ArgumentException("Номер авто не может быть пустым.");

            return new Car(clientId.Value, brand, model, carNumbers);
        }

        internal void SetId(int id) => Id = id;
    }
}