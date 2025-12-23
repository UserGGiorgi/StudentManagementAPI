using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StudentManagementAPI.Data;
using StudentManagementAPI.Data.Models;
using StudentManagementAPI.DTOs;

namespace StudentManagementAPI.Features.Students.Commands
{
    public class CreateStudentCommandHandler : IRequestHandler<CreateStudentCommand, StudentDto>
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public CreateStudentCommandHandler(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<StudentDto> Handle(CreateStudentCommand request, CancellationToken cancellationToken)
        {
            var existingStudent = await _context.Students
                .FirstOrDefaultAsync(s => s.Email == request.CreateStudentDto.Email, cancellationToken);

            if (existingStudent != null)
                throw new System.Exception("Email already exists");

            var student = _mapper.Map<Student>(request.CreateStudentDto);

            _context.Students.Add(student);
            await _context.SaveChangesAsync(cancellationToken);

            return _mapper.Map<StudentDto>(student);
        }
    }
}
