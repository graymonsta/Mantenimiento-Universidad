using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityMenuApp.Models;

namespace UniversityMenuApp.Repositories
{
    public class TeachersRepository : ITeachersRepository
    {
        public List<Teacher> Teachers = new List<Teacher>();

        public List<Teacher> GetAll()
        {
            Teachers.Add(new Teacher { Id = 1, Name = "Julio Hernández", Email = "jechersa@unicah.edu" });
            Teachers.Add(new Teacher { Id = 2, Name = "Carlos Amador", Email = "camador@unicah.ed" });

            return Teachers;
        }

        public void Add(Teacher teacher)
        {
            Teachers.Add(teacher);
        }

        public void Update(Teacher teacher)
        {
            var existing = Teachers.FirstOrDefault(t => t.Id == teacher.Id);
            if (existing != null)
            {
                existing.Name = teacher.Name;
                existing.Email = teacher.Email;
            }
        }

        public void Delete(int id)
        {
            var teacher = Teachers.FirstOrDefault(t => t.Id == id);
            if (teacher != null)
            {
                Teachers.Remove(teacher);
            }
        }
    }
}
