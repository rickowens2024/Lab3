using System.Text;
using Lab3;

namespace TrafficViolations.App;

/// <summary>Форма статистики. Бере дані з того самого DbManager.Instance і може зберегти звіт через DocumentSaver.</summary>
public class StatisticsForm : Form
{
    private readonly DbManager _db = DbManager.Instance;
    private readonly Logger _logger = Logger.Instance;
    private readonly DocumentSaver _saver = DocumentSaver.Instance;

    private readonly TextBox _text = new()
    {
        Dock = DockStyle.Fill,
        Multiline = true,
        ReadOnly = true,
        ScrollBars = ScrollBars.Vertical,
        Font = new Font("Consolas", 10f),
        BackColor = SystemColors.Window
    };

    public StatisticsForm()
    {
        Text = "Статистика порушень";
        Width = 620;
        Height = 520;
        StartPosition = FormStartPosition.CenterParent;

        var save = new Button { Text = "Зберегти звіт у файл", Dock = DockStyle.Bottom, Height = 36 };
        save.Click += (_, _) => SaveReport();

        Controls.Add(_text);
        Controls.Add(save);
        Controls.Add(SingletonStatus.Create("Статистика"));

        _db.DataChanged += RefreshReport;
        FormClosed += (_, _) =>
        {
            _db.DataChanged -= RefreshReport;
            _logger.Info("Закрито форму статистики");
        };

        _logger.Info("Відкрито форму статистики");
        RefreshReport();
    }

    private void RefreshReport()
    {
        _text.Text = BuildReport();
    }

    private string BuildReport()
    {
        var s = _db.GetStatistics();
        var sb = new StringBuilder();
        sb.AppendLine($"Звіт сформовано: {DateTime.Now:dd.MM.yyyy HH:mm}");
        sb.AppendLine(new string('─', 56));
        sb.AppendLine($"Усього порушень:        {s.Total}");
        sb.AppendLine($"  сплачено:             {s.Paid}");
        sb.AppendLine($"  не сплачено:          {s.Unpaid}");
        sb.AppendLine();
        sb.AppendLine($"Сума штрафів:           {s.TotalFines,12:N2} грн");
        sb.AppendLine($"  надійшло:             {s.PaidFines,12:N2} грн");
        sb.AppendLine($"  заборгованість:       {s.UnpaidFines,12:N2} грн");
        sb.AppendLine();
        sb.AppendLine("За типами порушень:");
        foreach (var (type, count) in s.ByType.OrderByDescending(x => x.Value))
            sb.AppendLine($"  {type.GetName(),-36} {count,4}");
        sb.AppendLine();
        sb.AppendLine("Найчастіші порушники (номер авто):");
        foreach (var (plate, count) in s.TopOffenders)
            sb.AppendLine($"  {plate,-36} {count,4}");
        return sb.ToString();
    }

    private void SaveReport()
    {
        string name = $"report_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
        _saver.Save(name, _text.Text);
        _logger.Info($"Збережено звіт статистики: {name}");
        MessageBox.Show($"Звіт збережено:\n{_saver.GetFullPath(name)}", Text,
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
