using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoService.Models
{
    [Table("car_parts")]
    public class CarPart
    {
        [Key]
        [Column("id")]
        public int Id { get; protected internal set; }

        [Required]
        [Column("name")]
        [DisplayName("Название")]
        public string Name { get; protected internal set; } = string.Empty;

        [Required]
        [Column("article")]
        [DisplayName("Артикул")]
        public string Article { get; protected internal set; } = string.Empty;

        [Required]
        [Column("price")]
        [DisplayName("Цена")]
        public decimal Price { get; protected internal set; }

        [Required]
        [Column("stock_quantity")]
        [DisplayName("Остаток на складе")]
        public int StockQuantity { get; protected internal set; }

        [Browsable(false)]
        public ICollection<UsedPart> UsedParts { get; protected internal set; } = new List<UsedPart>();

        protected CarPart() { }

        private CarPart(string name, string article, decimal price, int stockQuantity)
        {
            Name = name;
            Article = article;
            Price = price;
            StockQuantity = stockQuantity;
        }

        public static CarPart Create(string? name, string? article, decimal? price, int? stockQuantity)
        {
            if (name == null) throw new ArgumentNullException(nameof(name), "Название запчасти не может быть null.");
            if (article == null) throw new ArgumentNullException(nameof(article), "Артикул не может быть null.");
            if (price == null) throw new ArgumentNullException(nameof(price), "Цена не может быть null.");
            if (stockQuantity == null) throw new ArgumentNullException(nameof(stockQuantity), "Количество не может быть null.");

            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Введите название запчасти");
            if (string.IsNullOrWhiteSpace(article)) throw new ArgumentException("Введите артикул запчасти");
            if (price < 0) throw new ArgumentException("Цена не может быть отрицательной");
            if (stockQuantity < 0) throw new ArgumentException("Количество на складе не может быть отрицательным");

            return new CarPart(name, article, price.Value, stockQuantity.Value);
        }

        public void DecreaseStock(int quantity)
        {
            if (quantity <= 0) throw new ArgumentException("Количество для списания должно быть больше нуля.");
            if (StockQuantity < quantity) throw new InvalidOperationException($"Недостаточно запчастей на складе (доступно: {StockQuantity}).");
            StockQuantity -= quantity;
        }

       

        internal void SetId(int id) => Id = id;
    }
}