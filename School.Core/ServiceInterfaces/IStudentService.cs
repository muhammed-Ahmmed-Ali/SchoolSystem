using School.Core.Features.Students.Comand.Dtos;
using School.Core.Features.Students.QUERY.Dtos;
using School.data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School.Core.ServiceInterfaces
{
    public interface IStudentService
    {
        public Task<IEnumerable<GetallDto>> GetAllStudentsAsync();
        public Task<GetByIdDto> GetStudentByIdAsync(int id);
        public Task<string> AddStudentAsunc(AddStudentDto Student);

    }
}
