using Microsoft.EntityFrameworkCore;
using ProjectSchedule.Data;
using ProjectSchedule.Entities;
using Serilog;

namespace ProjectSchedule.Repositories.Implementations;

internal class AuditoriumRepository : IAuditoriumRepository
{
    private readonly DataContext _context;
    public AuditoriumRepository(DataContext context) => _context = context;

    public IEnumerable<Auditorium> ReadAuditoriums()
    {
        Log.Information("Чтение списка аудиторий");
        return _context.Auditoriums.AsNoTracking().ToList();
    }

    public Auditorium ReadAuditoriumById(int id)
    {
        Log.Information("Чтение аудитории по Id={Id}", id);
        return _context.Auditoriums.AsNoTracking().FirstOrDefault(a => a.Id == id)
            ?? throw new InvalidDataException($"Аудитория с Id={id} не найдена");
    }

    public void CreateAuditorium(Auditorium auditorium)
    {
        Log.Information("Создание аудитории: {@Auditorium}", auditorium);
        _context.Auditoriums.Add(auditorium);
        _context.SaveChanges();
    }

    public void UpdateAuditorium(Auditorium auditorium)
    {
        Log.Information("Обновление аудитории: {@Auditorium}", auditorium);
        _context.Auditoriums.Update(auditorium);
        _context.SaveChanges();
    }

    public void DeleteAuditorium(int id)
    {
        Log.Information("Удаление аудитории с Id={Id}", id);
        var auditorium = _context.Auditoriums.Find(id);
        if (auditorium != null)
        {
            _context.Auditoriums.Remove(auditorium);
            _context.SaveChanges();
        }
    }
}