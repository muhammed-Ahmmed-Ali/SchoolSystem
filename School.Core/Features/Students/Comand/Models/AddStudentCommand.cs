using MediatR;
using School.Core.Bases;
using School.Core.Features.Students.Comand.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School.Core.Features.Students.Comand.Models
{
    public class AddStudentCommand:IRequest<Response<string>>
    {
        public AddStudentCommand(AddStudentDto student)
        {
            Student = student;
        }

        public AddStudentDto Student { get; set; }
    }
}
