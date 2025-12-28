using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab06.DAL
{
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
