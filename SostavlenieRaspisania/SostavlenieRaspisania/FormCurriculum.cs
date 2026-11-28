using System;
using System.Linq;
using System.Windows.Forms;
using ProjectSchedule.Entities;
using ProjectSchedule.Repositories;

namespace ProjectSchedule.Forms;

public partial class FormCurriculum : Form
{
    private readonly ICurriculumRepository _repository;

    public FormCurriculum(ICurriculumRepository curriculumRepository,
        IDisciplineRepository disciplineRepository,
        IStudentGroupRepository studentGroupRepository)
    {
        InitializeComponent();
        _repository = curriculumRepository ?? throw new ArgumentNullException(nameof(curriculumRepository));

        // Привязка дисциплин
        var disciplines = disciplineRepository.ReadDisciplines().ToList();
        if (disciplines.Any())
        {
            comboBoxDiscipline.DataSource = null; // Обязательный сброс перед настройкой
            comboBoxDiscipline.DisplayMember = "Name";
            comboBoxDiscipline.ValueMember = "Id";
            comboBoxDiscipline.DataSource = disciplines;
        }

        // Привязка групп
        var groups = studentGroupRepository.ReadStudentGroups().ToList();
        if (groups.Any())
        {
            comboBoxGroup.DataSource = null; // Обязательный сброс
            comboBoxGroup.DisplayMember = "Name";
            comboBoxGroup.ValueMember = "Id";
            comboBoxGroup.DataSource = groups;
        }

        StartPosition = FormStartPosition.CenterParent;
    }

    private void ButtonSave_Click(object sender, EventArgs e)
    {
        try
        {
            if (comboBoxDiscipline.SelectedItem == null || comboBoxGroup.SelectedItem == null)
                throw new Exception("Имеются незаполненные поля");

            var selectedDiscipline = (Discipline)comboBoxDiscipline.SelectedItem;
            var selectedGroup = (StudentGroup)comboBoxGroup.SelectedItem;

            var curriculum = Curriculum.CreateOperation(
                0,
                selectedDiscipline.Id,
                selectedGroup.Id,
                Convert.ToInt32(numericUpDownLectureCount.Value),
                Convert.ToInt32(numericUpDownLabCount.Value));

            _repository.CreateCurriculum(curriculum);
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ButtonCancel_Click(object sender, EventArgs e) => Close();
}