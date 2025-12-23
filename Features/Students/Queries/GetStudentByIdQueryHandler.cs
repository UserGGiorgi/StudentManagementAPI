using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StudentManagementAPI.Data;
using StudentManagementAPI.Data.Models;
using StudentManagementAPI.DTOs;
using StudentManagementAPI.Exceptions;

namespace StudentManagementAPI.Features.Students.Queries
{
    public class GetStudentByIdQueryHandler : IRequestHandler<GetStudentByIdQuery, StudentDto>
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public GetStudentByIdQueryHandler(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<StudentDto> Handle(GetStudentByIdQuery request, CancellationToken cancellationToken)
        {
            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.Id == request.Id, cancellationToken);

            if (student == null)
                throw new NotFoundException(nameof(Student), request.Id);

            return _mapper.Map<StudentDto>(student);
        }
    }
}
