using System;
using System.Collections.Generic;
using System.Linq;
using AutoService.Reports.Builders;
using AutoService.Repositories.Interfaces;
using Serilog;

namespace AutoService.Reports
{
    public class OperationsExcelReport
    {
        private readonly IAppointmentRepository _appointmentRepository;
        private readonly IPerformedWorkRepository _performedWorkRepository;
        private readonly IUsedPartRepository _usedPartRepository;
        private readonly ICarRepository _carRepository;
        private readonly IMechanicRepository _mechanicRepository;
        private readonly IWorkTypeRepository _workTypeRepository;
        private readonly ICarPartRepository _carPartRepository;
        private readonly ILogger _logger;

        public OperationsExcelReport(
            IAppointmentRepository appointmentRepository,
            IPerformedWorkRepository performedWorkRepository,
            IUsedPartRepository usedPartRepository,
            ICarRepository carRepository,
            IMechanicRepository mechanicRepository,
            IWorkTypeRepository workTypeRepository,
            ICarPartRepository carPartRepository,
            ILogger logger)
        {
            _appointmentRepository = appointmentRepository;
            _performedWorkRepository = performedWorkRepository;
            _usedPartRepository = usedPartRepository;
            _carRepository = carRepository;
            _mechanicRepository = mechanicRepository;
            _workTypeRepository = workTypeRepository;
            _carPartRepository = carPartRepository;
            _logger = logger;
        }

