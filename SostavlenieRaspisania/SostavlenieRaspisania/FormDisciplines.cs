using ProjectSchedule.Entities;
using ProjectSchedule.Repositories;
using Unity;

namespace ProjectSchedule.Forms;

public partial class FormDisciplines : Form
{
    private readonly IUnityContainer _container;
    private readonly IDisciplineRepository _repository;

    public FormDisciplines(IUnityContainer container, IDisciplineRepository repository)
    {
        InitializeComponent();
        _container = container ?? throw new ArgumentNullException(nameof(container));
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        StartPosition = FormStartPosition.CenterParent;
    }

    private void FormDisciplines_Load(object sender, EventArgs e) => LoadList();

    private void ButtonAdd_Click(object sender, EventArgs e)
    {
        _container.Resolve<FormDiscipline>().ShowDialog();
        LoadList();
    }

    private void ButtonUpd_Click(object sender, EventArgs e)
    {
        if (!TryGetId(out var id)) return;
        var form = _container.Resolve<FormDiscipline>();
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
            _repository.DeleteDiscipline(id);
            LoadList();
        }
        catch (Exception ex)
        {
            string errorMsg = ex.InnerException?.Message ?? ex.Message;

            if (errorMsg.Contains("23001") || errorMsg.Contains("23503") || errorMsg.Contains("foreign key constraint"))
            {
                MessageBox.Show("Невозможно удалить запись, так как она используется в учебном плане.",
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
            dataGridViewData.DataSource = _repository.ReadDisciplines();
            if (dataGridViewData.Columns.Contains("Id"))
                dataGridViewData.Columns["Id"].Visible = false;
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

        if (dataGridViewData.SelectedRows[0].DataBoundItem is Discipline discipline)
        {
            id = discipline.Id;
            return true;
        }
        return false;
    }
}