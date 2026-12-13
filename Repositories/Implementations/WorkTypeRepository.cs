using System;
using System.Collections.Generic;
using System.Linq;
using AutoService.Data;
using AutoService.Models;
using AutoService.Repositories.Interfaces;
using Serilog;

namespace AutoService.Repositories.Implementations
{
    public class WorkTypeRepository : IWorkTypeRepository
    {
        private readonly DataContext _context;
        private readonly ILogger _logger;

        public WorkTypeRepository(DataContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public List<WorkType> GetAll()
        {
            _logger.Information("Запрос списка всех видов работ");
            return _context.WorkTypes.OrderBy(w => w.Id).ToList();
        }

        public WorkType GetById(int id)
        {
            _logger.Information("Поиск вида работы по Id={Id}", id);
            return _context.WorkTypes.FirstOrDefault(w => w.Id == id)!;
        }

        public void Add(WorkType workType)
        {
            try
            {
                _logger.Information("Добавление вида работы: {Name}, цена={Price}, категории={Categories}", workType.Name, workType.Price, workType.Categories);
                _context.WorkTypes.Add(workType);
                _context.SaveChanges();
                _logger.Information("Вид работы успешно добавлен с Id={Id}", workType.Id);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Ошибка при добавлении вида работы {Name}", workType.Name);
                throw;
            }
        }

        public void Update(WorkType workType)
        {
            try
            {
                _logger.Information("Обновление вида работы Id={Id}", workType.Id);
                var existing = _context.WorkTypes.Find(workType.Id);
                if (existing != null)
                {
                    _context.Entry(existing).CurrentValues.SetValues(workType);
                    _context.SaveChanges();
                    _logger.Information("Вид работы Id={Id} успешно обновлен", workType.Id);
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Ошибка при обновлении вида работы Id={Id}", workType.Id);
                throw;
            }
        }

        public void Delete(int id)
        {
            try
            {
                _logger.Information("Удаление вида работы Id={Id}", id);
                var workType = _context.WorkTypes.Find(id);
                if (workType != null)
                {
                    _context.WorkTypes.Remove(workType);
                    _context.SaveChanges();
                    _logger.Information("Вид работы Id={Id} успешно удален", id);
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Ошибка при удалении вида работы Id={Id}", id);
                throw;
            }
        }
    }
}
