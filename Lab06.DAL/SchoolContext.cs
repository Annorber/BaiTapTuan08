using Microsoft.EntityFrameworkCore; // QUAN TRỌNG: Dùng thư viện này cho .NET Core
using Lab06.DAL.Models;

namespace Lab06.DAL
{
    public class SchoolContext : DbContext
    {
        public DbSet<Student> Students { get; set; }

        // Cấu hình chuỗi kết nối trực tiếp trong hàm này
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Lưu ý: TrustServerCertificate=True thường cần thiết cho SQL Server mới
                optionsBuilder.UseSqlServer("Data Source=.\\SQLEXPRESS;Initial Catalog=SchoolDB;Integrated Security=True;TrustServerCertificate=True");
            }
        }
    }
}