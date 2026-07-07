using System;
using System.Drawing;
using System.Windows.Forms;

namespace ZagsCoursework
{
    public class RegistrationAddForm : Form
    {
        private TextBox txtActNumber;
        private TextBox txtDate;
        private TextBox txtServiceType;
        private TextBox txtEmployee;
        private Button btnSave;
        private Button btnCancel;
        private Label lblTitle;
        private Label lblActNumber;
        private Label lblDate;
        private Label lblServiceType;
        private Label lblEmployee;

        private const string PlaceholderActNumber = "12345";
        private const string PlaceholderDate = "14 январь 2024";
        private const string PlaceholderServiceType = "Регистрация брака";
        private const string PlaceholderEmployee = "Орлова Светлана Игоревна";

        public RegistrationAddForm()
        {
            InitializeComponent();
            SetupPlaceholders();
        }

        private void InitializeComponent()
        {
            this.txtActNumber = new TextBox();
            this.txtDate = new TextBox();
            this.txtServiceType = new TextBox();
            this.txtEmployee = new TextBox();
            this.btnSave = new Button();
            this.btnCancel = new Button();
            this.lblTitle = new Label();
            this.lblActNumber = new Label();
            this.lblDate = new Label();
            this.lblServiceType = new Label();
            this.lblEmployee = new Label();
            this.SuspendLayout();

            lblTitle.Text = "Добавление регистрации";
            lblTitle.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            lblTitle.Location = new Point(15, 15);
            lblTitle.AutoSize = true;

            lblActNumber.Text = "Номер акта:";
            lblActNumber.Location = new Point(15, 60);
            lblActNumber.AutoSize = true;
            txtActNumber.Location = new Point(200, 57);
            txtActNumber.Size = new Size(250, 20);

            lblDate.Text = "Дата:";
            lblDate.Location = new Point(15, 95);
            lblDate.AutoSize = true;
            txtDate.Location = new Point(200, 92);
            txtDate.Size = new Size(250, 20);

            lblServiceType.Text = "Вид услуг:";
            lblServiceType.Location = new Point(15, 130);
            lblServiceType.AutoSize = true;
            txtServiceType.Location = new Point(200, 127);
            txtServiceType.Size = new Size(250, 20);

            lblEmployee.Text = "ФИО сотрудника:";
            lblEmployee.Location = new Point(15, 165);
            lblEmployee.AutoSize = true;
            txtEmployee.Location = new Point(200, 162);
            txtEmployee.Size = new Size(250, 20);

            btnSave.Text = "Добавить";
            btnSave.Location = new Point(160, 210);
            btnSave.Size = new Size(110, 35);
            btnSave.Click += BtnSave_Click;

            btnCancel.Text = "Отмена";
            btnCancel.Location = new Point(280, 210);
            btnCancel.Size = new Size(110, 35);
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            this.ClientSize = new Size(480, 280);
            this.Controls.Add(lblTitle);
            this.Controls.Add(lblActNumber);
            this.Controls.Add(txtActNumber);
            this.Controls.Add(lblDate);
            this.Controls.Add(txtDate);
            this.Controls.Add(lblServiceType);
            this.Controls.Add(txtServiceType);
            this.Controls.Add(lblEmployee);
            this.Controls.Add(txtEmployee);
            this.Controls.Add(btnSave);
            this.Controls.Add(btnCancel);
            this.Text = "Добавление регистрации";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ResumeLayout(false);
        }

        private void SetupPlaceholders()
        {
            txtActNumber.Text = PlaceholderActNumber;
            txtActNumber.ForeColor = Color.Gray;
            txtActNumber.Tag = "placeholder";
            txtActNumber.GotFocus += TxtActNumber_Enter;
            txtActNumber.LostFocus += TxtActNumber_Leave;

            txtDate.Text = PlaceholderDate;
            txtDate.ForeColor = Color.Gray;
            txtDate.Tag = "placeholder";
            txtDate.GotFocus += TxtDate_Enter;
            txtDate.LostFocus += TxtDate_Leave;

            txtServiceType.Text = PlaceholderServiceType;
            txtServiceType.ForeColor = Color.Gray;
            txtServiceType.Tag = "placeholder";
            txtServiceType.GotFocus += TxtServiceType_Enter;
            txtServiceType.LostFocus += TxtServiceType_Leave;

            txtEmployee.Text = PlaceholderEmployee;
            txtEmployee.ForeColor = Color.Gray;
            txtEmployee.Tag = "placeholder";
            txtEmployee.GotFocus += TxtEmployee_Enter;
            txtEmployee.LostFocus += TxtEmployee_Leave;
        }

        private void TxtActNumber_Enter(object sender, EventArgs e)
        {
            if (txtActNumber.Tag?.ToString() == "placeholder")
            {
                txtActNumber.Text = "";
                txtActNumber.ForeColor = Color.Black;
                txtActNumber.Tag = null;
            }
        }

        private void TxtActNumber_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtActNumber.Text))
            {
                txtActNumber.Text = PlaceholderActNumber;
                txtActNumber.ForeColor = Color.Gray;
                txtActNumber.Tag = "placeholder";
            }
        }

        private void TxtDate_Enter(object sender, EventArgs e)
        {
            if (txtDate.Tag?.ToString() == "placeholder")
            {
                txtDate.Text = "";
                txtDate.ForeColor = Color.Black;
                txtDate.Tag = null;
            }
        }

        private void TxtDate_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDate.Text))
            {
                txtDate.Text = PlaceholderDate;
                txtDate.ForeColor = Color.Gray;
                txtDate.Tag = "placeholder";
            }
        }

        private void TxtServiceType_Enter(object sender, EventArgs e)
        {
            if (txtServiceType.Tag?.ToString() == "placeholder")
            {
                txtServiceType.Text = "";
                txtServiceType.ForeColor = Color.Black;
                txtServiceType.Tag = null;
            }
        }

        private void TxtServiceType_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtServiceType.Text))
            {
                txtServiceType.Text = PlaceholderServiceType;
                txtServiceType.ForeColor = Color.Gray;
                txtServiceType.Tag = "placeholder";
            }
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

        private void BtnSave_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        public int GetActNumber()
        {
            string text = txtActNumber.Text.Trim();
            if (txtActNumber.Tag?.ToString() == "placeholder" || !int.TryParse(text, out int num))
                return -1;
            return num;
        }

        public string GetDate()
        {
            if (txtDate.Tag?.ToString() == "placeholder")
                return "";
            return txtDate.Text.Trim();
        }

        public string GetServiceType()
        {
            if (txtServiceType.Tag?.ToString() == "placeholder")
                return "";
            return txtServiceType.Text.Trim();
        }

        public string GetEmployee()
        {
            if (txtEmployee.Tag?.ToString() == "placeholder")
                return "";
            return txtEmployee.Text.Trim();
        }
    }
}