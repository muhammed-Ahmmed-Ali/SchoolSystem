using MediatR;
using School.Core.Bases;  
using School.Core.Features.Students.QUERY.Dtos;
using School.data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School.Core.Features.Students.QUERY.Models
{
    public class GetallstudentsQuery:IRequest<Response<IEnumerable<GetallDto>>>
    {
    }
}
