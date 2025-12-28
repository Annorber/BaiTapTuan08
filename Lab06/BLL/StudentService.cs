using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lab06.DAL;

namespace Lab06.BLL
{
    public class StudentService
    {
        private readonly SchoolContext _context = new SchoolContext();

        public List<Student> GetAll() => _context.Students.ToList();

        public void Add(Student s) { _context.Students.Add(s); _context.SaveChanges(); } // [cite: 24]

        public void Update(Student s)
        {
            var existing = _context.Students.Find(s.StudentId);
            if (existing != null)
            {
                existing.FullName = s.FullName;
                existing.Age = s.Age;
                existing.Major = s.Major;
                _context.SaveChanges(); // [cite: 31]
            }
        }

        public void Delete(int id)
        {
            var student = _context.Students.Find(id);
            if (student != null)
            {
                _context.Students.Remove(student);
                _context.SaveChanges(); // [cite: 28, 29]
            }
        }
    }
}
