using AutoMapper;
using Microsoft.EntityFrameworkCore;
using School.Core.Features.Students.Comand.Dtos;
using School.Core.Features.Students.QUERY.Dtos;
using School.Core.ServiceInterfaces;
using School.data.Entities;
using School.infrastrcture.Reposatory.ReposatoryImplementation;
using School.infrastrcture.Reposatory.ReposatoryInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School.Service.ServiceImplementition
{
    public class StudentService : IStudentService
    {
        private readonly IStudentReposatory studentReposatory;
        private readonly IMapper map;

        public StudentService(IStudentReposatory studentReposatory,IMapper map) 
        {
            this.studentReposatory = studentReposatory;
            this.map = map;
        }

        public async Task<GetByIdDto> GetStudentByIdAsync(int id)
        {
            var student =  await studentReposatory.GetTableAsTracking()
                .Include(p => p.Department)
                .FirstOrDefaultAsync(p => p.StudID == id);
             var res = map.Map<GetByIdDto>(student);
             return res;
        }

        public async Task<IEnumerable<GetallDto>> GetAllStudentsAsync()
        {
            
            var students =map.Map<IEnumerable<GetallDto>>(await studentReposatory.GetallStudentsAsync());
           return students;
        }

        public async Task<string> AddStudentAsunc(AddStudentDto Student)
        {
            var std = await studentReposatory.GetTableAsTracking().FirstOrDefaultAsync(p => p.Name == Student.Name);
            if (std is not null) return "this name Already Exist";
            if (Student.DID is null) return "Cant be Added";
            var res = await studentReposatory.AddAsync(map.Map<Student>(Student));
            return "Added succesfuly";
        }
    }
}
