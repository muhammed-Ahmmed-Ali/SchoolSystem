using MediatR;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using School.Api.Bases;
using School.Core.Features.Students.Comand.Dtos;
using School.Core.Features.Students.Comand.Models;
using School.Core.Features.Students.QUERY.Models;
using School.data.AppMetaData;
using Router = School.data.AppMetaData.Router;

namespace School.Api.Controllers.Student
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : AppController
    {
        private readonly IMediator mediator;

        public StudentController(IMediator mediator)
        {
            this.mediator = mediator;
        }
        [HttpGet(Router.StudentRoute.list)]
        public async Task<IActionResult> GetStudentsAsync()
        {
            var response=await mediator.Send(new GetallstudentsQuery());
            return NewResult(response);
        }
        [HttpGet(Router.StudentRoute.separatestudent)]
        public async Task<IActionResult> GetStudentByIdAsync(int id)
        {
            var response = await mediator.Send(new GetByIDQuery(id));
            return NewResult(response);
        }
        [HttpPost(Router.StudentRoute.Create)]
        public async Task<IActionResult> AddStudentAsync([FromBody]AddStudentDto student)
        {
            var response = await mediator.Send(new AddStudentCommand(student));
            return NewResult(response);
        }
    }
}
