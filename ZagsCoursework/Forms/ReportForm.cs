using System;
using System.Drawing;
using System.Windows.Forms;
using ZagsCoursework.Models;
using ZagsCoursework.Services;

namespace ZagsCoursework.Forms
{
    public class ReportForm : Form
    {
        private TextBox txtEmployee;
        private TextBox txtBride;
        private TextBox txtStartDate;
        private TextBox txtEndDate;
        private Button btnGenerate;
        private Button btnCancel;
        private Label lblTitle;
        private Label lblEmployee;
        private Label lblBride;
        private Label lblStartDate;
        private Label lblEndDate;

        private const string PlaceholderEmployee = "Орлова Светлана Игоревна";
        private const string PlaceholderBride = "Иванова Мария Петровна";
        private const string PlaceholderDate = "01 январь 2024";

        public ReportForm()
        {
            InitializeComponent();
            SetupPlaceholders();
        }

        private void InitializeComponent()
        {
            this.txtEmployee = new TextBox();
            this.txtBride = new TextBox();
            this.txtStartDate = new TextBox();
            this.txtEndDate = new TextBox();
            this.btnGenerate = new Button();
            this.btnCancel = new Button();
            this.lblTitle = new Label();
            this.lblEmployee = new Label();
            this.lblBride = new Label();
            this.lblStartDate = new Label();
            this.lblEndDate = new Label();
            this.SuspendLayout();

            // Заголовок
            lblTitle.Text = "Формирование отчета";
            lblTitle.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            lblTitle.Location = new Point(15, 15);
            lblTitle.AutoSize = true;

            // Сотрудник
            lblEmployee.Text = "ФИО Сотрудника:";
            lblEmployee.Location = new Point(15, 60);
            lblEmployee.AutoSize = true;

            txtEmployee.Location = new Point(200, 57);
            txtEmployee.Size = new Size(250, 20);

            // Невеста
            lblBride.Text = "ФИО Невесты:";
            lblBride.Location = new Point(15, 95);
            lblBride.AutoSize = true;

            txtBride.Location = new Point(200, 92);
            txtBride.Size = new Size(250, 20);

            // Дата начала
            lblStartDate.Text = "Дата начала периода:";
            lblStartDate.Location = new Point(15, 130);
            lblStartDate.AutoSize = true;

            txtStartDate.Location = new Point(200, 127);
            txtStartDate.Size = new Size(250, 20);

            // Дата окончания
            lblEndDate.Text = "Дата окончания периода:";
            lblEndDate.Location = new Point(15, 165);
            lblEndDate.AutoSize = true;

            txtEndDate.Location = new Point(200, 162);
            txtEndDate.Size = new Size(250, 20);

            // Кнопки
            btnGenerate.Text = "Сформировать";
            btnGenerate.Location = new Point(130, 215);
            btnGenerate.Size = new Size(130, 35);
            btnGenerate.Click += BtnGenerate_Click;

            btnCancel.Text = "Отмена";
            btnCancel.Location = new Point(270, 215);
            btnCancel.Size = new Size(110, 35);
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            // Форма
            this.ClientSize = new Size(480, 285);
            this.Controls.Add(lblTitle);
            this.Controls.Add(lblEmployee);
            this.Controls.Add(txtEmployee);
            this.Controls.Add(lblBride);
            this.Controls.Add(txtBride);
            this.Controls.Add(lblStartDate);
            this.Controls.Add(txtStartDate);
            this.Controls.Add(lblEndDate);
            this.Controls.Add(txtEndDate);
            this.Controls.Add(btnGenerate);
            this.Controls.Add(btnCancel);
            this.Text = "Формирование отчета";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ResumeLayout(false);
        }

        private void SetupPlaceholders()
        {
            txtEmployee.Text = PlaceholderEmployee;
            txtEmployee.ForeColor = Color.Gray;
            txtEmployee.Tag = "placeholder";
            txtEmployee.GotFocus += TxtEmployee_Enter;
            txtEmployee.LostFocus += TxtEmployee_Leave;

            txtBride.Text = PlaceholderBride;
            txtBride.ForeColor = Color.Gray;
            txtBride.Tag = "placeholder";
            txtBride.GotFocus += TxtBride_Enter;
            txtBride.LostFocus += TxtBride_Leave;

            txtStartDate.Text = PlaceholderDate;
            txtStartDate.ForeColor = Color.Gray;
            txtStartDate.Tag = "placeholder";
            txtStartDate.GotFocus += TxtStartDate_Enter;
            txtStartDate.LostFocus += TxtStartDate_Leave;

            txtEndDate.Text = PlaceholderDate;
            txtEndDate.ForeColor = Color.Gray;
            txtEndDate.Tag = "placeholder";
            txtEndDate.GotFocus += TxtEndDate_Enter;
            txtEndDate.LostFocus += TxtEndDate_Leave;
        }

        private void TxtEmployee_Enter(object sender, EventArgs e)
        {
            if (txtEmployee.Tag?.ToString() == "placeholder")
            {
                txtEmployee.Text = "";
                txtEmployee.ForeColor = Color.Black;
                txtEmployee.Tag = null;
            }
        }

        private void TxtEmployee_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmployee.Text))
            {
                txtEmployee.Text = PlaceholderEmployee;
                txtEmployee.ForeColor = Color.Gray;
                txtEmployee.Tag = "placeholder";
            }
        }

        private void TxtBride_Enter(object sender, EventArgs e)
        {
            if (txtBride.Tag?.ToString() == "placeholder")
            {
                txtBride.Text = "";
                txtBride.ForeColor = Color.Black;
                txtBride.Tag = null;
            }
        }

        private void TxtBride_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBride.Text))
            {
                txtBride.Text = PlaceholderBride;
                txtBride.ForeColor = Color.Gray;
                txtBride.Tag = "placeholder";
            }
        }

        private void TxtStartDate_Enter(object sender, EventArgs e)
        {
            if (txtStartDate.Tag?.ToString() == "placeholder")
            {
                txtStartDate.Text = "";
                txtStartDate.ForeColor = Color.Black;
                txtStartDate.Tag = null;
            }
        }

        private void TxtStartDate_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtStartDate.Text))
            {
                txtStartDate.Text = PlaceholderDate;
                txtStartDate.ForeColor = Color.Gray;
                txtStartDate.Tag = "placeholder";
            }
        }

        private void TxtEndDate_Enter(object sender, EventArgs e)
        {
            if (txtEndDate.Tag?.ToString() == "placeholder")
            {
                txtEndDate.Text = "";
                txtEndDate.ForeColor = Color.Black;
                txtEndDate.Tag = null;
            }
        }

        private void TxtEndDate_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEndDate.Text))
            {
                txtEndDate.Text = PlaceholderDate;
                txtEndDate.ForeColor = Color.Gray;
                txtEndDate.Tag = "placeholder";
            }
        }

        private void BtnGenerate_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        public string GetEmployee()
        {
            if (txtEmployee.Tag?.ToString() == "placeholder")
                return "";
            return txtEmployee.Text.Trim();
        }

        public string GetBride()
        {
            if (txtBride.Tag?.ToString() == "placeholder")
                return "";
            return txtBride.Text.Trim();
        }

        public string GetStartDate()
        {
            if (txtStartDate.Tag?.ToString() == "placeholder")
                return "";
            return txtStartDate.Text.Trim();
        }

        public string GetEndDate()
        {
            if (txtEndDate.Tag?.ToString() == "placeholder")
                return "";
            return txtEndDate.Text.Trim();
        }
    }
}