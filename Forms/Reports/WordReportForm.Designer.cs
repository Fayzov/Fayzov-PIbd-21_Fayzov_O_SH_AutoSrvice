namespace AutoService.Forms.Reports
{
    partial class WordReportForm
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
            lblTitle = new Label();
            chkClients = new CheckBox();
            chkCars = new CheckBox();
            chkMechanics = new CheckBox();
            chkWorkTypes = new CheckBox();
            chkCarParts = new CheckBox();
            btnGenerate = new Button();
            btnCancel = new Button();
            SuspendLayout();

            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(24, 24);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(290, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Выберите справочники для выгрузки:";

            chkClients.AutoSize = true;
            chkClients.Checked = true;
            chkClients.CheckState = CheckState.Checked;
            chkClients.Location = new Point(24, 65);
            chkClients.Name = "chkClients";
            chkClients.Size = new Size(110, 29);
            chkClients.TabIndex = 1;
            chkClients.Text = "Клиенты";

            chkCars.AutoSize = true;
            chkCars.Checked = true;
            chkCars.CheckState = CheckState.Checked;
            chkCars.Location = new Point(24, 105);
            chkCars.Name = "chkCars";
            chkCars.Size = new Size(135, 29);
            chkCars.TabIndex = 2;
            chkCars.Text = "Автомобили";

            chkMechanics.AutoSize = true;
            chkMechanics.Checked = true;
            chkMechanics.CheckState = CheckState.Checked;
            chkMechanics.Location = new Point(24, 145);
            chkMechanics.Name = "chkMechanics";
            chkMechanics.Size = new Size(120, 29);
            chkMechanics.TabIndex = 3;
            chkMechanics.Text = "Механики";

            chkWorkTypes.AutoSize = true;
            chkWorkTypes.Checked = true;
            chkWorkTypes.CheckState = CheckState.Checked;
            chkWorkTypes.Location = new Point(24, 185);
            chkWorkTypes.Name = "chkWorkTypes";
            chkWorkTypes.Size = new Size(130, 29);
            chkWorkTypes.TabIndex = 4;
            chkWorkTypes.Text = "Виды работ";

            chkCarParts.AutoSize = true;
            chkCarParts.Checked = true;
            chkCarParts.CheckState = CheckState.Checked;
            chkCarParts.Location = new Point(24, 225);
            chkCarParts.Name = "chkCarParts";
            chkCarParts.Size = new Size(115, 29);
            chkCarParts.TabIndex = 5;
            chkCarParts.Text = "Запчасти";

            btnGenerate.Location = new Point(24, 290);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(150, 36);
            btnGenerate.TabIndex = 6;
            btnGenerate.Text = "Сформировать";
            btnGenerate.UseVisualStyleBackColor = true;
            btnGenerate.Click += btnGenerate_Click;

            btnCancel.Location = new Point(190, 290);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(115, 36);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "Отменить";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;

            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(450, 360);
            Controls.Add(btnCancel);
            Controls.Add(btnGenerate);
            Controls.Add(chkCarParts);
            Controls.Add(chkWorkTypes);
            Controls.Add(chkMechanics);
            Controls.Add(chkCars);
            Controls.Add(chkClients);
            Controls.Add(lblTitle);
            Name = "WordReportForm";
            Text = "Отчет по справочникам (Word)";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle;
        private CheckBox chkClients;
        private CheckBox chkCars;
        private CheckBox chkMechanics;
        private CheckBox chkWorkTypes;
        private CheckBox chkCarParts;
        private Button btnGenerate;
        private Button btnCancel;
    }
}
