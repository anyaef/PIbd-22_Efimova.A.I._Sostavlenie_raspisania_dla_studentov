using Microsoft.EntityFrameworkCore;
using ProjectSchedule.Data;
using ProjectSchedule.Entities;
using Serilog;

namespace ProjectSchedule.Repositories.Implementations;

internal class StudentGroupRepository : IStudentGroupRepository
{
    private readonly DataContext _context;
    public StudentGroupRepository(DataContext context) => _context = context;

    public IEnumerable<StudentGroup> ReadStudentGroups()
    {
        Log.Information("Чтение списка групп");
        return _context.StudentGroups.AsNoTracking().ToList();
    }

    public StudentGroup ReadStudentGroupById(int id)
    {
        Log.Information("Чтение группы по Id={Id}", id);
        return _context.StudentGroups.AsNoTracking().FirstOrDefault(g => g.Id == id)
            ?? throw new InvalidDataException($"Группа с Id={id} не найдена");
    }

    public void CreateStudentGroup(StudentGroup group)
    {
        Log.Information("Создание группы: {@StudentGroup}", group);
        _context.StudentGroups.Add(group);
        _context.SaveChanges();
    }

    public void UpdateStudentGroup(StudentGroup group)
    {
        Log.Information("Обновление группы: {@StudentGroup}", group);
        _context.StudentGroups.Update(group);
        _context.SaveChanges();
    }

    public void DeleteStudentGroup(int id)
    {
        Log.Information("Удаление группы с Id={Id}", id);
        var group = _context.StudentGroups.Find(id);
        if (group != null)
        {
            _context.StudentGroups.Remove(group);
            _context.SaveChanges();
        }
    }
}