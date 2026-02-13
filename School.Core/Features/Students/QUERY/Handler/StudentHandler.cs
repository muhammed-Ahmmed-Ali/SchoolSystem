using MediatR;
using School.Core.Bases;  
using School.Core.Features.Students.QUERY.Dtos;
using School.Core.Features.Students.QUERY.Models;
using School.Core.ServiceInterfaces;
using School.data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace School.Core.Features.Students.QUERY.Handler
{
    public class StudentHandler : ResponseHandler, 
        IRequestHandler<GetallstudentsQuery, Response<IEnumerable< GetallDto>>>,
       IRequestHandler<GetByIDQuery, Response<GetByIdDto>>
    {
        private readonly IStudentService stdservice;

        public StudentHandler(IStudentService stdservice)
        {
            this.stdservice = stdservice;
        }
        public async Task<Response<IEnumerable<GetallDto>>> Handle(GetallstudentsQuery request, CancellationToken cancellationToken)
        {
           var res= await stdservice.GetAllStudentsAsync();
            if (res is null || !res.Any())
                return NotFound<IEnumerable<GetallDto>>("Not Found");  
            return Success(res);
        }

        

        async Task<Response<GetByIdDto>> IRequestHandler<GetByIDQuery, Response<GetByIdDto>>.Handle(GetByIDQuery request, CancellationToken cancellationToken)
        {
            var res = await stdservice.GetStudentByIdAsync(request.Id);
            if (res is null)
                return NotFound<GetByIdDto>("Not Found");
            return Success(res);
        }
    }
}
