using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using AutoService.Models;
using AutoService.Repositories.Interfaces;

namespace AutoService
{
    public partial class AppointmentListForm : Form
    {
        private readonly IAppointmentRepository _appointmentRepository;
        private readonly ICarRepository _carRepository;
        private readonly IMechanicRepository _mechanicRepository;
        private readonly Func<AppointmentEditForm> _editFormFactory;

        public AppointmentListForm(
            IAppointmentRepository appointmentRepository,
            ICarRepository carRepository,
            IMechanicRepository mechanicRepository,
            Func<AppointmentEditForm> editFormFactory)
        {
            InitializeComponent();
            _appointmentRepository = appointmentRepository;
            _carRepository = carRepository;
            _mechanicRepository = mechanicRepository;
            _editFormFactory = editFormFactory;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadAppointments();
        }

        private void LoadAppointments()
        {
            dataGridViewAppointments.DataSource = null;
            dataGridViewAppointments.Rows.Clear();

            var appointments = _appointmentRepository.GetAll();
            var cars = _carRepository.GetAll();
            var mechanics = _mechanicRepository.GetAll();

            var displayList = new List<AppointmentDisplayItem>();

            foreach (var app in appointments)
            {
                var car = cars.FirstOrDefault(c => c.Id == app.CarId);
                var mechanic = mechanics.FirstOrDefault(m => m.Id == app.MechanicId);

                displayList.Add(new AppointmentDisplayItem
                {
                    Id = app.Id,
                    CarInfo = car != null ? $"{car.Brand} {car.Model} ({car.CarNumbers})" : "Автомобиль удален",
                    MechanicInfo = mechanic != null ? $"{mechanic.Surname} {mechanic.Name}" : "Механик удален",
                    AppointmentDate = app.AppointmentDate
                });
            }

            dataGridViewAppointments.DataSource = displayList;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var editForm = _editFormFactory();
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                LoadAppointments();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewAppointments.CurrentRow?.DataBoundItem is not AppointmentDisplayItem selected)
            {
                MessageBox.Show("Выберите запись для удаления.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Удалить запись на ремонт #{selected.Id}?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _appointmentRepository.Delete(selected.Id);
                LoadAppointments();
            }
        }
    }
}
