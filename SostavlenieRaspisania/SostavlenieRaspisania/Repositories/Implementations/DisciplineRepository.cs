using Microsoft.EntityFrameworkCore;
using ProjectSchedule.Data;
using ProjectSchedule.Entities;
using Serilog;

namespace ProjectSchedule.Repositories.Implementations;

internal class DisciplineRepository : IDisciplineRepository
{
    private readonly DataContext _context;
    public DisciplineRepository(DataContext context) => _context = context;

    public IEnumerable<Discipline> ReadDisciplines()
    {
        Log.Information("Чтение списка дисциплин");
        return _context.Disciplines.AsNoTracking().ToList();
    }

    public Discipline ReadDisciplineById(int id)
    {
        Log.Information("Чтение дисциплины по Id={Id}", id);
        return _context.Disciplines.AsNoTracking().FirstOrDefault(d => d.Id == id)
            ?? throw new InvalidDataException($"Дисциплина с Id={id} не найдена");
    }

    public void CreateDiscipline(Discipline discipline)
    {
        Log.Information("Создание дисциплины: {@Discipline}", discipline);
        _context.Disciplines.Add(discipline);
        _context.SaveChanges();
    }

    public void UpdateDiscipline(Discipline discipline)
    {
        Log.Information("Обновление дисциплины: {@Discipline}", discipline);
        _context.Disciplines.Update(discipline);
        _context.SaveChanges();
    }

    public void DeleteDiscipline(int id)
    {
        Log.Information("Удаление дисциплины с Id={Id}", id);
        var discipline = _context.Disciplines.Find(id);
        if (discipline != null)
        {
            _context.Disciplines.Remove(discipline);
            _context.SaveChanges();
        }
    }
}