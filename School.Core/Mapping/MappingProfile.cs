using AutoMapper;
using School.Core.Features.Students.Comand.Dtos;
using School.Core.Features.Students.QUERY.Dtos;
using School.data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School.Core.Mapping
{
    public class MappingProfile:Profile
    {
        public MappingProfile() {

            CreateMap<Student, GetallDto>().ForMember(p => p.Departmentname, p => p.MapFrom(p => p.Department.DName));
            CreateMap<Student, GetByIdDto>().ForMember(p => p.Departmentname, p => p.MapFrom(p => p.Department.DName));
            CreateMap<AddStudentDto, Student>();


        }
    }
}
