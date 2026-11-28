using PdfSharp;
using ProjectSchedule.Data;
using ProjectSchedule.Forms;
using ProjectSchedule.Repositories;
using ProjectSchedule.Repositories.Implementations;
using Serilog;
using Unity;
using Unity.Lifetime;

namespace ProjectSchedule;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        PdfSharpLicense.SetAgplLicense();

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day)
            .CreateLogger();

        try
        {
            ApplicationConfiguration.Initialize();
            Log.Information("Запуск приложения");

            Application.Run(CreateContainer().Resolve<FormMain>());
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Приложение упало");
            MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "Критическая ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            Log.CloseAndFlush();
        }
    }

    private static IUnityContainer CreateContainer()
    {
        var container = new UnityContainer();

        container.RegisterType<DataContext>(new TransientLifetimeManager());

        container.RegisterType<IAuditoriumRepository, AuditoriumRepository>(new TransientLifetimeManager());
        container.RegisterType<IStudentGroupRepository, StudentGroupRepository>(new TransientLifetimeManager());
        container.RegisterType<ITeacherRepository, TeacherRepository>(new TransientLifetimeManager());
        container.RegisterType<IDisciplineRepository, DisciplineRepository>(new TransientLifetimeManager());

        container.RegisterType<ICurriculumRepository, CurriculumRepository>(new TransientLifetimeManager());
        container.RegisterType<IScheduleRepository, ScheduleRepository>(new TransientLifetimeManager());

        return container;
    }
}