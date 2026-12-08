using System;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using AutoService.Enums;
using AutoService.Models;
using AutoService.Repositories.Interfaces;

namespace AutoService
{
    public partial class MechanicEditForm : Form
    {
        private readonly IMechanicRepository _mechanicRepository;
        private Mechanic? _editingMechanic;

        private class QualificationItem
        {
            public Qualification Value { get; set; }
            public string DisplayName { get; set; } = string.Empty;
        }

        public MechanicEditForm(IMechanicRepository mechanicRepository)
        {
            InitializeComponent();
            _mechanicRepository = mechanicRepository;

            var items = Enum.GetValues(typeof(Qualification))
                .Cast<Qualification>()
                .Select(q => new QualificationItem
                {
                    Value = q,
                    DisplayName = GetEnumDescription(q)
                })
                .ToList();

            cmbQualification.DataSource = items;
            cmbQualification.DisplayMember = nameof(QualificationItem.DisplayName);
            cmbQualification.ValueMember = nameof(QualificationItem.Value);
        }

        private static string GetEnumDescription(Enum value)
        {
            FieldInfo? field = value.GetType().GetField(value.ToString());
            var attribute = field?.GetCustomAttribute<DescriptionAttribute>();
            return attribute != null ? attribute.Description : value.ToString();
        }

        public void SetMechanic(Mechanic mechanic)
        {
            _editingMechanic = mechanic;
            txtName.Text = mechanic.Name;
            txtSurname.Text = mechanic.Surname;
            cmbQualification.SelectedValue = mechanic.Qualification;
            txtExperience.Text = mechanic.ExperienceYear.ToString();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtExperience.Text, out int experience))
                {
                    throw new ArgumentException("Стаж должен быть целым числом.");
                }

                if (cmbQualification.SelectedValue is not Qualification qualification)
                {
                    throw new ArgumentException("Выберите квалификацию.");
                }

                if (_editingMechanic == null)
                {
                    var mechanic = Mechanic.Create(txtName.Text, txtSurname.Text, qualification, experience);
                    _mechanicRepository.Add(mechanic);
                }
                else
                {
                    var mechanic = Mechanic.Create(txtName.Text, txtSurname.Text, qualification, experience);
                    mechanic.SetId(_editingMechanic.Id);
                    _mechanicRepository.Update(mechanic);
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
