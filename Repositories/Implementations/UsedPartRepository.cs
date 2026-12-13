using System;
using System.Collections.Generic;
using System.Linq;
using AutoService.Data;
using AutoService.Models;
using AutoService.Repositories.Interfaces;
using Serilog;

namespace AutoService.Repositories.Implementations
{
    public class UsedPartRepository : IUsedPartRepository
    {
        private readonly DataContext _context;
        private readonly ILogger _logger;

        public UsedPartRepository(DataContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public List<UsedPart> GetAll()
        {
            _logger.Information("Запрос списка всех использованных запчастей");
            return _context.UsedParts.OrderBy(p => p.Id).ToList();
        }

        public void Add(UsedPart usedPart)
        {
            using var transaction = _context.Database.BeginTransaction();
            try
            {
                _logger.Information("Добавление использованной запчасти в транзакции: AppointmentId={AppId}, CarPartId={PartId}, Qty={Qty}",
                    usedPart.AppointmentId, usedPart.CarPartId, usedPart.Quantity);

                var part = _context.CarParts.Find(usedPart.CarPartId)
                    ?? throw new InvalidOperationException($"Запчасть с Id={usedPart.CarPartId} не найдена.");

                part.DecreaseStock(usedPart.Quantity);
                _context.UsedParts.Add(usedPart);
                _context.SaveChanges();

                transaction.Commit();
                _logger.Information("Использованная запчасть Id={Id} сохранена, остаток на складе обновлен ({Stock})", usedPart.Id, part.StockQuantity);
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                _logger.Error(ex, "Ошибка при добавлении использованной запчасти, транзакция отменена");
                throw;
            }
        }

        public void Delete(int id)
        {
            using var transaction = _context.Database.BeginTransaction();
            try
            {
                _logger.Information("Удаление использованной запчасти Id={Id} в транзакции", id);
                var usedPart = _context.UsedParts.Find(id);
                if (usedPart != null)
                {
                    _context.UsedParts.Remove(usedPart);
                    _context.SaveChanges();
                }

                transaction.Commit();
                _logger.Information("Использованная запчасть Id={Id} успешно удалена", id);
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                _logger.Error(ex, "Ошибка при удалении использованной запчасти Id={Id}, транзакция отменена", id);
                throw;
            }
        }
    }
}
