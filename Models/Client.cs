using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoService.Models
{
    [Table("clients")]
    public class Client
    {
        [Key]
        [Column("id")]
        public int Id { get; protected internal set; }

        [Required]
        [Column("name")]
        [DisplayName("Имя")]
        public string Name { get; protected internal set; } = string.Empty;

        [Required]
        [Column("surname")]
        [DisplayName("Фамилия")]
        public string Surname { get; protected internal set; } = string.Empty;

        [Required]
        [Column("phone")]
        [DisplayName("Телефон")]
        public string Phone { get; protected internal set; } = string.Empty;

        [Browsable(false)]
        public ICollection<Car> Cars { get; protected internal set; } = new List<Car>();

        protected Client() { }

        private Client(string name, string surname, string phone)
        {
            Name = name;
            Surname = surname;
            Phone = phone;
        }

        public static Client Create(string? name, string? surname, string? phone)
        {
            if (name == null) throw new ArgumentNullException(nameof(name), "Имя не может быть null.");
            if (surname == null) throw new ArgumentNullException(nameof(surname), "Фамилия не может быть null.");
            if (phone == null) throw new ArgumentNullException(nameof(phone), "Телефон не может быть null.");

            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Имя не может быть пустым.");
            if (string.IsNullOrWhiteSpace(surname)) throw new ArgumentException("Фамилия не может быть пустой.");
            if (string.IsNullOrWhiteSpace(phone)) throw new ArgumentException("Телефон не может быть пустым.");

            foreach (char c in phone)
            {
                if (!char.IsDigit(c) && c != '+' && c != '-' && c != ' ')
                {
                    throw new ArgumentException("Телефон должен содержать только цифры, пробелы, '+' или '-'.");
                }
            }

            if (phone.Trim().Length < 5)
                throw new ArgumentException("Телефон слишком короткий.");

            return new Client(name, surname, phone);
        }

        internal void SetId(int id) => Id = id;
    }
}