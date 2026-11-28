using ProjectSchedule.Repositories;
using Unity;

namespace ProjectSchedule.Forms;

public partial class FormCurriculums : Form
{
    private readonly IUnityContainer _container;
    private readonly ICurriculumRepository _repository;

    public FormCurriculums(IUnityContainer container, ICurriculumRepository repository)
    {
        InitializeComponent();
        _container = container ?? throw new ArgumentNullException(nameof(container));
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        StartPosition = FormStartPosition.CenterParent;
    }

    private void FormCurriculums_Load(object sender, EventArgs e) => LoadList();

    private void ButtonAdd_Click(object sender, EventArgs e)
    {
        try
        {
            _container.Resolve<FormCurriculum>().ShowDialog();
            LoadList();
        }
        catch (Exception ex)
        {
            // Показываем полную цепочку ошибок
            MessageBox.Show(ex.ToString(), "Полная ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadList()
    {
        try
        {
            dataGridViewData.DataSource = _repository.ReadCurriculums();
            if (dataGridViewData.Columns["Id"] != null) dataGridViewData.Columns["Id"].Visible = false;
            if (dataGridViewData.Columns["DisciplineId"] != null) dataGridViewData.Columns["DisciplineId"].Visible = false;
            if (dataGridViewData.Columns["GroupId"] != null) dataGridViewData.Columns["GroupId"].Visible = false;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "Ошибка загрузки", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}