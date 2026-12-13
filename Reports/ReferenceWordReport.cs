using System;
using System.Collections.Generic;
using System.Linq;
using AutoService.Reports.Builders;
using AutoService.Repositories.Interfaces;
using Serilog;

namespace AutoService.Reports
{
    public class ReferenceWordReport
    {
        private readonly IClientRepository _clientRepository;
        private readonly ICarRepository _carRepository;
        private readonly IMechanicRepository _mechanicRepository;
        private readonly IWorkTypeRepository _workTypeRepository;
        private readonly ICarPartRepository _carPartRepository;
        private readonly ILogger _logger;

        public ReferenceWordReport(
            IClientRepository clientRepository,
            ICarRepository carRepository,
            IMechanicRepository mechanicRepository,
            IWorkTypeRepository workTypeRepository,
            ICarPartRepository carPartRepository,
            ILogger logger)
        {
            _clientRepository = clientRepository;
            _carRepository = carRepository;
            _mechanicRepository = mechanicRepository;
            _workTypeRepository = workTypeRepository;
            _carPartRepository = carPartRepository;
            _logger = logger;
        }

        public void Generate(
            string filePath,
            bool includeClients,
            bool includeCars,
            bool includeMechanics,
            bool includeWorkTypes,
            bool includeCarParts)
        {
            try
            {
                _logger.Information(
                    "Формирование Word-отчета по справочникам. Путь: {Path}, Клиенты={C}, Авто={Cars}, Механики={M}, Виды работ={W}, Запчасти={P}",
                    filePath, includeClients, includeCars, includeMechanics, includeWorkTypes, includeCarParts);

                if (!includeClients && !includeCars && !includeMechanics && !includeWorkTypes && !includeCarParts)
                {
                    throw new ArgumentException("Выберите хотя бы один справочник для выгрузки.");
                }

                var builder = new WordBuilder();
                builder.AddTitle("Отчет по справочникам автосервиса");
                builder.AddParagraph($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}");

                if (includeClients)
                {
                    builder.AddTitle("Справочник: Клиенты");
                    var rows = new List<string[]>
                    {
                        new[] { "ID", "Фамилия", "Имя", "Телефон" }
                    };
                    rows.AddRange(_clientRepository.GetAll().Select(c => new[]
                    {
                        c.Id.ToString(),
                        c.Surname,
                        c.Name,
                        c.Phone
                    }));
                    builder.AddTable(rows, new[] { 1000, 2800, 2500, 2700 });
                }

                if (includeCars)
                {
                    builder.AddTitle("Справочник: Автомобили");
                    var clients = _clientRepository.GetAll();
                    var rows = new List<string[]>
                    {
                        new[] { "ID", "Владелец", "Марка", "Модель", "Госномер" }
                    };
                    rows.AddRange(_carRepository.GetAll().Select(car =>
                    {
                        var owner = clients.FirstOrDefault(cl => cl.Id == car.ClientId);
                        string ownerName = owner != null ? $"{owner.Surname} {owner.Name}" : "Не указан";
                        return new[]
                        {
                            car.Id.ToString(),
                            ownerName,
                            car.Brand,
                            car.Model,
                            car.CarNumbers
                        };
                    }));
                    builder.AddTable(rows, new[] { 800, 2500, 2000, 2000, 1700 });
                }

                if (includeMechanics)
                {
                    builder.AddTitle("Справочник: Механики");
                    var rows = new List<string[]>
                    {
                        new[] { "ID", "Фамилия", "Имя", "Квалификация", "Стаж (лет)" }
                    };
                    rows.AddRange(_mechanicRepository.GetAll().Select(m => new[]
                    {
                        m.Id.ToString(),
                        m.Surname,
                        m.Name,
                        m.QualificationDisplay,
                        m.ExperienceYear.ToString()
                    }));
                    builder.AddTable(rows, new[] { 800, 2300, 2000, 2400, 1500 });
                }

                if (includeWorkTypes)
                {
                    builder.AddTitle("Справочник: Виды работ");
                    var rows = new List<string[]>
                    {
                        new[] { "ID", "Название", "Нормо-часы", "Стоимость", "Категории" }
                    };
                    rows.AddRange(_workTypeRepository.GetAll().Select(w => new[]
                    {
                        w.Id.ToString(),
                        w.Name,
                        w.Hours.ToString("F2"),
                        w.Price.ToString("F2"),
                        w.CategoriesDisplay
                    }));
                    builder.AddTable(rows, new[] { 700, 2400, 1300, 1500, 3100 });
                }

                if (includeCarParts)
                {
                    builder.AddTitle("Справочник: Запчасти");
                    var rows = new List<string[]>
                    {
                        new[] { "ID", "Название", "Артикул", "Цена", "Остаток" }
                    };
                    rows.AddRange(_carPartRepository.GetAll().Select(p => new[]
                    {
                        p.Id.ToString(),
                        p.Name,
                        p.Article,
                        p.Price.ToString("F2"),
                        p.StockQuantity.ToString()
                    }));
                    builder.AddTable(rows, new[] { 800, 3000, 2000, 1600, 1600 });
                }

                builder.Save(filePath);
                _logger.Information("Word-отчет успешно сформирован и сохранен в {Path}", filePath);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Ошибка при формировании Word-отчета по справочникам");
                throw;
            }
        }
    }
}
