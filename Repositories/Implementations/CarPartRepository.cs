using System;
using System.Collections.Generic;
using System.Linq;
using AutoService.Data;
using AutoService.Models;
using AutoService.Repositories.Interfaces;
using Serilog;

namespace AutoService.Repositories.Implementations
{
    public class CarPartRepository : ICarPartRepository
    {
        private readonly DataContext _context;
        private readonly ILogger _logger;

        public CarPartRepository(DataContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public List<CarPart> GetAll()
        {
            _logger.Information("Запрос списка всех запчастей");
            return _context.CarParts.OrderBy(p => p.Id).ToList();
        }

        public CarPart GetById(int id)
        {
            _logger.Information("Поиск запчасти по Id={Id}", id);
            return _context.CarParts.FirstOrDefault(p => p.Id == id)!;
        }

        public void Add(CarPart carPart)
        {
            try
            {
                _logger.Information("Добавление запчасти: {Name} ({Article}), остаток={Stock}", carPart.Name, carPart.Article, carPart.StockQuantity);
                _context.CarParts.Add(carPart);
                _context.SaveChanges();
                _logger.Information("Запчасть успешно добавлена с Id={Id}", carPart.Id);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Ошибка при добавлении запчасти {Name}", carPart.Name);
                throw;
            }
        }

        public void Update(CarPart carPart)
        {
            try
            {
                _logger.Information("Обновление запчасти Id={Id}", carPart.Id);
                var existing = _context.CarParts.Find(carPart.Id);
                if (existing != null)
                {
                    _context.Entry(existing).CurrentValues.SetValues(carPart);
                    _context.SaveChanges();
                    _logger.Information("Запчасть Id={Id} успешно обновлена", carPart.Id);
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Ошибка при обновлении запчасти Id={Id}", carPart.Id);
                throw;
            }
        }

        public void Delete(int id)
        {
            try
            {
                _logger.Information("Удаление запчасти Id={Id}", id);
                var carPart = _context.CarParts.Find(id);
                if (carPart != null)
                {
                    _context.CarParts.Remove(carPart);
                    _context.SaveChanges();
                    _logger.Information("Запчасть Id={Id} успешно удалена", id);
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Ошибка при удалении запчасти Id={Id}", id);
                throw;
            }
        }
    }
}
