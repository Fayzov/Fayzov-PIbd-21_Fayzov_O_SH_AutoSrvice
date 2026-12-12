using System;
using System.Windows.Forms;
using AutoService.Reports;

namespace AutoService.Forms.Reports
{
    public partial class PdfReportForm : Form
    {
        private readonly RevenuePdfReport _report;

        public PdfReportForm(RevenuePdfReport report)
        {
            InitializeComponent();
            _report = report;
            dtpDate.Value = DateTime.Today;
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                using var saveDialog = new SaveFileDialog
                {
                    Filter = "Документ PDF (*.pdf)|*.pdf",
                    Title = "Сохранить отчет с диаграммой",
                    FileName = $"Выручка_{dtpDate.Value:yyyyMMdd}.pdf"
                };

                if (saveDialog.ShowDialog() != DialogResult.OK)
                    return;

                _report.Generate(saveDialog.FileName, dtpDate.Value);

                MessageBox.Show("Отчет PDF успешно сформирован!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
