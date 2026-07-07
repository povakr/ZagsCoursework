using System;
using System.Drawing;
using System.Windows.Forms;
using ZagsCoursework.DataStructures;
using ZagsCoursework.Models;
using ZagsCoursework.Services;

namespace ZagsCoursework.Forms
{
    public partial class Form1 : Form
    {
        private StatementManager _stmtManager;
        private RegistrationManager _regManager;
        private DebugWindow _debugWindow;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblStatus;
        private SplitContainer splitContainer1;
        private DataGridView dgvStatements;
        private DataGridView dgvRegistrations;
        private ContextMenuStrip cmsStatements;
        private ContextMenuStrip cmsRegistrations;
        private Label lblStmtTitle;
        private Label lblRegTitle;

        // Пункты меню для Заявлений
        private ToolStripMenuItem miLoadStatements;
        private ToolStripMenuItem miSaveStatements;
        private ToolStripMenuItem miAddStatement;
        private ToolStripMenuItem miDeleteStatement;
        private ToolStripMenuItem miSearchStatement;
        private ToolStripMenuItem miResetSearchStatement;
        private ToolStripMenuItem miDebugHT;

        // Пункты меню для Регистраций
        private ToolStripMenuItem miLoadRegistrations;
        private ToolStripMenuItem miSaveRegistrations;
        private ToolStripMenuItem miAddRegistration;
        private ToolStripMenuItem miDeleteRegistration;
        private ToolStripMenuItem miSearchRegistration;
        private ToolStripMenuItem miResetSearchRegistration;
        private ToolStripMenuItem miReport;
        private ToolStripMenuItem miDebugTree;



        private int _htInitialSize;
        private int _htMinSize;
        private double _htUpperLoadFactor;
        private double _htLowerLoadFactor;


        // Новый конструктор с параметрами
        // Новый конструктор с параметрами
        public Form1(int initialSize, int minSize, double upperLoadFactor, double lowerLoadFactor)
        {
            InitializeComponent();

            // Сохраняем параметры
            _htInitialSize = initialSize;
            _htMinSize = minSize;
            _htUpperLoadFactor = upperLoadFactor;
            _htLowerLoadFactor = lowerLoadFactor;

            // Создаем менеджеры с переданными параметрами
            _stmtManager = new StatementManager(_htInitialSize, _htMinSize, _htUpperLoadFactor, _htLowerLoadFactor);
            _regManager = new RegistrationManager();

            _regManager.SetStatementManager(_stmtManager);

            SetupGrids();

            _debugWindow = new DebugWindow();

            // Отображаем параметры в заголовке
            this.Text = $"ЗАГС - Информационная система [ХТ: размер={_htInitialSize}, мин={_htMinSize}, верх.коэф={_htUpperLoadFactor:F2}, ниж.коэф={_htLowerLoadFactor:F2}]";
        }

        // Старый конструктор (оставьте для совместимости, но сделайте private)
        private Form1() : this(17, 17, 0.75, 0.25)
        {
        }

        private void InitializeComponent()
        {
            splitContainer1 = new SplitContainer();
            dgvStatements = new DataGridView();
            dgvRegistrations = new DataGridView();
            cmsStatements = new ContextMenuStrip();
            cmsRegistrations = new ContextMenuStrip();
            statusStrip1 = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            lblStmtTitle = new Label();
            lblRegTitle = new Label();

            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStatements).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvRegistrations).BeginInit();
            statusStrip1.SuspendLayout();
            SuspendLayout();

            // splitContainer1
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            splitContainer1.Size = new Size(1000, 700);
            splitContainer1.SplitterDistance = 350;
            splitContainer1.TabIndex = 0;

            // lblStmtTitle (заголовок над верхней таблицей)
            lblStmtTitle.Text = "Справочник 1: Заявление (Хеш-таблица)";
            lblStmtTitle.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            lblStmtTitle.Dock = DockStyle.Top;
            lblStmtTitle.Height = 25;
            lblStmtTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblStmtTitle.Padding = new Padding(5, 0, 0, 0);

