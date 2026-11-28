using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using ProjectSchedule.Entities.Enums;

namespace ProjectSchedule.Entities;

public class Discipline
{
    [Browsable(false)]
    public int Id { get; private set; }

    [DisplayName("Название дисциплины")]
    [Required]
    [MaxLength(100)]
    public string Name { get; private set; } = string.Empty;

    [DisplayName("Курс")]
    [Range(1, 6)]
    public int Course { get; private set; }

    [DisplayName("Типы занятий")]
    public LessonType LessonType { get; private set; }

    private Discipline() { } // Для EF Core

    public static Discipline CreateEntity(int id, string name, int course, LessonType lessonType)
    {
        return new Discipline
        {
            Id = id,
            Name = name ?? string.Empty,
            Course = course,
            LessonType = lessonType
        };
    }
}