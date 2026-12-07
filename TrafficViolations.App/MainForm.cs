using Lab3;

namespace TrafficViolations.App;

/// <summary>Головна форма: список порушень ПДР.</summary>
public class MainForm : Form
{
    private readonly DbManager _db = DbManager.Instance;
    private readonly Logger _logger = Logger.Instance;

    private readonly DataGridView _grid = new();
    private readonly ToolStripTextBox _search = new() { Width = 200 };
    private readonly ToolStripLabel _summary = new();

    private StatisticsForm? _statisticsForm;
    private LogViewerForm? _logForm;

    public MainForm()
    {
        Text = "Облік порушень правил дорожнього руху";
        Width = 1150;
        Height = 600;
        StartPosition = FormStartPosition.CenterScreen;

        var tools = new ToolStrip { GripStyle = ToolStripGripStyle.Hidden };
        tools.Items.Add(new ToolStripButton("➕ Додати", null, (_, _) => AddViolation()));
        tools.Items.Add(new ToolStripButton("✏ Редагувати", null, (_, _) => EditSelected()));
        tools.Items.Add(new ToolStripButton("🗑 Видалити", null, (_, _) => DeleteSelected()));
        tools.Items.Add(new ToolStripButton("💰 Сплачено", null, (_, _) => MarkSelectedPaid()));
        tools.Items.Add(new ToolStripSeparator());
        tools.Items.Add(new ToolStripLabel("Пошук (номер / ПІБ / посвідчення):"));
        tools.Items.Add(_search);
        tools.Items.Add(new ToolStripButton("🔍", null, (_, _) => LoadData(logSearch: true)));
        tools.Items.Add(new ToolStripSeparator());
        tools.Items.Add(new ToolStripButton("📊 Статистика", null, (_, _) => ShowStatistics()));
        tools.Items.Add(new ToolStripButton("📜 Журнал", null, (_, _) => ShowLog()));
        tools.Items.Add(new ToolStripSeparator());
        tools.Items.Add(_summary);

        _search.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter) { LoadData(logSearch: true); e.SuppressKeyPress = true; }
        };

        SetupGrid();

        Controls.Add(_grid);
        Controls.Add(tools);
        Controls.Add(SingletonStatus.Create("Головна форма"));

        // Будь-яка форма змінила дані через DbManager → головна форма оновлюється.
        _db.DataChanged += OnDataChanged;
        FormClosed += (_, _) => _db.DataChanged -= OnDataChanged;

        _logger.Info("Відкрито головну форму");
        LoadData(logSearch: false);
    }

    private void OnDataChanged() => LoadData(logSearch: false);

    private void SetupGrid()
    {
        _grid.Dock = DockStyle.Fill;
        _grid.ReadOnly = true;
        _grid.AllowUserToAddRows = false;
        _grid.AllowUserToDeleteRows = false;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.MultiSelect = false;
        _grid.RowHeadersVisible = false;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.BackgroundColor = SystemColors.Window;

        _grid.Columns.Add("Id", "№");
        _grid.Columns.Add("Date", "Дата і час");
        _grid.Columns.Add("Plate", "Номер авто");
        _grid.Columns.Add("Driver", "Водій");
        _grid.Columns.Add("License", "Посвідчення");
        _grid.Columns.Add("Type", "Порушення");
        _grid.Columns.Add("Location", "Місце");
        _grid.Columns.Add("Fine", "Штраф, грн");
        _grid.Columns.Add("Paid", "Сплачено");
        _grid.Columns.Add("Inspector", "Інспектор");

        _grid.Columns["Id"]!.FillWeight = 30;
        _grid.Columns["Fine"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        _grid.Columns["Paid"]!.FillWeight = 50;

        _grid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) EditSelected(); };
    }

    private void LoadData(bool logSearch)
    {
        string text = _search.Text;
        var list = logSearch || text.Length > 0 ? _db.Search(text) : _db.GetAll();

        _grid.Rows.Clear();
        foreach (var v in list.OrderByDescending(v => v.Date))
        {
            int i = _grid.Rows.Add(v.Id, v.Date.ToString("dd.MM.yyyy HH:mm"), v.CarPlate, v.DriverName,
                v.LicenseNumber, v.Type.GetName(), v.Location, v.Fine.ToString("N2"),
                v.IsPaid ? "так" : "ні", v.Inspector);
            if (!v.IsPaid)
                _grid.Rows[i].DefaultCellStyle.BackColor = Color.MistyRose;
        }

        _summary.Text = $"Записів: {list.Count}, несплачено: {list.Count(v => !v.IsPaid)}";
    }

    private int? SelectedId()
    {
        if (_grid.CurrentRow?.Cells["Id"].Value is int id)
            return id;
        MessageBox.Show("Оберіть запис у таблиці.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        return null;
    }

    private void AddViolation()
    {
        _logger.Info("Користувач відкрив форму додавання порушення");
        using var form = new ViolationEditForm(null);
        form.ShowDialog(this);
    }

    private void EditSelected()
    {
        if (SelectedId() is not int id) return;
        var violation = _db.GetById(id);
        if (violation is null) return;

        _logger.Info($"Користувач відкрив редагування запису #{id}");
        using var form = new ViolationEditForm(violation);
        form.ShowDialog(this);
    }

    private void DeleteSelected()
    {
        if (SelectedId() is not int id) return;
        if (MessageBox.Show($"Видалити запис №{id}?", Text, MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
        {
            _logger.Info($"Користувач скасував видалення запису #{id}");
            return;
        }
        _db.Delete(id);
    }

    private void MarkSelectedPaid()
    {
        if (SelectedId() is not int id) return;
        _db.MarkAsPaid(id);
    }

    private void ShowStatistics()
    {
        if (_statisticsForm is null || _statisticsForm.IsDisposed)
            _statisticsForm = new StatisticsForm();
        _statisticsForm.Show();
        _statisticsForm.Activate();
    }

    private void ShowLog()
    {
        if (_logForm is null || _logForm.IsDisposed)
            _logForm = new LogViewerForm();
        _logForm.Show();
        _logForm.Activate();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        _logger.Info("Закрито головну форму");
        base.OnFormClosing(e);
    }
}
