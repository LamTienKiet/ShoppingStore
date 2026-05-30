using System.ComponentModel.DataAnnotations;

namespace Project_CuoiKi.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        [Required]
        public DateTime OrderDate { get; set; }

        [Required, StringLength(100)]
        public string CustomerName { get; set; }

        public decimal TotalAmount { get; set; }

        // Liên kết với bảng trung gian OrderProduct
        public virtual ICollection<OrderProduct> OrderProduct { get; set; }
    }
}
