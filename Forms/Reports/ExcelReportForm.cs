using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using AutoService.Reports;
using AutoService.Repositories.Interfaces;

namespace AutoService.Forms.Reports
{
    public partial class ExcelReportForm : Form
    {
        private readonly OperationsExcelReport _report;
        private readonly IMechanicRepository _mechanicRepository;

        private class MechanicFilterItem
        {
            public int? Id { get; set; }
            public string DisplayName { get; set; } = string.Empty;
        }

        public ExcelReportForm(OperationsExcelReport report, IMechanicRepository mechanicRepository)
        {
            InitializeComponent();
            _report = report;
            _mechanicRepository = mechanicRepository;

            dtpFrom.Value = DateTime.Today.AddMonths(-1);
            dtpTo.Value = DateTime.Today;

            var items = new List<MechanicFilterItem>
            {
                new MechanicFilterItem { Id = null, DisplayName = "Все механики" }
            };
            items.AddRange(_mechanicRepository.GetAll().Select(m => new MechanicFilterItem
            {
                Id = m.Id,
                DisplayName = $"{m.Surname} {m.Name} ({m.QualificationDisplay})"
            }));

            cmbMechanic.DataSource = items;
            cmbMechanic.DisplayMember = nameof(MechanicFilterItem.DisplayName);
            cmbMechanic.ValueMember = nameof(MechanicFilterItem.Id);
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                using var saveDialog = new SaveFileDialog
                {
                    Filter = "Таблица Excel (*.xlsx)|*.xlsx",
                    Title = "Сохранить сводный отчет по операциям",
                    FileName = $"Операции_{dtpFrom.Value:yyyyMMdd}_{dtpTo.Value:yyyyMMdd}.xlsx"
                };

                if (saveDialog.ShowDialog() != DialogResult.OK)
                    return;

                int? selectedMechanicId = (cmbMechanic.SelectedItem as MechanicFilterItem)?.Id;
                _report.Generate(saveDialog.FileName, dtpFrom.Value, dtpTo.Value, selectedMechanicId);

                MessageBox.Show("Отчет Excel успешно сформирован!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка формирования отчета", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
