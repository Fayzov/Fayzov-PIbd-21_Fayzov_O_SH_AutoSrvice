using System;
using System.Windows.Forms;
using AutoService.Forms.Reports;

namespace AutoService
{
    public partial class MainForm : Form
    {
        private readonly Func<ClientListForm> _clientListFactory;
        private readonly Func<MechanicListForm> _mechanicListFactory;
        private readonly Func<CarListForm> _carListFactory;
        private readonly Func<WorkTypeListForm> _workTypeListFactory;
        private readonly Func<CarPartListForm> _carPartListFactory;
        private readonly Func<AppointmentListForm> _appointmentListFactory;
        private readonly Func<PerformedWorkListForm> _performedWorkListFactory;
        private readonly Func<UsedPartListForm> _usedPartListFactory;
        private readonly Func<WordReportForm> _wordReportFactory;
        private readonly Func<ExcelReportForm> _excelReportFactory;
        private readonly Func<PdfReportForm> _pdfReportFactory;

        public MainForm(
            Func<ClientListForm> clientListFactory,
            Func<MechanicListForm> mechanicListFactory,
            Func<CarListForm> carListFactory,
            Func<WorkTypeListForm> workTypeListFactory,
            Func<CarPartListForm> carPartListFactory,
            Func<AppointmentListForm> appointmentListFactory,
            Func<PerformedWorkListForm> performedWorkListFactory,
            Func<UsedPartListForm> usedPartListFactory,
            Func<WordReportForm> wordReportFactory,
            Func<ExcelReportForm> excelReportFactory,
            Func<PdfReportForm> pdfReportFactory)
        {
            InitializeComponent();
            _clientListFactory = clientListFactory;
            _mechanicListFactory = mechanicListFactory;
            _carListFactory = carListFactory;
            _workTypeListFactory = workTypeListFactory;
            _carPartListFactory = carPartListFactory;
            _appointmentListFactory = appointmentListFactory;
            _performedWorkListFactory = performedWorkListFactory;
            _usedPartListFactory = usedPartListFactory;
            _wordReportFactory = wordReportFactory;
            _excelReportFactory = excelReportFactory;
            _pdfReportFactory = pdfReportFactory;
        }

        // Справочники
        private void ClientsToolStripMenuItem_Click(object sender, EventArgs e) => _clientListFactory().Show();
        private void MechanicsToolStripMenuItem_Click(object sender, EventArgs e) => _mechanicListFactory().Show();
        private void CarsToolStripMenuItem_Click(object sender, EventArgs e) => _carListFactory().Show();
        private void WorkTypesToolStripMenuItem_Click(object sender, EventArgs e) => _workTypeListFactory().Show();
        private void CarPartsToolStripMenuItem_Click(object sender, EventArgs e) => _carPartListFactory().Show();

        // Операции
        private void AppointmentsToolStripMenuItem_Click(object sender, EventArgs e) => _appointmentListFactory().Show();
        private void PerformedWorksToolStripMenuItem_Click(object sender, EventArgs e) => _performedWorkListFactory().Show();
        private void UsedPartsToolStripMenuItem_Click(object sender, EventArgs e) => _usedPartListFactory().Show();

        // Отчеты
        private void WordReportToolStripMenuItem_Click(object sender, EventArgs e) => _wordReportFactory().ShowDialog();
        private void ExcelReportToolStripMenuItem_Click(object sender, EventArgs e) => _excelReportFactory().ShowDialog();
        private void PdfReportToolStripMenuItem_Click(object sender, EventArgs e) => _pdfReportFactory().ShowDialog();
    }
}
