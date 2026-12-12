using System;
using System.Linq;
using AutoService.Reports.Builders;
using AutoService.Repositories.Interfaces;
using Serilog;

namespace AutoService.Reports
{
    public class RevenuePdfReport
    {
        private readonly IAppointmentRepository _appointmentRepository;
        private readonly IPerformedWorkRepository _performedWorkRepository;
        private readonly IWorkTypeRepository _workTypeRepository;
        private readonly ILogger _logger;

        public RevenuePdfReport(
            IAppointmentRepository appointmentRepository,
            IPerformedWorkRepository performedWorkRepository,
            IWorkTypeRepository workTypeRepository,
            ILogger logger)
        {
            _appointmentRepository = appointmentRepository;
            _performedWorkRepository = performedWorkRepository;
            _workTypeRepository = workTypeRepository;
            _logger = logger;
        }

        public void Generate(string filePath, DateTime targetDate)
        {
            try
            {
                DateTime dayStart = targetDate.Date;
                DateTime dayEnd = dayStart.AddDays(1).AddTicks(-1);

                _logger.Information("Формирование PDF-отчета с диаграммой на дату {Date:dd.MM.yyyy}", dayStart);

                var appointmentIdsOnDate = _appointmentRepository.GetAll()
                    .Where(a => a.AppointmentDate >= dayStart && a.AppointmentDate <= dayEnd)
                    .Select(a => a.Id)
                    .ToHashSet();

                var workTypes = _workTypeRepository.GetAll();

                var groupedRevenue = _performedWorkRepository.GetAll()
                    .Where(pw => appointmentIdsOnDate.Contains(pw.AppointmentId))
                    .GroupBy(pw => pw.WorkTypeId)
                    .Select(g =>
                    {
                        var wt = workTypes.FirstOrDefault(w => w.Id == g.Key);
                        string name = wt != null ? wt.Name : $"Работа #{g.Key}";
                        double sum = (double)g.Sum(x => x.TotalPrice);
                        return new { Name = name, Total = sum };
                    })
                    .Where(x => x.Total > 0)
                    .ToDictionary(x => x.Name, x => x.Total);

                double totalDayRevenue = groupedRevenue.Values.Sum();

                var builder = new PdfBuilder();
                builder
                    .AddTitle($"Отчет о выручке по видам работ на {dayStart:dd.MM.yyyy}")
                    .AddText($"Общая выручка за день: {totalDayRevenue:F2} руб.")
                    .AddPieChart("Распределение выручки по видам выполненных работ (руб.):", groupedRevenue)
                    .Save(filePath);

                _logger.Information("PDF-отчет успешно сформирован. Категорий на диаграмме: {Count}, файл: {Path}", groupedRevenue.Count, filePath);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Ошибка при формировании PDF-отчета с диаграммой");
                throw;
            }
        }
    }
}
