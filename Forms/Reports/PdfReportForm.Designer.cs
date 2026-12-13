namespace AutoService.Forms.Reports
{
    partial class PdfReportForm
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
            lblDate = new Label();
            dtpDate = new DateTimePicker();
            btnGenerate = new Button();
            btnCancel = new Button();
            SuspendLayout();

            lblDate.AutoSize = true;
            lblDate.Location = new Point(24, 24);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(195, 25);
            lblDate.TabIndex = 0;
            lblDate.Text = "Выберите дату отчета:";

            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(24, 55);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(240, 31);
            dtpDate.TabIndex = 1;

            btnGenerate.Location = new Point(24, 120);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(150, 36);
            btnGenerate.TabIndex = 2;
            btnGenerate.Text = "Сформировать";
            btnGenerate.UseVisualStyleBackColor = true;
            btnGenerate.Click += btnGenerate_Click;

            btnCancel.Location = new Point(190, 120);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(115, 36);
            btnCancel.TabIndex = 3;
            btnCancel.Text = "Отменить";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;

            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(420, 190);
            Controls.Add(btnCancel);
            Controls.Add(btnGenerate);
            Controls.Add(dtpDate);
            Controls.Add(lblDate);
            Name = "PdfReportForm";
            Text = "Диаграмма выручки (PDF)";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblDate;
        private DateTimePicker dtpDate;
        private Button btnGenerate;
        private Button btnCancel;
    }
}
