using School.data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School.infrastrcture.Reposatory.ReposatoryInterfaces
{
    public interface IStudentReposatory:IGenericRepository<Student>
    {
        public Task<IEnumerable<Student>> GetallStudentsAsync();
    }
}
