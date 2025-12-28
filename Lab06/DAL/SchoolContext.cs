using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab06.DAL
{
    public class SchoolContext : DbContext
    {
       
        public SchoolContext() : base("name=SchoolDBConnectionString") { }

        public DbSet<Student> Students { get; set; } // [cite: 15]
    }
}
