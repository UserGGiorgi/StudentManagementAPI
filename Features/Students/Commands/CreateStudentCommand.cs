using MediatR;
using StudentManagementAPI.DTOs;

namespace StudentManagementAPI.Features.Students.Commands
{
    public class CreateStudentCommand : IRequest<StudentDto>
    {
        public CreateStudentDto CreateStudentDto { get; set; } = null!;
    }
}
