using ProjectSchedule.Entities;
using ProjectSchedule.Repositories;
using System.ComponentModel;

namespace ProjectSchedule.Forms;

public partial class FormStudentGroup : Form
{
    private readonly IStudentGroupRepository _repository;
    private int? _id;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Id
    {
        set
        {
            var group = _repository.ReadStudentGroupById(value);
            textBoxName.Text = group.Name;
            numericUpDownSize.Value = group.Size;
            _id = value;
        }
    }

    public FormStudentGroup(IStudentGroupRepository repository)
    {
        InitializeComponent();
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        StartPosition = FormStartPosition.CenterParent;
    }

    private void ButtonSave_Click(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(textBoxName.Text))
                throw new Exception("Имеются незаполненные поля");

            var group = StudentGroup.CreateEntity(_id ?? 0, textBoxName.Text, Convert.ToInt32(numericUpDownSize.Value));

            if (_id.HasValue) _repository.UpdateStudentGroup(group);
            else _repository.CreateStudentGroup(group);

            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ButtonCancel_Click(object sender, EventArgs e) => Close();
}