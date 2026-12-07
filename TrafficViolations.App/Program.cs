using Lab3;

namespace TrafficViolations.App;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Модуль Program теж звертається до тих самих Singleton-об'єктів.
        Logger.Instance.Info("=== Програму «Облік порушень ПДР» запущено ===");
        Application.ApplicationExit += (_, _) => Logger.Instance.Info("=== Роботу програми завершено ===");
        Application.ThreadException += (_, e) =>
        {
            Logger.Instance.Error($"Необроблена помилка: {e.Exception.Message}");
            MessageBox.Show(e.Exception.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        };

        SeedData.EnsureDemoData();

        Application.Run(new MainForm());
    }
}
