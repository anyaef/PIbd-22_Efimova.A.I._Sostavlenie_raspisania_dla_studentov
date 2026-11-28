using Unity;

namespace ProjectSchedule.Forms;

public partial class FormMain : Form
{
    private readonly IUnityContainer _container;

    public FormMain(IUnityContainer container)
    {
        InitializeComponent();
        _container = container ?? throw new ArgumentNullException(nameof(container));
        StartPosition = FormStartPosition.CenterScreen;
    }

    private void ShowForm<T>() where T : Form
    {
        try
        {
            _container.Resolve<T>().ShowDialog();
        }
        catch (Exception ex)
        {
            var realError = ex.InnerException?.InnerException?.Message
                         ?? ex.InnerException?.Message
                         ?? ex.Message;
            MessageBox.Show(realError, "Ошибка при загрузке", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void AuditoriumsMenuItem_Click(object sender, EventArgs e) => ShowForm<FormAuditoriums>();
    private void StudentGroupsMenuItem_Click(object sender, EventArgs e) => ShowForm<FormStudentGroups>();
    private void TeachersMenuItem_Click(object sender, EventArgs e) => ShowForm<FormTeachers>();
    private void DisciplinesMenuItem_Click(object sender, EventArgs e) => ShowForm<FormDisciplines>();
    private void CurriculumsMenuItem_Click(object sender, EventArgs e) => ShowForm<FormCurriculums>();
    private void SchedulesMenuItem_Click(object sender, EventArgs e) => ShowForm<FormSchedules>();

    private void ExcelReportMenuItem_Click(object sender, EventArgs e) => ShowForm<FormExcelReport>();
    private void WordReportMenuItem_Click(object sender, EventArgs e) => ShowForm<FormWordReport>();

    private void PdfReportMenuItem_Click(object sender, EventArgs e) => ShowForm<FormPdfReport>();
}