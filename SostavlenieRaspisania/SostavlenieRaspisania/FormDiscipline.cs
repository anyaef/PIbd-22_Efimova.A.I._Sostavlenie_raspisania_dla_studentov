using ProjectSchedule.Entities;
using ProjectSchedule.Entities.Enums;
using ProjectSchedule.Repositories;
using System.ComponentModel;

namespace ProjectSchedule.Forms;

public partial class FormDiscipline : Form
{
    private readonly IDisciplineRepository _repository;
    private int? _id;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Id
    {
        set
        {
            var discipline = _repository.ReadDisciplineById(value);
            textBoxName.Text = discipline.Name;
            numericUpDownCourse.Value = discipline.Course;

            for (int i = 0; i < checkedListBoxType.Items.Count; i++)
            {
                var item = (LessonType)checkedListBoxType.Items[i];
                if ((item & discipline.LessonType) != 0 && item != LessonType.None)
                    checkedListBoxType.SetItemChecked(i, true);
            }
            _id = value;
        }
    }

    public FormDiscipline(IDisciplineRepository repository)
    {
        InitializeComponent();
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));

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
            if (string.IsNullOrWhiteSpace(textBoxName.Text))
                throw new Exception("Имеются незаполненные поля");

            LessonType selectedTypes = LessonType.None;
            foreach (var item in checkedListBoxType.CheckedItems)
                selectedTypes |= (LessonType)item;

            var discipline = Discipline.CreateEntity(
                _id ?? 0, textBoxName.Text, Convert.ToInt32(numericUpDownCourse.Value), selectedTypes);

            if (_id.HasValue) _repository.UpdateDiscipline(discipline);
            else _repository.CreateDiscipline(discipline);

            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ButtonCancel_Click(object sender, EventArgs e) => Close();
}