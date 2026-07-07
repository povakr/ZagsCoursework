using System;
using System.Drawing;
using System.Windows.Forms;

namespace ZagsCoursework.Forms
{
    public class StartForm : Form
    {
        private Label lblTitle;
        private Label lblDeveloper;
        private Label lblGroup;
        private Label lblInitialSize;
        private Label lblMinSize;
        private Label lblUpperLoadFactor;
        private Label lblLowerLoadFactor;

        private TextBox txtInitialSize;
        private TextBox txtMinSize;
        private TextBox txtUpperLoadFactor;
        private TextBox txtLowerLoadFactor;

        private Button btnStart;

        // Значения по умолчанию
        private const int DefaultInitialSize = 17;
        private const int DefaultMinSize = 17;
        private const double DefaultUpperLoadFactor = 0.75;
        private const double DefaultLowerLoadFactor = 0.25;

        public StartForm()
        {
            InitializeComponent();
            SetupPlaceholders();
            UpdateStartButtonState();
        }

        private void InitializeComponent()
        {
            this.lblTitle = new Label();
            this.lblDeveloper = new Label();
            this.lblGroup = new Label();
            this.lblInitialSize = new Label();
            this.lblMinSize = new Label();
            this.lblUpperLoadFactor = new Label();
            this.lblLowerLoadFactor = new Label();

            this.txtInitialSize = new TextBox();
            this.txtMinSize = new TextBox();
            this.txtUpperLoadFactor = new TextBox();
            this.txtLowerLoadFactor = new TextBox();

            this.btnStart = new Button();

            this.SuspendLayout();

            // Заголовок
            lblTitle.Text = "Информационная система для работы со справочниками\nпредметной области (ПО) «ЗАГС»";
            lblTitle.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(0, 20);
            lblTitle.AutoSize = false;
            lblTitle.Size = new Size(770, 56);  // было 560
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;


            // Разработчик
            lblDeveloper.Text = "Разработчик: Батурин Александр Александрович";
            lblDeveloper.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Regular);
            lblDeveloper.Location = new Point(20, 80);
            lblDeveloper.AutoSize = true;
            lblDeveloper.TextAlign = ContentAlignment.MiddleCenter;

            // Группа
            lblGroup.Text = "студент Группы Б9124-09.03.04(5)";
            lblGroup.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Regular);
            lblGroup.Location = new Point(20, 105);
            lblGroup.AutoSize = true;
            lblGroup.TextAlign = ContentAlignment.MiddleCenter;

            // Разделитель
            Label separator = new Label();
            separator.BorderStyle = BorderStyle.Fixed3D;
            separator.Location = new Point(20, 140);
            separator.Size = new Size(710, 2);

            // Заголовок параметров
            Label lblParamsTitle = new Label();
            lblParamsTitle.Text = "Параметры хеш-таблицы";
            lblParamsTitle.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            lblParamsTitle.Location = new Point(20, 155);
            lblParamsTitle.AutoSize = true;

