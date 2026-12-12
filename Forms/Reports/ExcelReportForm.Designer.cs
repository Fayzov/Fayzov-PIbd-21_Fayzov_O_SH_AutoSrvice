namespace AutoService.Forms.Reports
{
    partial class ExcelReportForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblFrom = new Label();
            dtpFrom = new DateTimePicker();
            lblTo = new Label();
            dtpTo = new DateTimePicker();
            lblMechanic = new Label();
            cmbMechanic = new ComboBox();
            btnGenerate = new Button();
            btnCancel = new Button();
            SuspendLayout();

            lblFrom.AutoSize = true;
            lblFrom.Location = new Point(24, 24);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(125, 25);
            lblFrom.TabIndex = 0;
            lblFrom.Text = "Дата начала:";

            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(24, 52);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(200, 31);
            dtpFrom.TabIndex = 1;

            lblTo.AutoSize = true;
            lblTo.Location = new Point(250, 24);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(145, 25);
            lblTo.TabIndex = 2;
            lblTo.Text = "Дата окончания:";

            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(250, 52);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(200, 31);
            dtpTo.TabIndex = 3;

            lblMechanic.AutoSize = true;
            lblMechanic.Location = new Point(24, 105);
            lblMechanic.Name = "lblMechanic";
            lblMechanic.Size = new Size(195, 25);
            lblMechanic.TabIndex = 4;
            lblMechanic.Text = "Фильтр по механику:";

            cmbMechanic.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMechanic.FormattingEnabled = true;
            cmbMechanic.Location = new Point(24, 133);
            cmbMechanic.Name = "cmbMechanic";
            cmbMechanic.Size = new Size(426, 33);
            cmbMechanic.TabIndex = 5;

            btnGenerate.Location = new Point(24, 200);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(150, 36);
            btnGenerate.TabIndex = 6;
            btnGenerate.Text = "Сформировать";
            btnGenerate.UseVisualStyleBackColor = true;
            btnGenerate.Click += btnGenerate_Click;

            btnCancel.Location = new Point(190, 200);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(115, 36);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "Отменить";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;

            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(490, 270);
            Controls.Add(btnCancel);
            Controls.Add(btnGenerate);
            Controls.Add(cmbMechanic);
            Controls.Add(lblMechanic);
            Controls.Add(dtpTo);
            Controls.Add(lblTo);
            Controls.Add(dtpFrom);
            Controls.Add(lblFrom);
            Name = "ExcelReportForm";
            Text = "Отчет по операциям (Excel)";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblFrom;
        private DateTimePicker dtpFrom;
        private Label lblTo;
        private DateTimePicker dtpTo;
        private Label lblMechanic;
        private ComboBox cmbMechanic;
        private Button btnGenerate;
        private Button btnCancel;
    }
}
