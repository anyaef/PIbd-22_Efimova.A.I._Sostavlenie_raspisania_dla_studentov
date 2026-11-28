using ProjectSchedule.Entities;
using ProjectSchedule.Repositories;
using Unity;

namespace ProjectSchedule.Forms;

public partial class FormTeachers : Form
{
    private readonly IUnityContainer _container;
    private readonly ITeacherRepository _repository;

    public FormTeachers(IUnityContainer container, ITeacherRepository repository)
    {
        InitializeComponent();
        _container = container ?? throw new ArgumentNullException(nameof(container));
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        StartPosition = FormStartPosition.CenterParent;
    }

    private void FormTeachers_Load(object sender, EventArgs e) => LoadList();

    private void ButtonAdd_Click(object sender, EventArgs e)
    {
        _container.Resolve<FormTeacher>().ShowDialog();
        LoadList();
    }

    private void ButtonUpd_Click(object sender, EventArgs e)
    {
        if (!TryGetId(out var id)) return;
        var form = _container.Resolve<FormTeacher>();
        form.Id = id;
        form.ShowDialog();
        LoadList();
    }

    private void ButtonDel_Click(object sender, EventArgs e)
    {
        if (!TryGetId(out var id)) return;
        if (MessageBox.Show("Удалить запись?", "Удаление", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

        try
        {
            _repository.DeleteTeacher(id);
            LoadList();
        }
        catch (Exception ex)
        {
            string errorMsg = ex.InnerException?.Message ?? ex.Message;

            if (errorMsg.Contains("23001") || errorMsg.Contains("23503") || errorMsg.Contains("foreign key constraint"))
            {
                MessageBox.Show("Невозможно удалить запись, так как она используется в расписании.",
                                "Ошибка удаления", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show(errorMsg, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void LoadList()
    {
        try
        {
            dataGridViewData.DataSource = _repository.ReadTeachers();
            if (dataGridViewData.Columns.Contains("Id"))
                dataGridViewData.Columns["Id"].Visible = false;
            if (dataGridViewData.Columns.Contains("FullName"))
                dataGridViewData.Columns["FullName"].Visible = false;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "Ошибка загрузки", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private bool TryGetId(out int id)
    {
        id = 0;
        if (dataGridViewData.SelectedRows.Count < 1)
        {
            MessageBox.Show("Нет выбранной записи", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }

        if (dataGridViewData.SelectedRows[0].DataBoundItem is Teacher teacher)
        {
            id = teacher.Id;
            return true;
        }
        return false;
    }
}