            // Начальный размер
            lblInitialSize.Text = "Начальный размер ХТ:";
            lblInitialSize.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular);
            lblInitialSize.Location = new Point(20, 200);
            lblInitialSize.AutoSize = true;

            txtInitialSize.Location = new Point(350, 197);
            txtInitialSize.Size = new Size(200, 20);
            txtInitialSize.TextAlign = HorizontalAlignment.Center;

            // Минимальный размер
            lblMinSize.Text = "Минимальный размер ХТ:";
            lblMinSize.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular);
            lblMinSize.Location = new Point(20, 235);
            lblMinSize.AutoSize = true;

            txtMinSize.Location = new Point(350, 232);
            txtMinSize.Size = new Size(200, 20);
            txtMinSize.TextAlign = HorizontalAlignment.Center;

            // Верхний коэффициент загрузки
            lblUpperLoadFactor.Text = "Верхний коэффициент загрузки (расширение):";
            lblUpperLoadFactor.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular);
            lblUpperLoadFactor.Location = new Point(20, 270);
            lblUpperLoadFactor.AutoSize = true;

            txtUpperLoadFactor.Location = new Point(350, 267);
            txtUpperLoadFactor.Size = new Size(200, 20);
            txtUpperLoadFactor.TextAlign = HorizontalAlignment.Center;

            // Нижний коэффициент загрузки
            lblLowerLoadFactor.Text = "Нижний коэффициент загрузки (сужение):";
            lblLowerLoadFactor.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular);
            lblLowerLoadFactor.Location = new Point(20, 305);
            lblLowerLoadFactor.AutoSize = true;

            txtLowerLoadFactor.Location = new Point(350, 302);
            txtLowerLoadFactor.Size = new Size(200, 20);
            txtLowerLoadFactor.TextAlign = HorizontalAlignment.Center;

            // Кнопка Старт
            btnStart.Text = "СТАРТ";
            btnStart.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            btnStart.Location = new Point(275, 350);
            btnStart.Size = new Size(200, 45);
            btnStart.Enabled = false;
            btnStart.BackColor = Color.SteelBlue;
            btnStart.ForeColor = Color.White;
            btnStart.FlatStyle = FlatStyle.Flat;
            btnStart.FlatAppearance.BorderSize = 0;
            btnStart.Click += BtnStart_Click;

            // Подсказки
            Label lblHint1 = new Label();
            lblHint1.Text = "(например: 17)";
            lblHint1.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Italic);
            lblHint1.ForeColor = Color.Gray;
            lblHint1.Location = new Point(560, 200);
            lblHint1.AutoSize = true;

            Label lblHint2 = new Label();
            lblHint2.Text = "(например: 17)";
            lblHint2.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Italic);
            lblHint2.ForeColor = Color.Gray;
            lblHint2.Location = new Point(560, 235);
            lblHint2.AutoSize = true;

            Label lblHint3 = new Label();
            lblHint3.Text = "(например: 0.75)";
            lblHint3.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Italic);
            lblHint3.ForeColor = Color.Gray;
            lblHint3.Location = new Point(560, 270);
            lblHint3.AutoSize = true;

            Label lblHint4 = new Label();
            lblHint4.Text = "(например: 0.25)";
            lblHint4.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Italic);
            lblHint4.ForeColor = Color.Gray;
            lblHint4.Location = new Point(560, 305);
            lblHint4.AutoSize = true;

            // Форма
            this.ClientSize = new Size(750, 420);
            this.Controls.Add(lblTitle);
            this.Controls.Add(lblDeveloper);
            this.Controls.Add(lblGroup);
            this.Controls.Add(separator);
            this.Controls.Add(lblParamsTitle);
            this.Controls.Add(lblInitialSize);
            this.Controls.Add(txtInitialSize);
            this.Controls.Add(lblHint1);
            this.Controls.Add(lblMinSize);
            this.Controls.Add(txtMinSize);
            this.Controls.Add(lblHint2);
            this.Controls.Add(lblUpperLoadFactor);
            this.Controls.Add(txtUpperLoadFactor);
            this.Controls.Add(lblHint3);
            this.Controls.Add(lblLowerLoadFactor);
            this.Controls.Add(txtLowerLoadFactor);
            this.Controls.Add(lblHint4);
            this.Controls.Add(btnStart);

            this.Text = "ЗАГС - Стартовая форма";
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.WhiteSmoke;

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void SetupPlaceholders()
        {
            txtInitialSize.Text = DefaultInitialSize.ToString();
            txtInitialSize.ForeColor = Color.Gray;
            txtInitialSize.Tag = "placeholder";
            txtInitialSize.GotFocus += Txt_GotFocus;
            txtInitialSize.LostFocus += Txt_LostFocus;

            txtMinSize.Text = DefaultMinSize.ToString();
            txtMinSize.ForeColor = Color.Gray;
            txtMinSize.Tag = "placeholder";
            txtMinSize.GotFocus += Txt_GotFocus;
            txtMinSize.LostFocus += Txt_LostFocus;

            txtUpperLoadFactor.Text = DefaultUpperLoadFactor.ToString("0.00");
            txtUpperLoadFactor.ForeColor = Color.Gray;
            txtUpperLoadFactor.Tag = "placeholder";
            txtUpperLoadFactor.GotFocus += Txt_GotFocus;
            txtUpperLoadFactor.LostFocus += Txt_LostFocus;

            txtLowerLoadFactor.Text = DefaultLowerLoadFactor.ToString("0.00");
            txtLowerLoadFactor.ForeColor = Color.Gray;
            txtLowerLoadFactor.Tag = "placeholder";
            txtLowerLoadFactor.GotFocus += Txt_GotFocus;
            txtLowerLoadFactor.LostFocus += Txt_LostFocus;

            // Подписка на изменение текста для активации кнопки
            txtInitialSize.TextChanged += (s, e) => UpdateStartButtonState();
            txtMinSize.TextChanged += (s, e) => UpdateStartButtonState();
            txtUpperLoadFactor.TextChanged += (s, e) => UpdateStartButtonState();
            txtLowerLoadFactor.TextChanged += (s, e) => UpdateStartButtonState();
        }

        private void Txt_GotFocus(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            if (tb.Tag?.ToString() == "placeholder")
            {
                tb.Text = "";
                tb.ForeColor = Color.Black;
                tb.Tag = null;
            }
        }

        private void Txt_LostFocus(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            if (string.IsNullOrWhiteSpace(tb.Text))
            {
                // Возвращаем placeholder
                if (tb == txtInitialSize) { tb.Text = DefaultInitialSize.ToString(); }
                else if (tb == txtMinSize) { tb.Text = DefaultMinSize.ToString(); }
                else if (tb == txtUpperLoadFactor) { tb.Text = DefaultUpperLoadFactor.ToString("0.00"); }
                else if (tb == txtLowerLoadFactor) { tb.Text = DefaultLowerLoadFactor.ToString("0.00"); }

                tb.ForeColor = Color.Gray;
                tb.Tag = "placeholder";
            }
            UpdateStartButtonState();
        }

        private void UpdateStartButtonState()
        {
            bool allFilled =
                !string.IsNullOrWhiteSpace(txtInitialSize.Text) && txtInitialSize.Tag?.ToString() != "placeholder" &&
                !string.IsNullOrWhiteSpace(txtMinSize.Text) && txtMinSize.Tag?.ToString() != "placeholder" &&
                !string.IsNullOrWhiteSpace(txtUpperLoadFactor.Text) && txtUpperLoadFactor.Tag?.ToString() != "placeholder" &&
                !string.IsNullOrWhiteSpace(txtLowerLoadFactor.Text) && txtLowerLoadFactor.Tag?.ToString() != "placeholder";

            // Дополнительная валидация значений
            if (allFilled)
            {
                if (!int.TryParse(txtInitialSize.Text, out int initSize) || initSize < 1) allFilled = false;
                if (!int.TryParse(txtMinSize.Text, out int minSize) || minSize < 1) allFilled = false;

                if (!double.TryParse(txtUpperLoadFactor.Text.Replace('.', ','), out double upperLf) || upperLf <= 0 || upperLf >= 1) allFilled = false;
                if (!double.TryParse(txtLowerLoadFactor.Text.Replace('.', ','), out double lowerLf) || lowerLf <= 0 || lowerLf >= 1) allFilled = false;

                // Проверка логичности: lowerLf < upperLf
                if (allFilled)
                {
                    double upper = double.Parse(txtUpperLoadFactor.Text.Replace('.', ','));
                    double lower = double.Parse(txtLowerLoadFactor.Text.Replace('.', ','));

                    if (lower >= upper)
                    {
                        allFilled = false;
                    }

                    if (minSize > initSize)
                    {
                        allFilled = false;
                    }
                }
            }

            btnStart.Enabled = allFilled;

            // Визуальная обратная связь
            if (allFilled)
            {
                btnStart.BackColor = Color.SteelBlue;
                btnStart.ForeColor = Color.White;
            }
            else
            {
                btnStart.BackColor = Color.LightGray;
                btnStart.ForeColor = Color.Gray;
            }
        }

        private void BtnStart_Click(object sender, EventArgs e)
        {
            // Парсим значения
            if (!int.TryParse(txtInitialSize.Text, out int initialSize))
            {
                MessageBox.Show("Некорректный начальный размер", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(txtMinSize.Text, out int minSize))
            {
                MessageBox.Show("Некорректный минимальный размер", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!double.TryParse(txtUpperLoadFactor.Text.Replace('.', ','), out double upperLoadFactor))
            {
                MessageBox.Show("Некорректный верхний коэффициент загрузки", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!double.TryParse(txtLowerLoadFactor.Text.Replace('.', ','), out double lowerLoadFactor))
            {
                MessageBox.Show("Некорректный нижний коэффициент загрузки", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Валидация
            if (lowerLoadFactor >= upperLoadFactor)
            {
                MessageBox.Show("Нижний коэффициент загрузки должен быть меньше верхнего",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (minSize > initialSize)
            {
                MessageBox.Show("Минимальный размер должен быть меньше или равен начального",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Передаем параметры в главную форму
            Form1 mainForm = new Form1(initialSize, minSize, upperLoadFactor, lowerLoadFactor);
            mainForm.Show();
            this.Hide();
        }

        // Публичные свойства для получения значений
        public int InitialSize => int.TryParse(txtInitialSize.Text, out int v) ? v : DefaultInitialSize;
        public int MinSize => int.TryParse(txtMinSize.Text, out int v) ? v : DefaultMinSize;
        public double UpperLoadFactor => double.TryParse(txtUpperLoadFactor.Text.Replace('.', ','), out double v) ? v : DefaultUpperLoadFactor;
        public double LowerLoadFactor => double.TryParse(txtLowerLoadFactor.Text.Replace('.', ','), out double v) ? v : DefaultLowerLoadFactor;
    }
}