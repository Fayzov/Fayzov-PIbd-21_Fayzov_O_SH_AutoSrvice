using System;
using System.Collections.Generic;
using System.Linq;
using AutoService.Data;
using AutoService.Models;
using AutoService.Repositories.Interfaces;
using Serilog;

namespace AutoService.Repositories.Implementations
{
    public class CarRepository : ICarRepository
    {
        private readonly DataContext _context;
        private readonly ILogger _logger;

        public CarRepository(DataContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public List<Car> GetAll()
        {
            _logger.Information("Запрос списка всех автомобилей");
            return _context.Cars.OrderBy(c => c.Id).ToList();
        }

        public Car GetById(int id)
        {
            _logger.Information("Поиск автомобиля по Id={Id}", id);
            return _context.Cars.FirstOrDefault(c => c.Id == id)!;
        }

        public void Add(Car car)
        {
            try
            {
                _logger.Information("Добавление автомобиля: {Brand} {Model} ({Numbers}), ClientId={ClientId}", car.Brand, car.Model, car.CarNumbers, car.ClientId);
                _context.Cars.Add(car);
                _context.SaveChanges();
                _logger.Information("Автомобиль успешно добавлен с Id={Id}", car.Id);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Ошибка при добавлении автомобиля {Brand} {Model}", car.Brand, car.Model);
                throw;
            }
        }

        public void Update(Car car)
        {
            try
            {
                _logger.Information("Обновление автомобиля Id={Id}", car.Id);
                var existing = _context.Cars.Find(car.Id);
                if (existing != null)
                {
                    _context.Entry(existing).CurrentValues.SetValues(car);
                    _context.SaveChanges();
                    _logger.Information("Автомобиль Id={Id} успешно обновлен", car.Id);
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Ошибка при обновлении автомобиля Id={Id}", car.Id);
                throw;
            }
        }

        public void Delete(int id)
        {
            try
            {
                _logger.Information("Удаление автомобиля Id={Id}", id);
                var car = _context.Cars.Find(id);
                if (car != null)
                {
                    _context.Cars.Remove(car);
                    _context.SaveChanges();
                    _logger.Information("Автомобиль Id={Id} успешно удален", id);
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Ошибка при удалении автомобиля Id={Id}", id);
                throw;
            }
        }
    }
}