            // lblRegTitle (заголовок над нижней таблицей)
            lblRegTitle.Text = "Справочник 2: Регистрация (Красно-черное дерево)";
            lblRegTitle.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            lblRegTitle.Dock = DockStyle.Top;
            lblRegTitle.Height = 25;
            lblRegTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblRegTitle.Padding = new Padding(5, 0, 0, 0);

            // dgvStatements
            dgvStatements.AllowUserToAddRows = false;
            dgvStatements.AllowUserToDeleteRows = false;
            dgvStatements.ReadOnly = true;
            dgvStatements.Dock = DockStyle.Fill;
            dgvStatements.Location = new Point(0, 0);
            dgvStatements.Name = "dgvStatements";
            dgvStatements.Size = new Size(1000, 350);
            dgvStatements.TabIndex = 0;
            dgvStatements.ContextMenuStrip = cmsStatements;
            dgvStatements.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStatements.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStatements.RowHeadersVisible = false;

            // dgvRegistrations
            dgvRegistrations.AllowUserToAddRows = false;
            dgvRegistrations.AllowUserToDeleteRows = false;
            dgvRegistrations.ReadOnly = true;
            dgvRegistrations.Dock = DockStyle.Fill;
            dgvRegistrations.Location = new Point(0, 0);
            dgvRegistrations.Name = "dgvRegistrations";
            dgvRegistrations.Size = new Size(1000, 346);
            dgvRegistrations.TabIndex = 0;
            dgvRegistrations.ContextMenuStrip = cmsRegistrations;
            dgvRegistrations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRegistrations.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRegistrations.RowHeadersVisible = false;

            // cmsStatements
            miLoadStatements = new ToolStripMenuItem("Загрузить из файла");
            miSaveStatements = new ToolStripMenuItem("Сохранить в файл");
            miAddStatement = new ToolStripMenuItem("Добавить запись");
            miDeleteStatement = new ToolStripMenuItem("Удалить запись");
            miSearchStatement = new ToolStripMenuItem("Поиск по номеру");
            miResetSearchStatement = new ToolStripMenuItem("Сбросить поиск");
            miDebugHT = new ToolStripMenuItem("Отладка: Печать ХТ");

            cmsStatements.Items.AddRange(new ToolStripItem[] {
                miLoadStatements,
                miSaveStatements,
                new ToolStripSeparator(),
                miAddStatement,
                miDeleteStatement,
                miSearchStatement,
                miResetSearchStatement,
                new ToolStripSeparator(),
                miDebugHT
            });

            miLoadStatements.Click += new EventHandler(miLoadStatements_Click);
            miSaveStatements.Click += new EventHandler(miSaveStatements_Click);
            miAddStatement.Click += new EventHandler(miAddStatement_Click);
            miDeleteStatement.Click += new EventHandler(miDeleteStatement_Click);
            miSearchStatement.Click += new EventHandler(miSearchStatement_Click);
            miResetSearchStatement.Click += new EventHandler(miResetSearchStatement_Click);
            miDebugHT.Click += new EventHandler(miDebugHT_Click);

            // cmsRegistrations
            miLoadRegistrations = new ToolStripMenuItem("Загрузить из файла");
            miSaveRegistrations = new ToolStripMenuItem("Сохранить в файл");
            miAddRegistration = new ToolStripMenuItem("Добавить запись");
            miDeleteRegistration = new ToolStripMenuItem("Удалить запись");
            miSearchRegistration = new ToolStripMenuItem("Поиск по номеру");
            miResetSearchRegistration = new ToolStripMenuItem("Сбросить поиск");
            miReport = new ToolStripMenuItem("Сформировать отчет");
            miDebugTree = new ToolStripMenuItem("Отладка: Печать Дерева");

            cmsRegistrations.Items.AddRange(new ToolStripItem[] {
                miLoadRegistrations,
                miSaveRegistrations,
                new ToolStripSeparator(),
                miAddRegistration,
                miDeleteRegistration,
                miSearchRegistration,
                miResetSearchRegistration,
                miReport,
                new ToolStripSeparator(),
                miDebugTree
            });

