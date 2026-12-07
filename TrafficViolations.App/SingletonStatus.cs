using System.Runtime.CompilerServices;
using Lab3;

namespace TrafficViolations.App;

/// <summary>
/// Рядок стану, який кожна форма додає собі знизу.
/// Показує ідентифікатори Singleton-об'єктів, отриманих у цій формі:
/// вони однакові в усіх формах, тобто екземпляр справді один.
/// </summary>
internal static class SingletonStatus
{
    public static StatusStrip Create(string formName)
    {
        var db = DbManager.Instance;
        var logger = Logger.Instance;
        var saver = DocumentSaver.Instance;

        var label = new ToolStripStatusLabel
        {
            Text = $"{formName}:  DbManager #{Id(db)}   |   Logger #{Id(logger)}   |   DocumentSaver #{Id(saver)}",
            ToolTipText =
                $"DbManager.InstanceId = {db.InstanceId}\n" +
                $"Logger.InstanceId = {logger.InstanceId}\n" +
                $"DocumentSaver.InstanceId = {saver.InstanceId}\n\n" +
                $"DbManager → Logger: {ReferenceEquals(db.Logger, logger)}\n" +
                $"Logger → DocumentSaver: {ReferenceEquals(logger.DocumentSaver, saver)}"
        };

        var strip = new StatusStrip { ShowItemToolTips = true };
        strip.Items.Add(label);
        return strip;
    }

    private static string Id(object o) => RuntimeHelpers.GetHashCode(o).ToString("X8");
}
