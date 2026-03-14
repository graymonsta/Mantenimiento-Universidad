using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityMenuApp.Models;

namespace UniversityMenuApp.Repositories
{
    public interface ISubjectsRepository
    {
        List<Subject> GetAll();
        void Add(Subject subject);
        void Update(Subject subject);
        void Delete(int id);
    }
}
