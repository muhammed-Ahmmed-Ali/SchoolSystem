using Microsoft.EntityFrameworkCore;
using School.data.Entities;
using School.infrastrcture.Context;
using School.infrastrcture.Reposatory.ReposatoryInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School.infrastrcture.Reposatory.ReposatoryImplementation
{
    public class StudentReposatory : GenericRepository<Student>,IStudentReposatory
    {
        private readonly ApplicationDBContext context;

        public StudentReposatory(ApplicationDBContext context):base(context)
        {
            this.context = context;
        }
        public async Task<IEnumerable<Student>> GetallStudentsAsync()
        {
            return await  context.students.ToListAsync();
        }
    }
}
