using System.Diagnostics;
using Lab3;

namespace TrafficViolations.App;

/// <summary>Перегляд журналу операцій. Нові записи з'являються одразу, бо Logger один на всю програму.</summary>
public class LogViewerForm : Form
{
    private readonly Logger _logger = Logger.Instance;

    private readonly TextBox _text = new()
    {
        Dock = DockStyle.Fill,
        Multiline = true,
        ReadOnly = true,
        ScrollBars = ScrollBars.Both,
        WordWrap = false,
        Font = new Font("Consolas", 9.5f),
        BackColor = SystemColors.Window
    };

    public LogViewerForm()
    {
        Text = "Журнал операцій";
        Width = 900;
        Height = 500;
        StartPosition = FormStartPosition.CenterParent;

        var tools = new ToolStrip { GripStyle = ToolStripGripStyle.Hidden };
        tools.Items.Add(new ToolStripButton("🔄 Оновити", null, (_, _) => LoadLog()));
        tools.Items.Add(new ToolStripButton("🧹 Очистити", null, (_, _) => ClearLog()));
        tools.Items.Add(new ToolStripButton("📂 Відкрити теку документів", null, (_, _) => OpenFolder()));
        tools.Items.Add(new ToolStripSeparator());
        tools.Items.Add(new ToolStripLabel($"Файл: {_logger.LogFilePath}"));

        Controls.Add(_text);
        Controls.Add(tools);
        Controls.Add(SingletonStatus.Create("Журнал"));

        _logger.Info("Відкрито журнал операцій");
        LoadLog();

        _logger.EntryWritten += OnEntryWritten;
        FormClosed += (_, _) =>
        {
            _logger.EntryWritten -= OnEntryWritten;
            _logger.Info("Закрито журнал операцій");
        };
    }

    private void OnEntryWritten(string line)
    {
        if (IsDisposed) return;
        if (InvokeRequired) { BeginInvoke(() => OnEntryWritten(line)); return; }
        _text.AppendText(line + Environment.NewLine);
    }

    private void LoadLog()
    {
        _text.Text = _logger.ReadAll();
        _text.SelectionStart = _text.TextLength;
        _text.ScrollToCaret();
    }

    private void ClearLog()
    {
        if (MessageBox.Show("Очистити журнал?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            != DialogResult.Yes) return;
        _logger.Clear();
        LoadLog();
    }

    private void OpenFolder()
    {
        _logger.Info("Відкрито теку документів");
        Process.Start(new ProcessStartInfo(_logger.DocumentSaver.RootDirectory) { UseShellExecute = true });
    }
}
