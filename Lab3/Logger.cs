namespace Lab3
{
    public enum LogLevel
    {
        Info,
        Warning,
        Error
    }

    /// <summary>
    /// Singleton: журнал операцій користувача.
    /// Записи зберігаються у файл через DocumentSaver (Logger → DocumentSaver).
    /// </summary>
    public sealed class Logger
    {
        private static readonly Lazy<Logger> _instance =
            new(() => new Logger(), LazyThreadSafetyMode.ExecutionAndPublication);

        /// <summary>Єдиний екземпляр класу.</summary>
        public static Logger Instance => _instance.Value;

        /// <summary>Посилання на клас, який використовує Logger.</summary>
        private readonly DocumentSaver _documentSaver;

        public const string LogFileName = "operations.log";

        public Guid InstanceId { get; } = Guid.NewGuid();

        /// <summary>Подія для оновлення журналу у відкритих формах.</summary>
        public event Action<string>? EntryWritten;

        private Logger()
        {
            _documentSaver = DocumentSaver.Instance;
        }

        public DocumentSaver DocumentSaver => _documentSaver;

        public string LogFilePath => _documentSaver.GetFullPath(LogFileName);

        public void Log(string message, LogLevel level = LogLevel.Info)
        {
            string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{level,-7}] {message}";
            _documentSaver.Append(LogFileName, line + Environment.NewLine);
            EntryWritten?.Invoke(line);
        }

        public void Info(string message) => Log(message, LogLevel.Info);
        public void Warning(string message) => Log(message, LogLevel.Warning);
        public void Error(string message) => Log(message, LogLevel.Error);

        /// <summary>Увесь журнал як текст.</summary>
        public string ReadAll() => _documentSaver.Load(LogFileName);

        public void Clear()
        {
            _documentSaver.Save(LogFileName, string.Empty);
            Info("Журнал очищено");
        }
    }
}
