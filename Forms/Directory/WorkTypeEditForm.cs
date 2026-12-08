using System;
using System.ComponentModel;
using System.Reflection;
using System.Windows.Forms;
using AutoService.Enums;
using AutoService.Models;
using AutoService.Repositories.Interfaces;

namespace AutoService
{
    public partial class WorkTypeEditForm : Form
    {
        private readonly IWorkTypeRepository _workTypeRepository;
        private WorkType? _editingWorkType;

        private class CategoryItem
        {
            public WorkCategory Value { get; set; }
            public string DisplayName { get; set; } = string.Empty;
        }

        public WorkTypeEditForm(IWorkTypeRepository workTypeRepository)
        {
            InitializeComponent();
            _workTypeRepository = workTypeRepository;

            clbCategories.DisplayMember = nameof(CategoryItem.DisplayName);
            clbCategories.ValueMember = nameof(CategoryItem.Value);

            foreach (WorkCategory category in Enum.GetValues(typeof(WorkCategory)))
            {
                if (category != WorkCategory.None)
                {
                    clbCategories.Items.Add(new CategoryItem
                    {
                        Value = category,
                        DisplayName = GetEnumDescription(category)
                    });
                }
            }
        }

        private static string GetEnumDescription(Enum value)
        {
            FieldInfo? field = value.GetType().GetField(value.ToString());
            var attribute = field?.GetCustomAttribute<DescriptionAttribute>();
            return attribute != null ? attribute.Description : value.ToString();
        }

        public void SetWorkType(WorkType workType)
        {
            _editingWorkType = workType;
            txtName.Text = workType.Name;
            txtHours.Text = workType.Hours.ToString();
            txtPrice.Text = workType.Price.ToString();

            for (int i = 0; i < clbCategories.Items.Count; i++)
            {
                if (clbCategories.Items[i] is CategoryItem item)
                {
                    clbCategories.SetItemChecked(i, workType.Categories.HasFlag(item.Value));
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (!decimal.TryParse(txtHours.Text, out decimal hours))
                    throw new ArgumentException("Нормо-часы должны быть числом.");
                if (!decimal.TryParse(txtPrice.Text, out decimal price))
                    throw new ArgumentException("Стоимость должна быть числом.");

                WorkCategory selectedCategories = WorkCategory.None;
                foreach (var checkedObj in clbCategories.CheckedItems)
                {
                    if (checkedObj is CategoryItem item)
                    {
                        selectedCategories |= item.Value;
                    }
                }

                if (_editingWorkType == null)
                {
                    var workType = WorkType.Create(txtName.Text, hours, price, selectedCategories);
                    _workTypeRepository.Add(workType);
                }
                else
                {
                    var workType = WorkType.Create(txtName.Text, hours, price, selectedCategories);
                    workType.SetId(_editingWorkType.Id);
                    _workTypeRepository.Update(workType);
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
