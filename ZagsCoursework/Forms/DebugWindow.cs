using System;
using System.Drawing;
using System.Windows.Forms;
using ZagsCoursework.DataStructures;
using ColorAlias = System.Drawing.Color; 


namespace ZagsCoursework
{
    public class DebugWindow : Form
    {
        private SplitContainer splitContainer;
        private DataGridView dgvHashTable;
        private TextBox txtTree;
        private Label lblHashTable;
        private Label lblTree;
        private Panel pnlSwitcher;
        private Button btnDictionary;
        private Button btnReport;
        private Label lblTreeTitle;
        private string _numberTreeText;
        private string _dateTreeText;
        private bool _showNumberTree = true; // true = КЧ №1 (по номеру), false = КЧ №2 (по дате)

        // Данные для отображения
        private HashTable<int> _hashTable;
        private string _employeeTreeText;
        private bool _showDateTree = true; // true = справочник, false = отчет

        public DebugWindow()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.splitContainer = new SplitContainer();
            this.dgvHashTable = new DataGridView();
            this.txtTree = new TextBox();
            this.lblHashTable = new Label();
            this.lblTree = new Label();
            this.pnlSwitcher = new Panel();
            this.btnDictionary = new Button();
            this.btnReport = new Button();
            this.lblTreeTitle = new Label();

            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).BeginInit();
            this.splitContainer.Panel1.SuspendLayout();
            this.splitContainer.Panel2.SuspendLayout();
            this.splitContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHashTable)).BeginInit();
            this.pnlSwitcher.SuspendLayout();
            this.SuspendLayout();

            // splitContainer
            this.splitContainer.Dock = DockStyle.Fill;
            this.splitContainer.Location = new Point(0, 0);
            this.splitContainer.Name = "splitContainer";
            this.splitContainer.Orientation = Orientation.Horizontal;
            this.splitContainer.Size = new Size(900, 700);
            this.splitContainer.SplitterDistance = 400;
            this.splitContainer.TabIndex = 0;

            // lblHashTable
            lblHashTable.Text = "Хеш-таблица (Справочник 1: Заявление)";
            lblHashTable.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            lblHashTable.Dock = DockStyle.Top;
            lblHashTable.Height = 25;
            lblHashTable.TextAlign = ContentAlignment.MiddleLeft;
            lblHashTable.Padding = new Padding(5, 0, 0, 0);

            // dgvHashTable — таблица для ХТ
            this.dgvHashTable.AllowUserToAddRows = false;
            this.dgvHashTable.AllowUserToDeleteRows = false;
            this.dgvHashTable.ReadOnly = true;
            this.dgvHashTable.Dock = DockStyle.Fill;
            this.dgvHashTable.Location = new Point(0, 0);
            this.dgvHashTable.Name = "dgvHashTable";
            this.dgvHashTable.Size = new Size(900, 375);
            this.dgvHashTable.TabIndex = 0;
            this.dgvHashTable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvHashTable.RowHeadersVisible = false;
            this.dgvHashTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHashTable.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.LightGray;
            this.dgvHashTable.BackgroundColor = System.Drawing.Color.White;
            this.dgvHashTable.GridColor = System.Drawing.Color.DarkGray;
            this.dgvHashTable.EnableHeadersVisualStyles = false;
            this.dgvHashTable.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.SteelBlue;
            this.dgvHashTable.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvHashTable.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            this.dgvHashTable.ColumnHeadersHeight = 30;

            // lblTreeTitle — заголовок для дерева (меняется при переключении)
            lblTreeTitle.Text = "Красно-чёрное дерево по номеру (Справочник 2: Регистрация)";
            lblTreeTitle.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            lblTreeTitle.Dock = DockStyle.Top;
            lblTreeTitle.Height = 25;
            lblTreeTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblTreeTitle.Padding = new Padding(5, 0, 0, 0);

            // pnlSwitcher — панель с кнопками переключения
            pnlSwitcher.Dock = DockStyle.Top;
            pnlSwitcher.Height = 40;
            pnlSwitcher.BackColor = System.Drawing.Color.LightSteelBlue;

            btnDictionary.Text = "Справочник (по №)";
            btnDictionary.Dock = DockStyle.Left;
            btnDictionary.Width = 200;
            btnDictionary.Height = 35;
            btnDictionary.FlatStyle = FlatStyle.Flat;
            btnDictionary.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            btnDictionary.BackColor = System.Drawing.Color.SteelBlue;
            btnDictionary.ForeColor = System.Drawing.Color.White;
            btnDictionary.FlatAppearance.BorderSize = 0;
            btnDictionary.Click += BtnDictionary_Click;

            btnReport.Text = " Отчет (по сотруднику)";
            btnReport.Dock = DockStyle.Left;
            btnReport.Width = 200;
            btnReport.Height = 35;
            btnReport.FlatStyle = FlatStyle.Flat;
            btnReport.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            btnReport.BackColor = System.Drawing.Color.Gray;
            btnReport.ForeColor = System.Drawing.Color.White;
            btnReport.FlatAppearance.BorderSize = 0;
            btnReport.Click += BtnReport_Click;

            pnlSwitcher.Controls.Add(btnReport);
            pnlSwitcher.Controls.Add(btnDictionary);

            // txtTree
            this.txtTree.Dock = DockStyle.Fill;
            this.txtTree.Location = new Point(0, 0);
            this.txtTree.Multiline = true;
            this.txtTree.Name = "txtTree";
            this.txtTree.ReadOnly = true;
            this.txtTree.ScrollBars = ScrollBars.Both;
            this.txtTree.Size = new Size(900, 256);
            this.txtTree.TabIndex = 0;
            this.txtTree.Font = new Font("Consolas", 10F);
            this.txtTree.WordWrap = false;
            this.txtTree.BackColor = System.Drawing.Color.WhiteSmoke;

            // DebugWindow
            this.ClientSize = new Size(900, 722);
            this.Controls.Add(this.splitContainer);
            this.Name = "DebugWindow";
            this.Text = "Окно отладки - Структуры данных";
            this.WindowState = FormWindowState.Maximized;

            // Верхняя панель: заголовок + таблица ХТ
            this.splitContainer.Panel1.Controls.Add(this.dgvHashTable);
            this.splitContainer.Panel1.Controls.Add(this.lblHashTable);

            // Нижняя панель: переключатель + заголовок дерева + текст
            this.splitContainer.Panel2.Controls.Add(this.txtTree);
            this.splitContainer.Panel2.Controls.Add(this.lblTreeTitle);
            this.splitContainer.Panel2.Controls.Add(this.pnlSwitcher);

            this.splitContainer.Panel1.ResumeLayout(false);
            this.splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).EndInit();
            this.splitContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHashTable)).EndInit();
            this.pnlSwitcher.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        // Переключение на дерево по дате (Справочник)
        private void BtnDictionary_Click(object sender, EventArgs e)
        {
            _showNumberTree = true;
            btnDictionary.BackColor = System.Drawing.Color.SteelBlue;
            btnReport.BackColor = System.Drawing.Color.Gray;
            lblTreeTitle.Text = "КЧ №1: по Номеру (Справочник 2: Регистрация)";
            txtTree.Text = _numberTreeText ?? "(дерево пусто)";
        }

        // Переключение на дерево по сотруднику (Отчет)
        private void BtnReport_Click(object sender, EventArgs e)
        {
            _showNumberTree = false;
            btnReport.BackColor = System.Drawing.Color.SteelBlue;
            btnDictionary.BackColor = System.Drawing.Color.Gray;
            lblTreeTitle.Text = "КЧ №2: по сотруднику (для Отчета)";
            txtTree.Text = _dateTreeText ?? "(дерево пусто)";
        }

        // Установка данных ХТ в виде таблицы
        // Установка данных ХТ в виде таблицы
        // Установка данных ХТ в виде таблицы
        public void SetHashTableData(HashTable<int> hashTable)
        {
            _hashTable = hashTable;
            dgvHashTable.Columns.Clear();

            // Создаем колонки
            dgvHashTable.Columns.Add("Index", "Индекс");
            dgvHashTable.Columns.Add("Status", "Статус");
            dgvHashTable.Columns.Add("Key", "Ключ (Номер акта)");
            dgvHashTable.Columns.Add("Value", "Значение (Индекс в массиве)");
            dgvHashTable.Columns.Add("PrimaryHash", "Первичный хеш");
            dgvHashTable.Columns.Add("SecondaryHash", "Вторичный хеш");

            // Устанавливаем ширину колонок
            dgvHashTable.Columns["Index"].Width = 70;
            dgvHashTable.Columns["Status"].Width = 70;
            dgvHashTable.Columns["Key"].Width = 150;
            dgvHashTable.Columns["Value"].Width = 150;
            dgvHashTable.Columns["PrimaryHash"].Width = 120;
            dgvHashTable.Columns["SecondaryHash"].Width = 120;

            dgvHashTable.Rows.Clear();

            var cells = hashTable.GetCells();
            int capacity = hashTable.GetCapacity();

            for (int i = 0; i < capacity; i++)
            {
                if (cells[i].Status == CellStatus.Empty)
                {
                    dgvHashTable.Rows.Add(i, "0 (пусто)", "-", "-", "-", "-");
                }
                else
                {
                    // Вычисляем первичный хеш
                    double A = 0.6180339887;
                    long k = cells[i].Key;
                    double fractional = (k * A) - Math.Floor(k * A);
                    int primaryHash = (int)(capacity * fractional);

                    // Определяем вторичный хеш
                    string secondaryHash;
                    if (i == primaryHash)
                    {
                        // Элемент на своей родной позиции — коллизии не было
                        secondaryHash = "-";
                    }
                    else
                    {
                        // Элемент сдвинут из-за коллизии — показываем, где он оказался
                        secondaryHash = i.ToString();
                    }

                    dgvHashTable.Rows.Add(
                        i,
                        "1 (занято)",
                        cells[i].Key,
                        cells[i].Value,
                        primaryHash,
                        secondaryHash
                    );
                }
            }

            // Обновляем заголовок с информацией
            lblHashTable.Text = $"Хеш-таблица (Справочник 1: Заявление) — Размер: {capacity}, Заполнено: {hashTable.GetSize()}, Загрузка: {(double)hashTable.GetSize() / capacity:F2}";
        }

        // Установка текстов деревьев
        public void SetTreeTexts(string numberTreeText, string dateTreeText)
        {
            _numberTreeText = numberTreeText;
            _dateTreeText = dateTreeText;

            // Показываем то дерево, которое сейчас активно
            if (_showNumberTree)
            {
                txtTree.Text = _numberTreeText ?? "(дерево пусто)";
            }
            else
            {
                txtTree.Text = _dateTreeText ?? "(дерево пусто)";
            }
        }

        // Устаревший метод (для совместимости)
        public void SetDebugText(string hashTableText, string treeText)
        {
            txtTree.Text = treeText;
        }
    }
}