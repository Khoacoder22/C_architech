using Main.Models.Entities;
using System.ComponentModel.DataAnnotations;

namespace Main.models.Entities;

public class Score
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public Student?  Student { get; set; }
    public int SubjectId { get; set; }
    [Range(0, 100)]
    public double Value { get; set; }
}