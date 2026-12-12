using System;
using System.Collections.Generic;
using System.Linq;
using AutoService.Data;
using AutoService.Models;
using AutoService.Repositories.Interfaces;
using Serilog;

namespace AutoService.Repositories.Implementations
{
    public class MechanicRepository : IMechanicRepository
    {
        private readonly DataContext _context;
        private readonly ILogger _logger;

        public MechanicRepository(DataContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public List<Mechanic> GetAll()
        {
            _logger.Information("Запрос списка всех механиков");
            return _context.Mechanics.OrderBy(m => m.Id).ToList();
        }

        public Mechanic GetById(int id)
        {
            _logger.Information("Поиск механика по Id={Id}", id);
            return _context.Mechanics.FirstOrDefault(m => m.Id == id)!;
        }

        public void Add(Mechanic mechanic)
        {
            try
            {
                _logger.Information("Добавление механика: {Surname} {Name}, стаж={Exp}", mechanic.Surname, mechanic.Name, mechanic.ExperienceYear);
                _context.Mechanics.Add(mechanic);
                _context.SaveChanges();
                _logger.Information("Механик успешно добавлен с Id={Id}", mechanic.Id);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Ошибка при добавлении механика {Surname} {Name}", mechanic.Surname, mechanic.Name);
                throw;
            }
        }

        public void Update(Mechanic mechanic)
        {
            try
            {
                _logger.Information("Обновление механика Id={Id}", mechanic.Id);
                var existing = _context.Mechanics.Find(mechanic.Id);
                if (existing != null)
                {
                    _context.Entry(existing).CurrentValues.SetValues(mechanic);
                    _context.SaveChanges();
                    _logger.Information("Механик Id={Id} успешно обновлен", mechanic.Id);
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Ошибка при обновлении механика Id={Id}", mechanic.Id);
                throw;
            }
        }

        public void Delete(int id)
        {
            try
            {
                _logger.Information("Удаление механика Id={Id}", id);
                var mechanic = _context.Mechanics.Find(id);
                if (mechanic != null)
                {
                    _context.Mechanics.Remove(mechanic);
                    _context.SaveChanges();
                    _logger.Information("Механик Id={Id} успешно удален", id);
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Ошибка при удалении механика Id={Id}", id);
                throw;
            }
        }
    }
}
