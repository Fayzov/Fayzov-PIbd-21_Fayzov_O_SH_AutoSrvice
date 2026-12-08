using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using AutoService.Enums;

namespace AutoService.Models
{
    public class WorkType
    {
        public int Id { get; private set; }

        [DisplayName("Название")]
        public string Name { get; private set; }

        [DisplayName("Нормо-часы")]
        public decimal Hours { get; private set; }

        [DisplayName("Стоимость")]
        public decimal Price { get; private set; }

        [Browsable(false)] 
        public WorkCategory Categories { get; private set; }

        [DisplayName("Категории")]
        public string CategoriesDisplay => GetCategoriesDescription();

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
