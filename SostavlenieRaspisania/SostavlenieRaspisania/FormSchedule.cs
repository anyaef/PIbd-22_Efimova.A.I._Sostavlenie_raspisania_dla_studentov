using ProjectSchedule.Entities;
using ProjectSchedule.Entities.Enums;
using ProjectSchedule.Repositories;
using System;
using System.Linq;
using System.Windows.Forms;

namespace ProjectSchedule.Forms;

public partial class FormSchedule : Form
{
    private readonly IScheduleRepository _repository;

    public FormSchedule(IScheduleRepository scheduleRepository,
        ICurriculumRepository curriculumRepository,
        ITeacherRepository teacherRepository,
        IAuditoriumRepository auditoriumRepository)
    {
        InitializeComponent();
        _repository = scheduleRepository ?? throw new ArgumentNullException(nameof(scheduleRepository));

        var curriculums = curriculumRepository.ReadCurriculums().ToList();
        if (curriculums.Any())
        {
            comboBoxCurriculum.DataSource = null;
            comboBoxCurriculum.DisplayMember = "DisciplineName";
            comboBoxCurriculum.ValueMember = "Id";
            comboBoxCurriculum.DataSource = curriculums;
        }

        var teachers = teacherRepository.ReadTeachers().ToList();
        if (teachers.Any())
        {
            comboBoxTeacher.DataSource = null;
            comboBoxTeacher.DisplayMember = "FullName";
            comboBoxTeacher.ValueMember = "Id";
            comboBoxTeacher.DataSource = teachers;
        }

        var auditoriums = auditoriumRepository.ReadAuditoriums().ToList();
        if (auditoriums.Any())
        {
            comboBoxAuditorium.DataSource = null;
            comboBoxAuditorium.DisplayMember = "Number";
            comboBoxAuditorium.ValueMember = "Id";
            comboBoxAuditorium.DataSource = auditoriums;
        }

        checkedListBoxType.Items.Clear();
        foreach (var type in Enum.GetValues(typeof(LessonType)))
        {
            if ((LessonType)type != LessonType.None)
                checkedListBoxType.Items.Add(type);
        }

        StartPosition = FormStartPosition.CenterParent;
    }

    private void ButtonSave_Click(object sender, EventArgs e)
    {
        try
        {
            if (comboBoxCurriculum.SelectedItem == null ||
                comboBoxTeacher.SelectedItem == null ||
                comboBoxAuditorium.SelectedItem == null ||
                checkedListBoxType.CheckedItems.Count == 0)
                throw new Exception("Имеются незаполненные поля");

            if (dateTimePickerEnd.Value.TimeOfDay <= dateTimePickerStart.Value.TimeOfDay)
                throw new Exception("Время окончания должно быть больше времени начала");

            var selectedCurriculum = (Curriculum)comboBoxCurriculum.SelectedItem;
            var selectedTeacher = (Teacher)comboBoxTeacher.SelectedItem;
            var selectedAuditorium = (Auditorium)comboBoxAuditorium.SelectedItem;

            LessonType selectedType = LessonType.None;
            foreach (var item in checkedListBoxType.CheckedItems)
                selectedType |= (LessonType)item;

            // ИСПРАВЛЕНИЕ: приводим дату к UTC перед сохранением
            var dateUtc = dateTimePickerDate.Value.Date.ToUniversalTime();

            var schedule = Schedule.CreateOperation(
                0,
                selectedCurriculum.Id,
                selectedTeacher.Id,
                selectedAuditorium.Id,
                dateUtc,
                dateTimePickerStart.Value.TimeOfDay,
                dateTimePickerEnd.Value.TimeOfDay,
                selectedType);

            _repository.CreateSchedule(schedule);
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ButtonCancel_Click(object sender, EventArgs e) => Close();
}