            miLoadRegistrations.Click += new EventHandler(miLoadRegistrations_Click);
            miSaveRegistrations.Click += new EventHandler(miSaveRegistrations_Click);
            miAddRegistration.Click += new EventHandler(miAddRegistration_Click);
            miDeleteRegistration.Click += new EventHandler(miDeleteRegistration_Click);
            miSearchRegistration.Click += new EventHandler(miSearchRegistration_Click);
            miResetSearchRegistration.Click += new EventHandler(miResetSearchRegistration_Click);
            miReport.Click += new EventHandler(miReport_Click);
            miDebugTree.Click += new EventHandler(miDebugTree_Click);

            // statusStrip1
            statusStrip1.Items.AddRange(new ToolStripItem[] {
                lblStatus
            });
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(985, 17);
            lblStatus.Spring = true;
            lblStatus.Text = "Готов к работе";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;

            // Form1
            ClientSize = new Size(1000, 722);
            Controls.Add(splitContainer1);
            Controls.Add(statusStrip1);
            Name = "Form1";
            Text = "ЗАГС - Информационная система";
            WindowState = FormWindowState.Maximized;

            // Добавляем заголовки и таблицы в панели сплиттера
            splitContainer1.Panel1.Controls.Add(dgvStatements);
            splitContainer1.Panel1.Controls.Add(lblStmtTitle);
            splitContainer1.Panel2.Controls.Add(dgvRegistrations);
            splitContainer1.Panel2.Controls.Add(lblRegTitle);

            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvStatements).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvRegistrations).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private void SetupGrids()
        {
            dgvStatements.Columns.Add("ActNumber", "Номер акта");
            dgvStatements.Columns.Add("Groom", "Жених");
            dgvStatements.Columns.Add("Bride", "Невеста");
            dgvStatements.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.LightGray;

            dgvRegistrations.Columns.Add("ActNumber", "Номер акта");
            dgvRegistrations.Columns.Add("RegDate", "Дата");
            dgvRegistrations.Columns.Add("ServiceType", "Вид услуг");
            dgvRegistrations.Columns.Add("Employee", "Сотрудник");
            dgvRegistrations.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.LightGray;
        }

        private void RefreshStatementsGrid()
        {
            dgvStatements.Rows.Clear();
            var stmts = _stmtManager.GetAllStatements();
            for (int i = 0; i < stmts.Count; i++)
            {
                var s = stmts[i];
                dgvStatements.Rows.Add(s.ActNumber, s.Groom.ToString(), s.Bride.ToString());
            }
        }

        private void RefreshRegistrationsGrid()
        {
            dgvRegistrations.Rows.Clear();
            var regs = _regManager.GetAllRegistrations();
            for (int i = 0; i < regs.Count; i++)
            {
                var r = regs[i];
                dgvRegistrations.Rows.Add(r.ActNumber, r.RegDate.ToString(), r.ServiceType, r.Employee.ToString());
            }
        }

        private void SetStatus(string message)
        {
            lblStatus.Text = message;
        }

        private void miLoadStatements_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog { Filter = "CSV файлы|*.csv|Текстовые файлы|*.txt" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    if (_stmtManager.LoadFromFile(ofd.FileName, out string err))
                    {
                        RefreshStatementsGrid();
                        SetStatus($"Загружено заявлений: {_stmtManager.GetAllStatements().Count}");
                    }
                    else MessageBox.Show(err, "Ошибка загрузки", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void miSaveStatements_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog { Filter = "CSV файлы|*.csv" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    if (_stmtManager.SaveToFile(sfd.FileName, out string err))
                        SetStatus("Заявления сохранены.");
                    else MessageBox.Show(err, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void miAddStatement_Click(object sender, EventArgs e)
        {
            using (var addForm = new StatementAddForm())
            {
                if (addForm.ShowDialog(this) == DialogResult.OK)
                {
                    int actNumber = addForm.GetActNumber();
                    if (actNumber < 1) { MessageBox.Show("Некорректный номер акта"); return; }

                    if (!FIO.TryParse(addForm.GetGroom(), out FIO groom))
                    { MessageBox.Show("Некорректное ФИО жениха"); return; }

                    if (!FIO.TryParse(addForm.GetBride(), out FIO bride))
                    { MessageBox.Show("Некорректное ФИО невесты"); return; }

                    if (_stmtManager.AddStatement(actNumber, groom, bride, out string err))
                    {
                        RefreshStatementsGrid();
                        SetStatus("Заявление добавлено.");
                    }
                    else MessageBox.Show(err, "Ошибка добавления", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void miDeleteStatement_Click(object sender, EventArgs e)
        {
            if (dgvStatements.CurrentRow == null) return;
            int rowIndex = dgvStatements.CurrentRow.Index;

            var stmts = _stmtManager.GetAllStatements();
            if (rowIndex >= stmts.Count) return;

            Statement statementToDelete = stmts[rowIndex];

            var regs = _regManager.GetAllRegistrations();
            for (int i = 0; i < regs.Count; i++)
            {
                if (regs[i].ActNumber == statementToDelete.ActNumber)
                {
                    MessageBox.Show(
                        $"Нарушение целостности: Невозможно удалить заявление №{statementToDelete.ActNumber}, " +
                        $"так как существует регистрация, ссылающаяся на это заявление.\n\n" +
                        "Сначала удалите соответствующую регистрацию.",
                        "Ошибка удаления",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                    return;
                }
            }

            if (_stmtManager.RemoveStatement(rowIndex, out string err))
            {
                RefreshStatementsGrid();
                SetStatus("Заявление удалено.");
            }
            else
            {
                MessageBox.Show(err, "Ошибка удаления", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void miSearchStatement_Click(object sender, EventArgs e)
        {
            string numberStr = InputDialog.Show("Поиск", "Введите Номер акта для поиска:");

            if (string.IsNullOrEmpty(numberStr)) return;

            if (!int.TryParse(numberStr, out int actNumber))
            {
                MessageBox.Show("Некорректный номер акта");
                return;
            }

            if (_stmtManager.SearchByNumber(actNumber, out Statement result, out int steps))
            {
                dgvStatements.Rows.Clear();
                dgvStatements.Rows.Add(result.ActNumber, result.Groom.ToString(), result.Bride.ToString());
                SetStatus($"Поиск завершен. Найдено записей: 1. Шагов поиска: {steps}");
            }
            else
            {
                dgvStatements.Rows.Clear();
                SetStatus($"Поиск завершен. Запись не найдена. Шагов поиска: {steps}");
            }
        }

        private void miResetSearchStatement_Click(object sender, EventArgs e)
        {
            RefreshStatementsGrid();
            SetStatus("Поиск сброшен. Отображаются все заявления.");
        }

        private void miDebugHT_Click(object sender, EventArgs e)
        {
            if (_debugWindow == null || _debugWindow.IsDisposed)
                _debugWindow = new DebugWindow();

            _debugWindow.SetHashTableData(_stmtManager.GetHashTable());

            string actNumberTreeText = "" + _regManager.PrintActNumberTree();
            string employeeTreeText = "" + _regManager.PrintEmployeeTree();
            _debugWindow.SetTreeTexts(actNumberTreeText, employeeTreeText);

            _debugWindow.Show();
            _debugWindow.BringToFront();
        }

        private void miLoadRegistrations_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog { Filter = "CSV файлы|*.csv|Текстовые файлы|*.txt" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    if (_regManager.LoadFromFile(ofd.FileName, _stmtManager, out string err))
                    {
                        RefreshRegistrationsGrid();
                        SetStatus($"Загружено регистраций: {_regManager.GetAllRegistrations().Count}");
                    }
                    else MessageBox.Show(err, "Ошибка загрузки", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void miSaveRegistrations_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog { Filter = "CSV файлы|*.csv" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    if (_regManager.SaveToFile(sfd.FileName, out string err))
                        SetStatus("Регистрации сохранены.");
                    else MessageBox.Show(err, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void miAddRegistration_Click(object sender, EventArgs e)
        {
            using (var addForm = new RegistrationAddForm())
            {
                if (addForm.ShowDialog(this) == DialogResult.OK)
                {
                    int actNumber = addForm.GetActNumber();
                    if (actNumber < 1)
                    {
                        MessageBox.Show("Некорректный номер акта (должен быть от 1 до 999999)",
                            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (!_stmtManager.SearchByNumber(actNumber, out _, out _))
                    {
                        MessageBox.Show($"Нарушение целостности: Заявление с номером акта {actNumber} не найдено.",
                            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (!Date.TryParse(addForm.GetDate(), out Date regDate))
                    {
                        MessageBox.Show("Некорректная дата (формат: 14 январь 2024)",
                            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    string serviceType = addForm.GetServiceType();
                    if (!DataValidator.IsValidServiceType(serviceType))
                    {
                        MessageBox.Show("Некорректный вид услуг",
                            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (!FIO.TryParseEmployee(addForm.GetEmployee(), out FIO employee))
                    {
                        MessageBox.Show("Некорректное ФИО сотрудника",
                            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (_regManager.AddRegistration(actNumber, regDate, serviceType, employee, out string err))
                    {
                        RefreshRegistrationsGrid();
                        SetStatus($"Регистрация добавлена.");
                    }
                    else
                    {
                        MessageBox.Show(err, "Ошибка добавления", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void miDeleteRegistration_Click(object sender, EventArgs e)
        {
            if (dgvRegistrations.CurrentRow == null) return;
            int rowIndex = dgvRegistrations.CurrentRow.Index;

            if (_regManager.RemoveRegistration(rowIndex, out string err))
            {
                RefreshRegistrationsGrid();
                SetStatus("Регистрация удалена.");
            }
            else MessageBox.Show(err, "Ошибка удаления", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void miSearchRegistration_Click(object sender, EventArgs e)
        {
            string numberStr = InputDialog.Show("Поиск", "Введите Номер акта:");

            if (string.IsNullOrEmpty(numberStr)) return;

            if (!int.TryParse(numberStr, out int actNumber))
            {
                MessageBox.Show("Некорректный номер акта");
                return;
            }

            if (_regManager.SearchByActNumberWithSteps(actNumber, out Registration result, out int steps))
            {
                dgvRegistrations.Rows.Clear();
                dgvRegistrations.Rows.Add(result.ActNumber, result.RegDate.ToString(), result.ServiceType, result.Employee.ToString());
                SetStatus($"Поиск завершен. Найдено записей: 1. Шагов поиска: {steps}");
            }
            else
            {
                dgvRegistrations.Rows.Clear();
                SetStatus($"Поиск завершен. Запись не найдена. Шагов поиска: {steps}");
            }
        }

        private void miResetSearchRegistration_Click(object sender, EventArgs e)
        {
            RefreshRegistrationsGrid();
            SetStatus("Поиск сброшен. Отображаются все регистрации.");
        }

        private void miReport_Click(object sender, EventArgs e)
        {
            using (var reportForm = new ReportForm())
            {
                if (reportForm.ShowDialog(this) == DialogResult.OK)
                {
                    // 1. Парсим ФИО Сотрудника
                    string employeeStr = reportForm.GetEmployee();
                    if (string.IsNullOrEmpty(employeeStr))
                    {
                        MessageBox.Show("Некорректное ФИО Сотрудника", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (!FIO.TryParseEmployee(employeeStr, out FIO employee))
                    {
                        MessageBox.Show("Некорректное ФИО Сотрудника (формат: Фамилия Имя Отчество)", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // 2. Парсим ФИО Невесты
                    string brideStr = reportForm.GetBride();
                    if (string.IsNullOrEmpty(brideStr))
                    {
                        MessageBox.Show("Некорректное ФИО Невесты", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (!FIO.TryParse(brideStr, out FIO bride))
                    {
                        MessageBox.Show("Некорректное ФИО Невесты (формат: Фамилия Имя Отчество)", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // 3. Парсим даты периода
                    string startDateStr = reportForm.GetStartDate();
                    if (string.IsNullOrEmpty(startDateStr))
                    {
                        MessageBox.Show("Некорректная дата начала периода", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (!Date.TryParse(startDateStr, out Date startDate))
                    {
                        MessageBox.Show("Некорректная дата начала периода (формат: 01 январь 2024)", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    string endDateStr = reportForm.GetEndDate();
                    if (string.IsNullOrEmpty(endDateStr))
                    {
                        MessageBox.Show("Некорректная дата окончания периода", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (!Date.TryParse(endDateStr, out Date endDate))
                    {
                        MessageBox.Show("Некорректная дата окончания периода (формат: 31 декабрь 2024)", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // 4. Формируем отчет (3 фильтра: Сотрудник + Невеста + Период)
                    var report = _regManager.GetReport(employee, bride, startDate, endDate, out string err);

                    if (!string.IsNullOrEmpty(err))
                    {
                        MessageBox.Show(err, "Ошибка формирования отчета", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // 5. Отображаем результаты
                    if (report.Count == 0)
                    {
                        MessageBox.Show("Записи не найдены", "Отчет", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        SetStatus("Отчет сформирован. Найдено записей: 0");
                        return;
                    }

                    ShowReportForm(report, employee, bride, startDate, endDate);
                    SetStatus($"Отчет сформирован. Найдено записей: {report.Count}");
                }
            }
        }

        // Метод для отображения отчета в отдельном окне
        // Метод для отображения отчета в отдельном окне
        private void ShowReportForm(StaticArray<Registration> report, FIO employee, FIO bride, Date startDate, Date endDate)
        {
            Form reportWindow = new Form();
            reportWindow.Text = $"Отчет: Сотрудник = {employee}, Невеста = {bride}, Период: {startDate} - {endDate}";
            reportWindow.Size = new Size(1000, 500);
            reportWindow.StartPosition = FormStartPosition.CenterParent;

            DataGridView dgvReport = new DataGridView();
            dgvReport.Dock = DockStyle.Fill;
            dgvReport.ReadOnly = true;
            dgvReport.AllowUserToAddRows = false;
            dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReport.RowHeadersVisible = false;
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReport.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.LightGray;

            dgvReport.Columns.Add("ActNumber", "Номер акта");
            dgvReport.Columns.Add("RegDate", "Дата");
            dgvReport.Columns.Add("ServiceType", "Вид услуг");
            dgvReport.Columns.Add("Employee", "Сотрудник");
            dgvReport.Columns.Add("Groom", "Жених");
            dgvReport.Columns.Add("Bride", "Невеста");

            for (int i = 0; i < report.Count; i++)
            {
                Registration reg = report[i];

                string groom = "";
                string brideName = "";

                if (_stmtManager.SearchByNumber(reg.ActNumber, out Statement stmt, out _))
                {
                    groom = stmt.Groom.ToString();
                    brideName = stmt.Bride.ToString();
                }

                dgvReport.Rows.Add(reg.ActNumber, reg.RegDate.ToString(), reg.ServiceType, reg.Employee.ToString(), groom, brideName);
            }

            reportWindow.Controls.Add(dgvReport);
            reportWindow.Show();
        }

        private void miDebugTree_Click(object sender, EventArgs e)
        {
            if (_debugWindow == null || _debugWindow.IsDisposed)
                _debugWindow = new DebugWindow();

            _debugWindow.SetHashTableData(_stmtManager.GetHashTable());

            string actNumberTreeText = "" + _regManager.PrintActNumberTree();
            string employeeTreeText = "" + _regManager.PrintEmployeeTree();
            _debugWindow.SetTreeTexts(actNumberTreeText, employeeTreeText);

            _debugWindow.Show();
            _debugWindow.BringToFront();
        }
    }

    public static class InputDialog
    {
        public static string Show(string title, string prompt)
        {
            Form form = new Form()
            {
                Width = 400,
                Height = 150,
                Text = title,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterScreen,
                MaximizeBox = false,
                MinimizeBox = false
            };
            Label label = new Label() { Left = 10, Top = 10, Text = prompt, Width = 380 };
            TextBox textBox = new TextBox() { Left = 10, Top = 35, Width = 360 };
            Button confirmation = new Button() { Text = "ОК", Left = 200, Width = 80, Top = 70, DialogResult = DialogResult.OK };
            Button cancel = new Button() { Text = "Отмена", Left = 290, Width = 80, Top = 70, DialogResult = DialogResult.Cancel };

            confirmation.Click += (s, e) => { form.DialogResult = DialogResult.OK; form.Close(); };
            cancel.Click += (s, e) => { form.DialogResult = DialogResult.Cancel; form.Close(); };

            form.Controls.Add(label);
            form.Controls.Add(textBox);
            form.Controls.Add(confirmation);
            form.Controls.Add(cancel);
            form.AcceptButton = confirmation;
            form.CancelButton = cancel;

            return form.ShowDialog() == DialogResult.OK ? textBox.Text.Trim() : null;
        }
    }
}