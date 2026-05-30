using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Project_CuoiKi.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }

        [Required, StringLength(200)]
        public string ProductName { get; set; }

        public decimal Price { get; set; }

        public string? ImagePath { get; set; }

        public string Descripton { get; set; }

        // Khóa ngoại
        [ForeignKey("Category")]
        public int CategoryId { get; set; }

        public virtual Category Category { get; set; }

        

        // Liên kết với OrderProduct (n-n)
        public virtual ICollection<OrderProduct> OrderProduct { get; set; }
    }
}
