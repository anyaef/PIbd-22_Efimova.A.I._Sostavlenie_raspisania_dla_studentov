using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ProjectSchedule.Entities;

public class StudentGroup
{
    [Browsable(false)]
    public int Id { get; private set; }

    [DisplayName("Название группы")]
    [Required]
    [MaxLength(50)]
    public string Name { get; private set; } = string.Empty;

    [DisplayName("Количество студентов")]
    [Range(1, 100)]
    public int Size { get; private set; }

    private StudentGroup() { } // Для EF Core

    public static StudentGroup CreateEntity(int id, string name, int size)
    {
        return new StudentGroup
        {
            Id = id,
            Name = name ?? string.Empty,
            Size = size
        };
    }
}