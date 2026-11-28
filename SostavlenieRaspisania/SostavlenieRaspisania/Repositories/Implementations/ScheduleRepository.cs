using Microsoft.EntityFrameworkCore;
using ProjectSchedule.Data;
using ProjectSchedule.Entities;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ProjectSchedule.Repositories.Implementations;

internal class ScheduleRepository : IScheduleRepository
{
    private readonly DataContext _context;
    public ScheduleRepository(DataContext context) => _context = context;

    public IEnumerable<Schedule> ReadSchedules(DateTime? dateFrom = null,
        DateTime? dateTo = null, int? teacherId = null, int? auditoriumId = null)
    {
        Log.Information("Чтение расписания");
        var query = from s in _context.Schedules.AsNoTracking()
                    join c in _context.Curriculums.AsNoTracking() on s.CurriculumId equals c.Id
                    join d in _context.Disciplines.AsNoTracking() on c.DisciplineId equals d.Id
                    join g in _context.StudentGroups.AsNoTracking() on c.GroupId equals g.Id
                    join t in _context.Teachers.AsNoTracking() on s.TeacherId equals t.Id
                    join a in _context.Auditoriums.AsNoTracking() on s.AuditoriumId equals a.Id
                    select Schedule.CreateOperation(
                        s.Id, s.CurriculumId, s.TeacherId, s.AuditoriumId,
                        s.Date, // здесь дата из БД (UTC)
                        s.StartTime, s.EndTime, s.Type,
                        d.Name + " (" + g.Name + ")", t.LastName + " " + t.FirstName, a.Number);

        return query.ToList().Select(s =>
        {
            // ИСПРАВЛЕНИЕ: конвертируем дату обратно в локальное время для отображения
            s.Date = s.Date.ToLocalTime();
            return s;
        });
    }

    public void CreateSchedule(Schedule schedule)
    {
        Log.Information("Создание занятия: {@Schedule}", schedule);
        _context.Schedules.Add(schedule);
        _context.SaveChanges();
    }
}