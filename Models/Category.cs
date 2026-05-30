using System.ComponentModel.DataAnnotations;

namespace Project_CuoiKi.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required, StringLength(100)]
        public string CategoryName { get; set; }


        public string? Description { get; set; }

        // Quan hệ 1-n: 1 Category có nhiều Product
        public virtual ICollection<Product> Product { get; set; }
    }
}
