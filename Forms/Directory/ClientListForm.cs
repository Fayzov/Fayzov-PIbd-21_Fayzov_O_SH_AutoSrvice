using AutoService.Models;
using AutoService.Repositories.Interfaces;

namespace AutoService
{
    public partial class ClientListForm : Form
    {
        private readonly IClientRepository _clientRepository;
        private readonly Func<ClientEditForm> _editFormFactory;

        public ClientListForm(IClientRepository clientRepository, Func<ClientEditForm> editFormFactory)
        {
            InitializeComponent();
            _clientRepository = clientRepository;
            _editFormFactory = editFormFactory;
        }
   

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadClients();
        }

        private void LoadClients()
        {
            dataGridViewClients.DataSource = null;
            dataGridViewClients.Rows.Clear();

            var clients = _clientRepository.GetAll();
            dataGridViewClients.DataSource = new List<Client>(clients);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var editForm = _editFormFactory();
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                LoadClients();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewClients.CurrentRow?.DataBoundItem is not Client selectedClient)
            {
                MessageBox.Show("Выберите клиента для редактирования.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var editForm = _editFormFactory();
            editForm.SetClient(selectedClient);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                LoadClients();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewClients.CurrentRow?.DataBoundItem is not Client selectedClient)
            {
                MessageBox.Show("Выберите клиента для удаления.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show($"Удалить клиента {selectedClient.Name} {selectedClient.Surname}?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                _clientRepository.Delete(selectedClient.Id);
                LoadClients();
            }
        }
    }
}