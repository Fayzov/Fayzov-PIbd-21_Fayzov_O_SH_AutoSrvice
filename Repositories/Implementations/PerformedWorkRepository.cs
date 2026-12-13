using System;
using System.Collections.Generic;
using System.Linq;
using AutoService.Data;
using AutoService.Models;
using AutoService.Repositories.Interfaces;
using Serilog;

namespace AutoService.Repositories.Implementations
{
    public class PerformedWorkRepository : IPerformedWorkRepository
    {
        private readonly DataContext _context;
        private readonly ILogger _logger;

        public PerformedWorkRepository(DataContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public List<PerformedWork> GetAll()
        {
            _logger.Information("Запрос списка всех выполненных работ");
            return _context.PerformedWorks.OrderBy(w => w.Id).ToList();
        }

        public void Add(PerformedWork performedWork)
        {
            using var transaction = _context.Database.BeginTransaction();
            try
            {
                _logger.Information("Добавление выполненной работы в транзакции: AppointmentId={AppId}, WorkTypeId={WorkId}, Price={Price}",
                    performedWork.AppointmentId, performedWork.WorkTypeId, performedWork.TotalPrice);

                _context.PerformedWorks.Add(performedWork);
                _context.SaveChanges();

                transaction.Commit();
                _logger.Information("Выполненная работа успешно сохранена с Id={Id}", performedWork.Id);
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                _logger.Error(ex, "Ошибка при добавлении выполненной работы, транзакция отменена");
                throw;
            }
        }

        public void Delete(int id)
        {
            using var transaction = _context.Database.BeginTransaction();
            try
            {
                _logger.Information("Удаление выполненной работы Id={Id} в транзакции", id);
                var work = _context.PerformedWorks.Find(id);
                if (work != null)
                {
                    _context.PerformedWorks.Remove(work);
                    _context.SaveChanges();
                }

                transaction.Commit();
                _logger.Information("Выполненная работа Id={Id} успешно удалена", id);
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                _logger.Error(ex, "Ошибка при удалении выполненной работы Id={Id}, транзакция отменена", id);
                throw;
            }
        }
    }
}
