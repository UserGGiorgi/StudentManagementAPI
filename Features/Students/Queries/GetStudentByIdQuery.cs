using MediatR;
using StudentManagementAPI.DTOs;

namespace StudentManagementAPI.Features.Students.Queries
{
    public class GetStudentByIdQuery : IRequest<StudentDto>
    {
        public int Id { get; set; }
    }
}
