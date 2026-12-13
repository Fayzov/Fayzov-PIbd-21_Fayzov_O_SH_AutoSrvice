using System.Collections.Generic;
using System.Linq;
using AutoService.Models;
using AutoService.Repositories.Interfaces;

namespace AutoService.Repositories.Stubs
{
    public class AppointmentRepositoryStub : IAppointmentRepository
    {
        private readonly List<Appointment> _appointments = new List<Appointment>();
        private int _nextId = 1;

        public List<Appointment> GetAll() => _appointments;

        public void Add(Appointment appointment)
        {
            appointment.SetId(_nextId++);
            _appointments.Add(appointment);
        }

        public void Delete(int id)
        {
            var appointment = _appointments.FirstOrDefault(a => a.Id == id);
            if (appointment != null)
            {
                _appointments.Remove(appointment);
            }
        }
    }
}
