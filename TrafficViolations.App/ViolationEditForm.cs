using Lab3;

namespace TrafficViolations.App;

/// <summary>Форма додавання / редагування порушення.</summary>
public class ViolationEditForm : Form
{
    private readonly DbManager _db = DbManager.Instance;
    private readonly Logger _logger = Logger.Instance;

    private readonly Violation? _original;

    private readonly DateTimePicker _date = new()
    {
        Format = DateTimePickerFormat.Custom,
        CustomFormat = "dd.MM.yyyy HH:mm",
        Dock = DockStyle.Fill
    };
    private readonly TextBox _driver = new() { Dock = DockStyle.Fill };
    private readonly TextBox _license = new() { Dock = DockStyle.Fill, CharacterCasing = CharacterCasing.Upper };
    private readonly TextBox _plate = new() { Dock = DockStyle.Fill, CharacterCasing = CharacterCasing.Upper };
    private readonly ComboBox _type = new() { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox _location = new() { Dock = DockStyle.Fill };
    private readonly NumericUpDown _fine = new()
    {
        Dock = DockStyle.Fill, Maximum = 1_000_000, DecimalPlaces = 2, ThousandsSeparator = true
    };
    private readonly TextBox _inspector = new() { Dock = DockStyle.Fill };
    private readonly CheckBox _paid = new() { Text = "Штраф сплачено", Dock = DockStyle.Fill };

    private sealed record TypeItem(ViolationType Type)
    {
        public override string ToString() => Type.GetName();
    }

    public ViolationEditForm(Violation? violation)
    {
        _original = violation;

        Text = violation is null ? "Нове порушення" : $"Редагування порушення №{violation.Id}";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        Width = 560;
        Height = 470;

        foreach (var t in Enum.GetValues<ViolationType>())
            _type.Items.Add(new TypeItem(t));
        _type.SelectedIndexChanged += (_, _) =>
        {
            // Підставляємо штраф за замовчуванням для обраного типу.
            if (_type.SelectedItem is TypeItem item)
                _fine.Value = item.Type.GetDefaultFine();
        };

        var table = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            Padding = new Padding(12),
        };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        AddRow(table, "Дата і час:", _date);
        AddRow(table, "ПІБ водія:", _driver);
        AddRow(table, "Посвідчення водія:", _license);
        AddRow(table, "Номерний знак:", _plate);
        AddRow(table, "Тип порушення:", _type);
        AddRow(table, "Місце:", _location);
        AddRow(table, "Штраф, грн:", _fine);
        AddRow(table, "Інспектор:", _inspector);
        AddRow(table, "", _paid);

        var ok = new Button { Text = "Зберегти", Width = 110, Height = 32 };
        var cancel = new Button { Text = "Скасувати", Width = 110, Height = 32, DialogResult = DialogResult.Cancel };
        ok.Click += (_, _) => Save();
        AcceptButton = ok;
        CancelButton = cancel;

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            FlowDirection = FlowDirection.RightToLeft,
            Height = 48,
            Padding = new Padding(8)
        };
        buttons.Controls.Add(cancel);
        buttons.Controls.Add(ok);

        Controls.Add(table);
        Controls.Add(buttons);
        Controls.Add(SingletonStatus.Create("Форма запису"));

        FillFields();
    }

    private static void AddRow(TableLayoutPanel table, string caption, Control control)
    {
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        table.Controls.Add(new Label { Text = caption, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft });
        table.Controls.Add(control);
    }

    private void FillFields()
    {
        if (_original is null)
        {
            _date.Value = DateTime.Now;
            _type.SelectedIndex = 0;
            return;
        }

        _date.Value = _original.Date;
        _driver.Text = _original.DriverName;
        _license.Text = _original.LicenseNumber;
        _plate.Text = _original.CarPlate;
        _type.SelectedIndex = (int)_original.Type;
        _fine.Value = _original.Fine; // після SelectedIndex, щоб не затерти суму
        _location.Text = _original.Location;
        _inspector.Text = _original.Inspector;
        _paid.Checked = _original.IsPaid;
    }

    private void Save()
    {
        var v = _original?.Clone() ?? new Violation();
        v.Date = _date.Value;
        v.DriverName = _driver.Text.Trim();
        v.LicenseNumber = _license.Text.Trim();
        v.CarPlate = _plate.Text.Trim().Replace(" ", "");
        v.Type = ((TypeItem)_type.SelectedItem!).Type;
        v.Location = _location.Text.Trim();
        v.Fine = _fine.Value;
        v.Inspector = _inspector.Text.Trim();
        v.IsPaid = _paid.Checked;

        try
        {
            if (_original is null)
                _db.Add(v);
            else
                _db.Update(v);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (ArgumentException ex)
        {
            _logger.Warning($"Помилка введення даних: {ex.Message}");
            MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        if (DialogResult != DialogResult.OK)
            _logger.Info($"Форму «{Text}» закрито без збереження");
        base.OnFormClosed(e);
    }
}
