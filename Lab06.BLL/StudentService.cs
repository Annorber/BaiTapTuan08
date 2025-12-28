using System.Collections.Generic;
using System.Linq;
using Lab06.DAL;
using Lab06.DAL.Models;

namespace Lab06.BLL
{
    public class StudentService
    {
        private readonly SchoolContext context = new SchoolContext();

        // Lấy danh sách sinh viên
        public List<Student> GetAll()
        {
            return context.Students.ToList();
        }

        // Hàm Thêm riêng
        public void Add(Student s)
        {
            context.Students.Add(s);
            context.SaveChanges();
        }

        // --- ĐÂY LÀ HÀM UPDATE BẠN CẦN ---
        public void Update(Student s)
        {
            // 1. Tìm sinh viên trong database dựa vào ID
            var existingStudent = context.Students.Find(s.StudentId);

            // 2. Nếu tìm thấy thì cập nhật dữ liệu
            if (existingStudent != null)
            {
                existingStudent.FullName = s.FullName;
                existingStudent.Age = s.Age;
                existingStudent.Major = s.Major;

                // 3. Lưu thay đổi xuống SQL
                context.SaveChanges();
            }
        }
        // ----------------------------------

        // Hàm Xóa
        public void Delete(int studentId)
        {
            var s = context.Students.Find(studentId);
            if (s != null)
            {
                context.Students.Remove(s);
                context.SaveChanges();
            }
        }
    }
}