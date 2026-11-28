using Microsoft.EntityFrameworkCore;
using ProjectSchedule.Data;
using ProjectSchedule.Entities;
using Serilog;

namespace ProjectSchedule.Repositories.Implementations;

internal class CurriculumRepository : ICurriculumRepository
{
    private readonly DataContext _context;
    public CurriculumRepository(DataContext context) => _context = context;

    public IEnumerable<Curriculum> ReadCurriculums(DateTime? dateFrom = null,
        DateTime? dateTo = null, int? groupId = null, int? disciplineId = null)
    {
        Log.Information("Чтение списка учебных планов");
        var query = from c in _context.Curriculums.AsNoTracking()
                    join d in _context.Disciplines.AsNoTracking() on c.DisciplineId equals d.Id
                    join g in _context.StudentGroups.AsNoTracking() on c.GroupId equals g.Id
                    select Curriculum.CreateOperation(
                        c.Id, c.DisciplineId, c.GroupId, c.LectureCount, c.LabCount, d.Name, g.Name);

        return query.ToList();
    }

    public void CreateCurriculum(Curriculum curriculum)
    {
        Log.Information("Создание учебного плана: {@Curriculum}", curriculum);
        using var transaction = _context.Database.BeginTransaction();
        try
        {
            _context.Curriculums.Add(curriculum);
            _context.SaveChanges();
            transaction.Commit();
        }
        catch (Exception ex)
        {
            transaction.Rollback();
            Log.Error(ex, "Ошибка при создании учебного плана");
            throw;
        }
    }
}