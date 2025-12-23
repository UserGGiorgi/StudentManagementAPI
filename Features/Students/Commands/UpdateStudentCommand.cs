using MediatR;
using StudentManagementAPI.DTOs;

namespace StudentManagementAPI.Features.Students.Commands
{
    public class UpdateStudentCommand : IRequest<StudentDto>
    {
        public int Id { get; set; }
        public UpdateStudentDto UpdateStudentDto { get; set; } = null!;
    }
}
