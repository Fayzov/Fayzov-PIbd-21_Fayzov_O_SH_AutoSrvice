using System;
using System.Collections.Generic;
using System.Linq;
using AutoService.Data;
using AutoService.Models;
using AutoService.Repositories.Interfaces;
using Serilog;

namespace AutoService.Repositories.Implementations
{
    public class AppointmentRepository : IAppointmentRepository
    {
        private readonly DataContext _context;
        private readonly ILogger _logger;

        public AppointmentRepository(DataContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public List<Appointment> GetAll()
        {
            _logger.Information("Запрос списка всех записей на ремонт");
            return _context.Appointments.OrderBy(a => a.Id).ToList();
        }

        public void Add(Appointment appointment)
        {
            try
            {
                _logger.Information("Создание записи на ремонт: CarId={CarId}, MechanicId={MechanicId}, Date={Date}",
                    appointment.CarId, appointment.MechanicId, appointment.AppointmentDate);
                _context.Appointments.Add(appointment);
                _context.SaveChanges();
                _logger.Information("Запись на ремонт успешно создана с Id={Id}", appointment.Id);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Ошибка при создании записи на ремонт");
                throw;
            }
        }

        public void Delete(int id)
        {
            try
            {
                _logger.Information("Удаление записи на ремонт Id={Id}", id);
                var appointment = _context.Appointments.Find(id);
                if (appointment != null)
                {
                    _context.Appointments.Remove(appointment);
                    _context.SaveChanges();
                    _logger.Information("Запись на ремонт Id={Id} успешно удалена", id);
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Ошибка при удалении записи на ремонт Id={Id}", id);
                throw;
            }
        }
    }
}
