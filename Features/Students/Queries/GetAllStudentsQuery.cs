using MediatR;
using StudentManagementAPI.DTOs;

namespace StudentManagementAPI.Features.Students.Queries
{
    public class GetAllStudentsQuery : IRequest<List<StudentDto>>
    {
        public string? Search { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
