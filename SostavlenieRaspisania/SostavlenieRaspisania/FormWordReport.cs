using ProjectSchedule.Reports.Builders;
using ProjectSchedule.Repositories;
using Serilog;
using System;
using System.Linq;
using System.Windows.Forms;

namespace ProjectSchedule.Forms;

public partial class FormWordReport : Form
{
    private readonly IAuditoriumRepository _auditoriumRepo;
    private readonly IStudentGroupRepository _groupRepo;
    private readonly ITeacherRepository _teacherRepo;

    public FormWordReport(IAuditoriumRepository auditoriumRepo,
                          IStudentGroupRepository groupRepo,
                          ITeacherRepository teacherRepo)
    {
        InitializeComponent();
        _auditoriumRepo = auditoriumRepo;
        _groupRepo = groupRepo;
        _teacherRepo = teacherRepo;

        checkedListBoxEntities.Items.Add("Аудитории");
        checkedListBoxEntities.Items.Add("Группы");
        checkedListBoxEntities.Items.Add("Преподаватели");

        StartPosition = FormStartPosition.CenterParent;
    }

    private void ButtonGenerate_Click(object sender, EventArgs e)
    {
        try
        {
            if (checkedListBoxEntities.CheckedItems.Count == 0)
                throw new Exception("Выберите хотя бы одну сущность для отчета.");

            using SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Word Document|*.docx";
            sfd.FileName = "Справочники.docx";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                Log.Information("Формирование Word-отчета. Выбрано: {@Items}", checkedListBoxEntities.CheckedItems);

                var builder = new WordBuilder();
                builder.AddTitle("Выгрузка справочников");
                builder.AddText($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}");

                if (checkedListBoxEntities.CheckedItems.Contains("Аудитории"))
                {
                    builder.AddTitle("Аудитории");
                    // ИСПОЛЬЗОВАНИЕ LINQ .Where() для фильтрации
                    var data = _auditoriumRepo.ReadAuditoriums()
                        .Where(a => a.Capacity > 0)
                        .ToList();
                    builder.AddTable(data,
                        new[] { "Номер", "Вместимость", "Тип" },
                        new[] { "Number", "Capacity", "Type" });
                }

                if (checkedListBoxEntities.CheckedItems.Contains("Группы"))
                {
                    builder.AddTitle("Группы");
                    // ИСПОЛЬЗОВАНИЕ LINQ .Where() для фильтрации
                    var data = _groupRepo.ReadStudentGroups()
                        .Where(g => g.Size > 0)
                        .ToList();
                    builder.AddTable(data,
                        new[] { "Название", "Количество студентов" },
                        new[] { "Name", "Size" });
                }

                if (checkedListBoxEntities.CheckedItems.Contains("Преподаватели"))
                {
                    var data = _teacherRepo.ReadTeachers().ToList();
                    builder.AddGroupedTable(data, "LastName", "Преподаватели по фамилиям");
                }

                builder.Save(sfd.FileName);
                Log.Information("Word-отчет успешно сохранен в {FilePath}", sfd.FileName);
                MessageBox.Show("Отчет успешно сформирован!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Ошибка при формировании Word-отчета");
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ButtonCancel_Click(object sender, EventArgs e) => Close();
}