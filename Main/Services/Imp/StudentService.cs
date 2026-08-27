using Main.Data;
using Main.Middleware.Excepions;
using Main.Models.Dtos;
using Main.Models.Entities;
using Main.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Main.Services.Implementations;

public class StudentService : IStudentService
{
    private readonly ApplicationDbContext _context;

    public StudentService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<StudentDto>> GetAllAsync()
    {
        return await _context.Students
            .AsNoTracking()
            .Select(s => new StudentDto(s.Id, s.FullName, s.Email, s.DateOfBirth))
            .ToListAsync();
    }

    public async Task<StudentDto?> GetByIdAsync(int id)
    {
        var s = await _context.Students.FindAsync(id);
        return s is null ? null : new StudentDto(s.Id, s.FullName, s.Email, s.DateOfBirth);
    }
    public async Task<StudentDto> CreateAsync(CreateStudentDto dto)
    {
        // verify logic 
        if(dto.DateOfBirth > DateTime.Now)
        {
            throw new BadImageFormatException("Date of birth cannt be in the future");
        }

        // verify same email
        var isEmailExist = await _context.Students.AnyAsync(s => s.Email == dto.Email);

        if (isEmailExist)
        {
            throw new BadRequestException("Email is already existed");
        }

        var student = new Student
        {
            FullName = dto.FullName,
            Email = dto.Email,
            DateOfBirth = dto.DateOfBirth
        };

        _context.Students.Add(student);
        await _context.SaveChangesAsync();

        return new StudentDto(student.Id, student.FullName, student.Email, student.DateOfBirth);
    }
}