using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaterialManagementAuth.Models
{
    [Table("Operations")]
    public class Operation
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        public string Type { get; set; } //  "Отгрузка"

        [Required]
        public int Quantity { get; set; }

        [Required]
        public DateTime Date { get; set; }

        // Внешний ключ на материал
        public int MaterialId { get; set; }

        [ForeignKey("MaterialId")]
        public virtual tb_Materials Material { get; set; }

        // Внешний ключ на пользователя
        public string UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; }
    }
}