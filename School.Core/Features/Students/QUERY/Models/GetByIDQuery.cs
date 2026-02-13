using MediatR;
using School.Core.Bases; 
using School.Core.Features.Students.QUERY.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School.Core.Features.Students.QUERY.Models
{
    public class GetByIDQuery:IRequest<Response<GetByIdDto>>
    {
        public int Id { get; set; }
        public GetByIDQuery(int id) { Id = id; }   
    }
}
