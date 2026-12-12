using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;
using AutoService.Enums;

namespace AutoService.Models
{
    [Table("work_types")]
    public class WorkType
    {
        [Key]
        [Column("id")]
        public int Id { get; protected internal set; }

        [Required]
        [Column("name")]
        [DisplayName("Название")]
        public string Name { get; protected internal set; } = string.Empty;

        [Required]
        [Column("hours")]
        [DisplayName("Нормо-часы")]
        public decimal Hours { get; protected internal set; }

        [Required]
        [Column("price")]
        [DisplayName("Стоимость")]
        public decimal Price { get; protected internal set; }

        [Required]
        [Column("categories")]
        [Browsable(false)]
        public WorkCategory Categories { get; protected internal set; }

        [NotMapped]
        [DisplayName("Категории")]
        public string CategoriesDisplay => GetCategoriesDescription();

        [Browsable(false)]
        public ICollection<PerformedWork> PerformedWorks { get; protected internal set; } = new List<PerformedWork>();

        protected WorkType() { }

        private WorkType(string name, decimal hours, decimal price, WorkCategory categories)
        {
            Name = name;
            Hours = hours;
            Price = price;
            Categories = categories;
        }

        public static WorkType Create(string? name, decimal? hours, decimal? price, WorkCategory? categories)
        {
            if (name == null) throw new ArgumentNullException(nameof(name), "Название работы не может быть null.");
            if (hours == null) throw new ArgumentNullException(nameof(hours), "Нормо-часы не могут быть null.");
            if (price == null) throw new ArgumentNullException(nameof(price), "Стоимость не может быть null.");
            if (categories == null) throw new ArgumentNullException(nameof(categories), "Категории работ не могут быть null.");

            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Название работы не может быть пустым.");
            if (hours <= 0) throw new ArgumentException("Нормо-часы должны быть больше нуля.");
            if (price < 0) throw new ArgumentException("Стоимость не может быть отрицательной.");
            if (categories == WorkCategory.None) throw new ArgumentException("Выберите хотя бы одну категорию работы.");

            return new WorkType(name, hours.Value, price.Value, categories.Value);
        }

        internal void SetId(int id) => Id = id;

        private string GetCategoriesDescription()
        {
            var names = new List<string>();
            foreach (WorkCategory category in Enum.GetValues(typeof(WorkCategory)))
            {
                if (category != WorkCategory.None && Categories.HasFlag(category))
                {
                    FieldInfo? field = typeof(WorkCategory).GetField(category.ToString());
                    var attr = field?.GetCustomAttribute<DescriptionAttribute>();
                    names.Add(attr != null ? attr.Description : category.ToString());
                }
            }
            return string.Join(", ", names);
        }
    }
}