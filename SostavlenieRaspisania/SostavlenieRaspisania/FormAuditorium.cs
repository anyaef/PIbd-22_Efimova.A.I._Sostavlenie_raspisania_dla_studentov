using ProjectSchedule.Entities;
using ProjectSchedule.Entities.Enums;
using ProjectSchedule.Repositories;
using System.ComponentModel;

namespace ProjectSchedule.Forms;

public partial class FormAuditorium : Form
{
    private readonly IAuditoriumRepository _repository;
    private int? _id;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Id
    {
        set
        {
            var auditorium = _repository.ReadAuditoriumById(value);
            textBoxNumber.Text = auditorium.Number;
            numericUpDownCapacity.Value = auditorium.Capacity;
            comboBoxType.SelectedItem = auditorium.Type;
            _id = value;
        }
    }

    public FormAuditorium(IAuditoriumRepository repository)
    {
        InitializeComponent();
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        comboBoxType.DataSource = Enum.GetValues(typeof(AuditoriumType));
        StartPosition = FormStartPosition.CenterParent;
    }

    private void ButtonSave_Click(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(textBoxNumber.Text) || comboBoxType.SelectedIndex < 1)
                throw new Exception("Имеются незаполненные поля");

            var auditorium = Auditorium.CreateEntity(
                _id ?? 0, textBoxNumber.Text, Convert.ToInt32(numericUpDownCapacity.Value), (AuditoriumType)comboBoxType.SelectedItem);

            if (_id.HasValue) _repository.UpdateAuditorium(auditorium);
            else _repository.CreateAuditorium(auditorium);

            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ButtonCancel_Click(object sender, EventArgs e) => Close();
}