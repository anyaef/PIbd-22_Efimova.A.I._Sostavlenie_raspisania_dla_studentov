using ProjectSchedule.Reports.Builders;
using ProjectSchedule.Repositories;
using Serilog;
using System;
using System.Linq;
using System.Windows.Forms;

namespace ProjectSchedule.Forms;

public partial class FormExcelReport : Form
{
    private readonly IScheduleRepository _scheduleRepo;

    public FormExcelReport(IScheduleRepository scheduleRepo)
    {
        InitializeComponent();
        _scheduleRepo = scheduleRepo;
        StartPosition = FormStartPosition.CenterParent;

        // Устанавливаем диапазон по умолчанию (последний месяц)
        dateTimePickerFrom.Value = DateTime.Now.AddMonths(-1);
        dateTimePickerTo.Value = DateTime.Now;
    }

    private void ButtonGenerate_Click(object sender, EventArgs e)
    {
        try
        {
            if (dateTimePickerFrom.Value > dateTimePickerTo.Value)
                throw new Exception("Дата начала не может быть больше даты окончания.");

            using SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel Document|*.xlsx";
            sfd.FileName = "Расписание.xlsx";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                Log.Information("Формирование Excel-отчета. Период: {From} - {To}", dateTimePickerFrom.Value, dateTimePickerTo.Value);

                // Берем границы периода в локальном времени
                var fromDate = dateTimePickerFrom.Value.Date;
                var toDate = dateTimePickerTo.Value.Date.AddDays(1).AddTicks(-1);

                // Используем LINQ для фильтрации (.Where) и сортировки (.OrderBy)
                var data = _scheduleRepo.ReadSchedules()
                    .Where(s => s.Date >= fromDate && s.Date <= toDate)
                    .OrderBy(s => s.Date)
                    .ThenBy(s => s.StartTime)
                    .ToList();

                if (!data.Any())
                    throw new Exception("За выбранный период данных нет.");

                var builder = new ExcelBuilder();
                builder.AddTitle("Отчет по расписанию");
                builder.AddText($"Период: {dateTimePickerFrom.Value:dd.MM.yyyy} - {dateTimePickerTo.Value:dd.MM.yyyy}");
                builder.AddText($"Всего занятий за период: {data.Count}");
                builder.AddText("");

                // СЧИТАЕМ СУММУ (в данном случае общее количество занятий)
                // В будущем здесь можно суммировать, например, часы или количество студентов
                var totalCount = data.Count;

                // Формируем массив для строки "Итого".
                // Колонки: Дата, Начало, Окончание, Дисциплина, Преподаватель, Аудитория.
                // Ставим totalCount в колонку "Начало" (второй индекс), остальные оставляем пустыми.
                var totalValues = new object[]
                {
                    "",         // Дата
                    totalCount, // Начало (выводим итоговое число сюда)
                    "",         // Окончание
                    "",         // Дисциплина / Группа
                    "",         // Преподаватель
                    ""          // Аудитория
                };

                builder.AddTable(data,
                    new[] { "Дата", "Начало", "Окончание", "Дисциплина / Группа", "Преподаватель", "Аудитория" },
                    new[] { "Date", "StartTime", "EndTime", "CurriculumName", "TeacherName", "AuditoriumName" },
                    "Итого:",
                    totalValues);

                builder.Save(sfd.FileName);

                Log.Information("Excel-отчет успешно сохранен в {FilePath}", sfd.FileName);
                MessageBox.Show("Отчет успешно сформирован!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Ошибка при формировании Excel-отчета");
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ButtonCancel_Click(object sender, EventArgs e) => Close();
}