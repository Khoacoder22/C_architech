using System.ComponentModel.DataAnnotations;
using System.Data;

namespace Main.Models.Dtos;

public record StudentDto(int Id, string FullName, string Email, DateTime DateOfBirth);

public class CreateStudentDto
{
    [Required(ErrorMessage = "Full name must be filled")]
    [StringLength(100, MinimumLength = 5, ErrorMessage = "Name must be up from 5 to 100")]
    public string ? FullName { get; set; }

    [Required(ErrorMessage = "Email can not be empty")]
    [EmailAddress(ErrorMessage = "Email format not right.")]
    public string ? Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Date of birth must not empty.")]
    public DateTime DateOfBirth { get; set; }
}