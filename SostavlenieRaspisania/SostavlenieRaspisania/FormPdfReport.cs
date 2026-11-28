using ProjectSchedule.Reports.Builders;
using ProjectSchedule.Repositories;
using Serilog;
using System;
using System.Linq;
using System.Windows.Forms;

namespace ProjectSchedule.Forms;

public partial class FormPdfReport : Form
{
    private readonly IScheduleRepository _scheduleRepo;

    public FormPdfReport(IScheduleRepository scheduleRepo)
    {
        InitializeComponent();
        _scheduleRepo = scheduleRepo;
        StartPosition = FormStartPosition.CenterParent;
        dateTimePickerReportDate.Value = DateTime.Now;
    }

    private void ButtonGenerate_Click(object sender, EventArgs e)
    {
        try
        {
            using SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "PDF Document|*.pdf";
            sfd.FileName = $"Диаграмма_занятий_{dateTimePickerReportDate.Value:yyyy-MM-dd}.pdf";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                Log.Information("Формирование PDF-отчета за дату: {Date}", dateTimePickerReportDate.Value.ToShortDateString());

                var targetDate = dateTimePickerReportDate.Value.Date;

                var allSchedules = _scheduleRepo.ReadSchedules().ToList();

                var builder = new PdfBuilder();

                builder.AddTeacherWorkloadChart(allSchedules, targetDate);

                builder.Save(sfd.FileName);

                Log.Information("PDF-отчет успешно сохранен в {FilePath}", sfd.FileName);
                MessageBox.Show("PDF отчет успешно сформирован!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Ошибка при формировании PDF-отчета");
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ButtonCancel_Click(object sender, EventArgs e) => Close();
}