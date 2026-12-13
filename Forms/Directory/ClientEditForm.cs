using System;
using System.Windows.Forms;
using AutoService.Models;
using AutoService.Repositories.Interfaces;

namespace AutoService
{
    public partial class ClientEditForm : Form
    {
        private readonly IClientRepository _clientRepository;
        private Client? _editingClient;

        public ClientEditForm(IClientRepository clientRepository)
        {
            InitializeComponent();
            _clientRepository = clientRepository;
        }

        public void SetClient(Client client)
        {
            _editingClient = client;
            txtName.Text = client.Name;
            txtSurname.Text = client.Surname;
            txtPhoneNumber.Text = client.Phone;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (_editingClient == null)
                {
                    var client = Client.Create(txtName.Text, txtSurname.Text, txtPhoneNumber.Text);
                    _clientRepository.Add(client);
                }
                else
                {
                    var client = Client.Create(txtName.Text, txtSurname.Text, txtPhoneNumber.Text);
                    client.SetId(_editingClient.Id);
                    _clientRepository.Update(client);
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
