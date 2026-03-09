using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityMenuApp.Models;

namespace UniversityMenuApp.Repositories
{
    public class StudentRepository : IStudentsRepository
    {
        public List<Student> GetAll()
        {
            return new List<Student>
        {
            new Student { Id = 1, FullName = "Juan Pérez", Email = "jperez@gmail.com" },
            new Student { Id = 2, FullName = "Emilia Paz", Email = "emipaz@gmail.com" }
        };
        }
    }
}
