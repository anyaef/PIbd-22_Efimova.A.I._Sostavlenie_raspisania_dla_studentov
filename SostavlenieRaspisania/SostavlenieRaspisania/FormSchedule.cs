using System;
using System.Linq;
using System.Windows.Forms;
using ProjectSchedule.Entities;
using ProjectSchedule.Entities.Enums;
using ProjectSchedule.Repositories;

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

        // Привязка учебных планов
        var curriculums = curriculumRepository.ReadCurriculums().ToList();
        if (curriculums.Any())
        {
            comboBoxCurriculum.DataSource = null; // Обязательный сброс
            comboBoxCurriculum.DisplayMember = "DisciplineName";
            comboBoxCurriculum.ValueMember = "Id";
            comboBoxCurriculum.DataSource = curriculums;
        }

        // Привязка преподавателей
        var teachers = teacherRepository.ReadTeachers().ToList();
        if (teachers.Any())
        {
            comboBoxTeacher.DataSource = null; // Обязательный сброс
            comboBoxTeacher.DisplayMember = "FullName";
            comboBoxTeacher.ValueMember = "Id";
            comboBoxTeacher.DataSource = teachers;
        }

        // Привязка аудиторий
        var auditoriums = auditoriumRepository.ReadAuditoriums().ToList();
        if (auditoriums.Any())
        {
            comboBoxAuditorium.DataSource = null; // Обязательный сброс
            comboBoxAuditorium.DisplayMember = "Number";
            comboBoxAuditorium.ValueMember = "Id";
            comboBoxAuditorium.DataSource = auditoriums;
        }

        // Заполнение типов занятий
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

            // Достаем объекты напрямую
            var selectedCurriculum = (Curriculum)comboBoxCurriculum.SelectedItem;
            var selectedTeacher = (Teacher)comboBoxTeacher.SelectedItem;
            var selectedAuditorium = (Auditorium)comboBoxAuditorium.SelectedItem;

            LessonType selectedType = LessonType.None;
            foreach (var item in checkedListBoxType.CheckedItems)
                selectedType |= (LessonType)item;

            var schedule = Schedule.CreateOperation(
                0,
                selectedCurriculum.Id, // Берем Id
                selectedTeacher.Id,
                selectedAuditorium.Id,
                dateTimePickerDate.Value.Date,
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