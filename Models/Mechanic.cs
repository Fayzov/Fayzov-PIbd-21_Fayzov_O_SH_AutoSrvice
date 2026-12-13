using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;
using AutoService.Enums;

namespace AutoService.Models
{
    [Table("mechanics")]
    public class Mechanic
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
        [Column("qualification")]
        [Browsable(false)]
        public Qualification Qualification { get; protected internal set; }

        [NotMapped]
        [DisplayName("Квалификация")]
        public string QualificationDisplay => GetQualificationDescription();

        [Required]
        [Column("experience_year")]
        [DisplayName("Стаж (лет)")]
        public int ExperienceYear { get; protected internal set; }

        [Browsable(false)]
        public ICollection<Appointment> Appointments { get; protected internal set; } = new List<Appointment>();

        protected Mechanic() { }

        private Mechanic(string name, string surname, Qualification qualification, int experienceYear)
        {
            Name = name;
            Surname = surname;
            Qualification = qualification;
            ExperienceYear = experienceYear;
        }

        public static Mechanic Create(string? name, string? surname, Qualification? qualification, int? experienceYear)
        {
            if (name == null) throw new ArgumentNullException(nameof(name), "Имя не может быть null.");
            if (surname == null) throw new ArgumentNullException(nameof(surname), "Фамилия не может быть null.");
            if (qualification == null) throw new ArgumentNullException(nameof(qualification), "Квалификация не может быть null.");
            if (experienceYear == null) throw new ArgumentNullException(nameof(experienceYear), "Стаж не может быть null.");

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Имя не может быть пустым.");
            if (string.IsNullOrWhiteSpace(surname))
                throw new ArgumentException("Фамилия не может быть пустой.");
            if (experienceYear < 0)
                throw new ArgumentException("Стаж не может быть отрицательным.");

            return new Mechanic(name, surname, qualification.Value, experienceYear.Value);
        }

        internal void SetId(int id) => Id = id;

        private string GetQualificationDescription()
        {
            FieldInfo? field = typeof(Qualification).GetField(Qualification.ToString());
            var attr = field?.GetCustomAttribute<DescriptionAttribute>();
            return attr != null ? attr.Description : Qualification.ToString();
        }
    }
}