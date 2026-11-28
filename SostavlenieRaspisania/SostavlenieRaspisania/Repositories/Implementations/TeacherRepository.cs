using Microsoft.EntityFrameworkCore;
using ProjectSchedule.Data;
using ProjectSchedule.Entities;
using Serilog;

namespace ProjectSchedule.Repositories.Implementations;

internal class TeacherRepository : ITeacherRepository
{
    private readonly DataContext _context;
    public TeacherRepository(DataContext context) => _context = context;

    public IEnumerable<Teacher> ReadTeachers()
    {
        Log.Information("Чтение списка преподавателей");
        return _context.Teachers.AsNoTracking().ToList();
    }

    public Teacher ReadTeacherById(int id)
    {
        Log.Information("Чтение преподавателя по Id={Id}", id);
        return _context.Teachers.AsNoTracking().FirstOrDefault(t => t.Id == id)
            ?? throw new InvalidDataException($"Преподаватель с Id={id} не найден");
    }

    public void CreateTeacher(Teacher teacher)
    {
        Log.Information("Создание преподавателя: {@Teacher}", teacher);
        _context.Teachers.Add(teacher);
        _context.SaveChanges();
    }

    public void UpdateTeacher(Teacher teacher)
    {
        Log.Information("Обновление преподавателя: {@Teacher}", teacher);
        _context.Teachers.Update(teacher);
        _context.SaveChanges();
    }

    public void DeleteTeacher(int id)
    {
        Log.Information("Удаление преподавателя с Id={Id}", id);
        var teacher = _context.Teachers.Find(id);
        if (teacher != null)
        {
            _context.Teachers.Remove(teacher);
            _context.SaveChanges();
        }
    }
}