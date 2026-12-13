using System;
using System.Windows.Forms;
using Microsoft.Extensions.Configuration;
using Serilog;
using Unity;

namespace AutoService
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(configuration)
                .CreateLogger();

            try
            {
                Log.Information("Запуск приложения AutoService");
                ApplicationConfiguration.Initialize();

                var container = ContainerConfig.Configure();
                var mainForm = container.Resolve<MainForm>();

                Application.Run(mainForm);
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Критическая ошибка при работе приложения");
                throw;
            }
            finally
            {
                Log.Information("Завершение работы приложения AutoService");
                Log.CloseAndFlush();
            }
        }
    }
}