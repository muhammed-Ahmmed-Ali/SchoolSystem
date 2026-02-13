using MediatR;
using School.Core.Bases;
using School.Core.Features.Students.Comand.Dtos;
using School.Core.Features.Students.Comand.Models;
using School.Core.ServiceInterfaces;
using School.data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School.Core.Features.Students.Comand.Handler
{
    public class AddStudentHandler : ResponseHandler, IRequestHandler<AddStudentCommand, Response<string>>
    {
        private readonly IStudentService service;

        public AddStudentHandler(IStudentService service)
        {
            this.service = service;
        }
        public async Task<Response<string>> Handle(AddStudentCommand request, CancellationToken cancellationToken)
        {
            var Addstud=await service.AddStudentAsunc(request.Student);
            if (Addstud == "this name Already Exist"||Addstud== "Cant be Added")
                return BadRequest<string>();
            else
                return Created<string>("Student Added");
        }
    }
}