        public void Generate(string filePath, DateTime dateFrom, DateTime dateTo, int? mechanicId = null)
        {
            try
            {
                DateTime start = dateFrom.Date;
                DateTime end = dateTo.Date.AddDays(1).AddTicks(-1);

                _logger.Information(
                    "Формирование детализированного Excel-отчета за период с {From:dd.MM.yyyy} по {To:dd.MM.yyyy}, MechanicId={MechId}",
                    start, end, mechanicId);

                if (start > end)
                {
                    throw new ArgumentException("Дата начала периода не может быть больше даты окончания.");
                }

                var cars = _carRepository.GetAll();
                var mechanics = _mechanicRepository.GetAll();
                var workTypes = _workTypeRepository.GetAll();
                var carParts = _carPartRepository.GetAll();
                var allWorks = _performedWorkRepository.GetAll();
                var allUsedParts = _usedPartRepository.GetAll();

                var appointmentsQuery = _appointmentRepository.GetAll()
                    .Where(a => a.AppointmentDate >= start && a.AppointmentDate <= end);

                if (mechanicId.HasValue)
                {
                    appointmentsQuery = appointmentsQuery.Where(a => a.MechanicId == mechanicId.Value);
                }

                var appointments = appointmentsQuery
                    .Select(a => new
                    {
                        Appointment = a,
                        Mechanic = mechanics.FirstOrDefault(m => m.Id == a.MechanicId),
                        Car = cars.FirstOrDefault(c => c.Id == a.CarId)
                    })
                    .OrderBy(x => x.Mechanic != null ? $"{x.Mechanic.Surname} {x.Mechanic.Name}" : "ЯЯЯ")
                    .ThenBy(x => x.Appointment.AppointmentDate)
                    .ToList();

                string mechanicFilterText = "Все механики";
                if (mechanicId.HasValue)
                {
                    var selectedMech = mechanics.FirstOrDefault(m => m.Id == mechanicId.Value);
                    if (selectedMech != null)
                    {
                        mechanicFilterText = $"{selectedMech.Surname} {selectedMech.Name}";
                    }
                }

                var rows = new List<string[]>();

                // Вспомогательные коллекции для точного подсчета уникальных сущностей в блоке Итого
                var appointmentIds = appointments.Select(x => x.Appointment.Id).ToHashSet();
                var filteredWorks = allWorks.Where(w => appointmentIds.Contains(w.AppointmentId)).ToList();
                var filteredParts = allUsedParts.Where(p => appointmentIds.Contains(p.AppointmentId)).ToList();

                foreach (var entry in appointments)
                {
                    var app = entry.Appointment;
                    string mechName = entry.Mechanic != null
                        ? $"{entry.Mechanic.Surname} {entry.Mechanic.Name}"
                        : "Механик удален";
                    string carName = entry.Car != null
                        ? $"{entry.Car.Brand} {entry.Car.Model} ({entry.Car.CarNumbers})"
                        : "Авто удалено";

                    var appWorks = filteredWorks.Where(w => w.AppointmentId == app.Id).ToList();
                    var appParts = filteredParts.Where(p => p.AppointmentId == app.Id).ToList();

                    int maxCount = Math.Max(1, Math.Max(appWorks.Count, appParts.Count));

                    for (int i = 0; i < maxCount; i++)
                    {
                        string workName = "-";
                        string workHours = "0";
                        string workPrice = "0";

                        if (i < appWorks.Count)
                        {
                            var w = appWorks[i];
                            var wt = workTypes.FirstOrDefault(x => x.Id == w.WorkTypeId);
                            workName = wt != null ? wt.Name : $"Вид работы #{w.WorkTypeId}";
                            workHours = w.ActualHours.ToString("G29");
                            workPrice = w.TotalPrice.ToString("G29");
                        }

                        string partName = "-";
                        string partQty = "0";

                        if (i < appParts.Count)
                        {
                            var p = appParts[i];
                            var cp = carParts.FirstOrDefault(x => x.Id == p.CarPartId);
                            partName = cp != null ? $"{cp.Name} ({cp.Article})" : $"Запчасть #{p.CarPartId}";
                            partQty = p.Quantity.ToString();
                        }

                        rows.Add(new[]
                        {
                            app.Id.ToString(),
                            app.AppointmentDate.ToString("dd.MM.yyyy HH:mm"),
                            mechName,
                            carName,
                            workName,
                            workHours,
                            workPrice,
                            partName,
                            partQty
                        });
                    }
                }

                string[] headers =
                {
                    "ID записи",
                    "Дата и время",
                    "Механик",
                    "Автомобиль",
                    "Наименование работы",
                    "Часы работы",
                    "Сумма (руб.)",
                    "Запчасти",
                    "Количество запчастей"
                };

                string[] totalHeaders =
                {
                    "Итого",
                    "Количество записей",
                    "Механики",
                    "Автомобили",
                    "Виды работ",
                    "Часы работы за указанный период",
                    "Общая сумма (руб.)",
                    "Виды запчастей",
                    "Общее количество использованных запчастей"
                };

                // Подсчет всех итоговых показателей через LINQ
                int uniqueAppointmentsCount = appointments.Count;
                int uniqueMechanicsCount = appointments.Select(x => x.Appointment.MechanicId).Distinct().Count();
                int uniqueCarsCount = appointments.Select(x => x.Appointment.CarId).Distinct().Count();
                int uniqueWorkTypesCount = filteredWorks.Select(w => w.WorkTypeId).Distinct().Count();
                decimal totalHours = filteredWorks.Sum(w => w.ActualHours);
                decimal totalWorksRevenue = filteredWorks.Sum(w => w.TotalPrice);
                int uniquePartTypesCount = filteredParts.Select(p => p.CarPartId).Distinct().Count();
                int totalPartsQuantity = filteredParts.Sum(p => p.Quantity);

                string[] totalValues =
                {
                    "",
                    uniqueAppointmentsCount.ToString(),
                    uniqueMechanicsCount.ToString(),
                    uniqueCarsCount.ToString(),
                    uniqueWorkTypesCount.ToString(),
                    totalHours.ToString("G29"),
                    totalWorksRevenue.ToString("G29"),
                    uniquePartTypesCount.ToString(),
                    totalPartsQuantity.ToString()
                };

                var builder = new ExcelBuilder();
                builder
                    .AddTitle("Детализированный отчет по операциям автосервиса")
                    .AddText($"Период: с {start:dd.MM.yyyy} по {end:dd.MM.yyyy} | Механик: {mechanicFilterText}")
                    .AddTable(headers, rows)
                    .AddSpacer()
                    .AddTotalRow(totalHeaders)
                    .AddTotalRow(totalValues)
                    .Save(filePath);

                _logger.Information(
                    "Детализированный Excel-отчет успешно сформирован. Строк в таблице: {Count}, файл: {Path}",
                    rows.Count, filePath);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Ошибка при формировании детализированного Excel-отчета");
                throw;
            }
        }
    }
}
