using System;
using System.Drawing;
using System.Windows.Forms;

namespace ZagsCoursework
{
    public class StatementAddForm : Form
    {
        private TextBox txtActNumber;
        private TextBox txtGroom;
        private TextBox txtBride;
        private Button btnSave;
        private Button btnCancel;
        private Label lblTitle;
        private Label lblActNumber;
        private Label lblGroom;
        private Label lblBride;

        private const string PlaceholderGroom = "Иванов Иван Иванович";
        private const string PlaceholderBride = "Петрова Мария Сергеевна";
        private const string PlaceholderActNumber = "12345";

        public StatementAddForm()
        {
            InitializeComponent();
            SetupPlaceholders();
        }

        private void InitializeComponent()
        {
            this.txtActNumber = new TextBox();
            this.txtGroom = new TextBox();
            this.txtBride = new TextBox();
            this.btnSave = new Button();
            this.btnCancel = new Button();
            this.lblTitle = new Label();
            this.lblActNumber = new Label();
            this.lblGroom = new Label();
            this.lblBride = new Label();
            this.SuspendLayout();

            lblTitle.Text = "Добавление заявления";
            lblTitle.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            lblTitle.Location = new Point(10, 10);
            lblTitle.AutoSize = true;

            lblActNumber.Text = "Номер акта:";
            lblActNumber.Location = new Point(10, 50);
            lblActNumber.AutoSize = true;
            txtActNumber.Location = new Point(150, 47);
            txtActNumber.Size = new Size(230, 20);

            lblGroom.Text = "ФИО жениха:";
            lblGroom.Location = new Point(10, 85);
            lblGroom.AutoSize = true;
            txtGroom.Location = new Point(150, 82);
            txtGroom.Size = new Size(230, 20);

            lblBride.Text = "ФИО невесты:";
            lblBride.Location = new Point(10, 120);
            lblBride.AutoSize = true;
            txtBride.Location = new Point(150, 117);
            txtBride.Size = new Size(230, 20);

            btnSave.Text = "Добавить";
            btnSave.Location = new Point(130, 170);
            btnSave.Size = new Size(110, 35);
            btnSave.Click += BtnSave_Click;

            btnCancel.Text = "Отмена";
            btnCancel.Location = new Point(250, 170);
            btnCancel.Size = new Size(110, 35);
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            this.ClientSize = new Size(400, 240);
            this.Controls.Add(lblTitle);
            this.Controls.Add(lblActNumber);
            this.Controls.Add(txtActNumber);
            this.Controls.Add(lblGroom);
            this.Controls.Add(txtGroom);
            this.Controls.Add(lblBride);
            this.Controls.Add(txtBride);
            this.Controls.Add(btnSave);
            this.Controls.Add(btnCancel);
            this.Text = "Добавление заявления";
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

            txtGroom.Text = PlaceholderGroom;
            txtGroom.ForeColor = Color.Gray;
            txtGroom.Tag = "placeholder";
            txtGroom.GotFocus += TxtGroom_Enter;
            txtGroom.LostFocus += TxtGroom_Leave;

            txtBride.Text = PlaceholderBride;
            txtBride.ForeColor = Color.Gray;
            txtBride.Tag = "placeholder";
            txtBride.GotFocus += TxtBride_Enter;
            txtBride.LostFocus += TxtBride_Leave;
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

        private void TxtGroom_Enter(object sender, EventArgs e)
        {
            if (txtGroom.Tag?.ToString() == "placeholder")
            {
                txtGroom.Text = "";
                txtGroom.ForeColor = Color.Black;
                txtGroom.Tag = null;
            }
        }

        private void TxtGroom_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtGroom.Text))
            {
                txtGroom.Text = PlaceholderGroom;
                txtGroom.ForeColor = Color.Gray;
                txtGroom.Tag = "placeholder";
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

        public string GetGroom()
        {
            if (txtGroom.Tag?.ToString() == "placeholder")
                return "";
            return txtGroom.Text.Trim();
        }

        public string GetBride()
        {
            if (txtBride.Tag?.ToString() == "placeholder")
                return "";
            return txtBride.Text.Trim();
        }
    }
}