using System;
using System.Collections.Generic;
using System.Linq;
using AutoService.Data;
using AutoService.Models;
using AutoService.Repositories.Interfaces;
using Serilog;

namespace AutoService.Repositories.Implementations
{
    public class ClientRepository : IClientRepository
    {
        private readonly DataContext _context;
        private readonly ILogger _logger;

        public ClientRepository(DataContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public List<Client> GetAll()
        {
            _logger.Information("Запрос списка всех клиентов");
            return _context.Clients.OrderBy(c => c.Id).ToList();
        }

        public Client GetById(int id)
        {
            _logger.Information("Поиск клиента по Id={Id}", id);
            return _context.Clients.FirstOrDefault(c => c.Id == id)!;
        }

        public void Add(Client client)
        {
            try
            {
                _logger.Information("Добавление клиента: {Surname} {Name}, тел: {Phone}", client.Surname, client.Name, client.Phone);
                _context.Clients.Add(client);
                _context.SaveChanges();
                _logger.Information("Клиент успешно добавлен с Id={Id}", client.Id);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Ошибка при добавлении клиента {Surname} {Name}", client.Surname, client.Name);
                throw;
            }
        }

        public void Update(Client client)
        {
            try
            {
                _logger.Information("Обновление клиента Id={Id}", client.Id);
                var existing = _context.Clients.Find(client.Id);
                if (existing != null)
                {
                    _context.Entry(existing).CurrentValues.SetValues(client);
                    _context.SaveChanges();
                    _logger.Information("Клиент Id={Id} успешно обновлен", client.Id);
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Ошибка при обновлении клиента Id={Id}", client.Id);
                throw;
            }
        }

        public void Delete(int id)
        {
            try
            {
                _logger.Information("Удаление клиента Id={Id}", id);
                var client = _context.Clients.Find(id);
                if (client != null)
                {
                    _context.Clients.Remove(client);
                    _context.SaveChanges();
                    _logger.Information("Клиент Id={Id} успешно удален", id);
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Ошибка при удалении клиента Id={Id}", id);
                throw;
            }
        }
    }
}
