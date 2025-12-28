using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab06.DAL.Models
{
    [Table("Student")] // Đặt tên bảng trong SQL
    public class Student
    {
        [Key]
        public int StudentId { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; }

        public int Age { get; set; }

        [StringLength(50)]
        public string Major { get; set; }
    }
}