using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StudentManagementAPI.Data;
using StudentManagementAPI.Data.Models;
using StudentManagementAPI.DTOs;
using StudentManagementAPI.Exceptions;

namespace StudentManagementAPI.Features.Students.Commands
{
    public class UpdateStudentCommandHandler : IRequestHandler<UpdateStudentCommand, StudentDto>
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public UpdateStudentCommandHandler(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<StudentDto> Handle(UpdateStudentCommand request, CancellationToken cancellationToken)
        {
            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.Id == request.Id, cancellationToken);

            if (student == null)
                throw new NotFoundException(nameof(Student), request.Id);

            if (student.Email != request.UpdateStudentDto.Email)
            {
                var existingStudent = await _context.Students
                    .FirstOrDefaultAsync(s => s.Email == request.UpdateStudentDto.Email, cancellationToken);

                if (existingStudent != null)
                    throw new System.Exception("Email already exists");
            }

            _mapper.Map(request.UpdateStudentDto, student);
            await _context.SaveChangesAsync(cancellationToken);

            return _mapper.Map<StudentDto>(student);
        }
    }
}
