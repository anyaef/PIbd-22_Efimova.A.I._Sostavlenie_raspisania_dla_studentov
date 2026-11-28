using ProjectSchedule.Repositories;
using Unity;

namespace ProjectSchedule.Forms;

public partial class FormSchedules : Form
{
    private readonly IUnityContainer _container;
    private readonly IScheduleRepository _repository;

    public FormSchedules(IUnityContainer container, IScheduleRepository repository)
    {
        InitializeComponent();
        _container = container ?? throw new ArgumentNullException(nameof(container));
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        StartPosition = FormStartPosition.CenterParent;
    }

    private void FormSchedules_Load(object sender, EventArgs e) => LoadList();

    private void ButtonAdd_Click(object sender, EventArgs e)
    {
        _container.Resolve<FormSchedule>().ShowDialog();
        LoadList();
    }

    private void LoadList()
    {
        try
        {
            dataGridViewData.DataSource = _repository.ReadSchedules();
            if (dataGridViewData.Columns["Id"] != null) dataGridViewData.Columns["Id"].Visible = false;
            if (dataGridViewData.Columns["CurriculumId"] != null) dataGridViewData.Columns["CurriculumId"].Visible = false;
            if (dataGridViewData.Columns["TeacherId"] != null) dataGridViewData.Columns["TeacherId"].Visible = false;
            if (dataGridViewData.Columns["AuditoriumId"] != null) dataGridViewData.Columns["AuditoriumId"].Visible = false;
            if (dataGridViewData.Columns["Date"] != null) dataGridViewData.Columns["Date"].DefaultCellStyle.Format = "dd.MM.yyyy";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "Ошибка загрузки", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}