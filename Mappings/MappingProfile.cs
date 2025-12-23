using AutoMapper;
using StudentManagementAPI.Data.Models;
using StudentManagementAPI.DTOs;

namespace StudentManagementAPI.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Student, StudentDto>();
            CreateMap<CreateStudentDto, Student>();
            CreateMap<UpdateStudentDto, Student>();
        }
    }
}
