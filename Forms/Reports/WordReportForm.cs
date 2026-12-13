using System;
using System.Windows.Forms;
using AutoService.Reports;

namespace AutoService.Forms.Reports
{
    public partial class WordReportForm : Form
    {
        private readonly ReferenceWordReport _report;

        public WordReportForm(ReferenceWordReport report)
        {
            InitializeComponent();
            _report = report;
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                using var saveDialog = new SaveFileDialog
                {
                    Filter = "Документ Word (*.docx)|*.docx",
                    Title = "Сохранить отчет по справочникам",
                    FileName = $"Справочники_{DateTime.Now:yyyyMMdd}.docx"
                };

                if (saveDialog.ShowDialog() != DialogResult.OK)
                    return;

                _report.Generate(
                    saveDialog.FileName,
                    chkClients.Checked,
                    chkCars.Checked,
                    chkMechanics.Checked,
                    chkWorkTypes.Checked,
                    chkCarParts.Checked);

                MessageBox.Show("Отчет Word успешно сформирован!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
