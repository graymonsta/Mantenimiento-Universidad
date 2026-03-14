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
        public List<Student> Students = new List<Student>();

        public List<Student> GetAll()
        {
            return new List<Student>
            {
                new Student { Id = 1, FullName = "Juan Sánchez", Email = "jsanchez@gmail.com" },
                new Student { Id = 2, FullName = "Cristian Ávila", Email = "crisavila@gmail.com" }
            };
        }
        public void Add(Student student)
        {
            Students.Add(student);
        }

        public void Update(Student student)
        {
            var existing = Students.FirstOrDefault(s => s.Id == student.Id);
            if (existing != null)
            {
                existing.FullName = student.FullName;
                existing.Email = student.Email;
            }
        }

        public void Delete(int id)
        {
            var student = Students.FirstOrDefault(s => s.Id == id);
            if (student != null)
            {
                Students.Remove(student);
            }
        }
    }
}

