using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ProjectSchedule.Entities;

public class Teacher
{
    [Browsable(false)]
    public int Id { get; private set; }

    [DisplayName("Имя")]
    [Required]
    [MaxLength(50)]
    public string FirstName { get; private set; } = string.Empty;

    [DisplayName("Фамилия")]
    [Required]
    [MaxLength(50)]
    public string LastName { get; private set; } = string.Empty;

    [Browsable(false)]
    public string FullName => $"{LastName} {FirstName}";

    private Teacher() { } // Для EF Core

    public static Teacher CreateEntity(int id, string firstName, string lastName)
    {
        return new Teacher
        {
            Id = id,
            FirstName = firstName ?? string.Empty,
            LastName = lastName ?? string.Empty
        };
    }
}