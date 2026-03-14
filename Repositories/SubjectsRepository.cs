using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityMenuApp.Models;

namespace UniversityMenuApp.Repositories
{
    public class SubjectsRepository : ISubjectsRepository
    {
        public List<Subject> Subjects = new List<Subject>();

        public List<Subject> GetAll()
        {
            Subjects.Add(new Subject { Id = 1, Name = "Álgebra" });
            Subjects.Add(new Subject { Id = 2, Name = "Análisis y Diseño de Sistemas" });
            Subjects.Add(new Subject { Id = 3, Name = "Sistemas Operativos" });
            Subjects.Add(new Subject { Id = 4, Name = "Big Data" });

            return Subjects;
        }

        public void Add(Subject subject)
        {
            Subjects.Add(subject);
        }

        public void Update(Subject subject)
        {
            var existing = Subjects.FirstOrDefault(s => s.Id == subject.Id);
            if (existing != null)
            {
                existing.Name = subject.Name;
            }
        }

        public void Delete(int id)
        {
            var subject = Subjects.FirstOrDefault(s => s.Id == id);
            if (subject != null)
            {
                Subjects.Remove(subject);
            }
        }
    }
}
