using ProjectSchedule.Entities;
using ProjectSchedule.Repositories;
using System.ComponentModel;

namespace ProjectSchedule.Forms;

public partial class FormTeacher : Form
{
    private readonly ITeacherRepository _repository;
    private int? _id;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Id
    {
        set
        {
            var teacher = _repository.ReadTeacherById(value);
            textBoxFirstName.Text = teacher.FirstName;
            textBoxLastName.Text = teacher.LastName;
            _id = value;
        }
    }

    public FormTeacher(ITeacherRepository repository)
    {
        InitializeComponent();
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        StartPosition = FormStartPosition.CenterParent;
    }

    private void ButtonSave_Click(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(textBoxFirstName.Text) || string.IsNullOrWhiteSpace(textBoxLastName.Text))
                throw new Exception("Имеются незаполненные поля");

            var teacher = Teacher.CreateEntity(_id ?? 0, textBoxFirstName.Text, textBoxLastName.Text);

            if (_id.HasValue) _repository.UpdateTeacher(teacher);
            else _repository.CreateTeacher(teacher);

            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ButtonCancel_Click(object sender, EventArgs e) => Close();
}