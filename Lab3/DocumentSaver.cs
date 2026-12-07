using System.Text;

namespace Lab3
{
    /// <summary>
    /// Singleton: глобальна точка доступу до репозиторію для збереження документів.
    /// Усі файли зберігаються в одній теці (RootDirectory).
    /// </summary>
    public sealed class DocumentSaver
    {
        // Lazy<T> гарантує потокобезпечне "ліниве" створення єдиного екземпляра.
        private static readonly Lazy<DocumentSaver> _instance =
            new(() => new DocumentSaver(), LazyThreadSafetyMode.ExecutionAndPublication);

        /// <summary>Єдиний екземпляр класу.</summary>
        public static DocumentSaver Instance => _instance.Value;

        private readonly object _sync = new();

        /// <summary>Тека, в якій зберігаються всі документи.</summary>
        public string RootDirectory { get; }

        /// <summary>Ідентифікатор екземпляра (для демонстрації, що він єдиний).</summary>
        public Guid InstanceId { get; } = Guid.NewGuid();

        // Приватний конструктор: створити об'єкт ззовні неможливо.
        private DocumentSaver()
        {
            RootDirectory = Path.Combine(AppContext.BaseDirectory, "Documents");
            Directory.CreateDirectory(RootDirectory);
        }

        /// <summary>Повний шлях до документа в репозиторії.</summary>
        public string GetFullPath(string documentName)
        {
            if (string.IsNullOrWhiteSpace(documentName))
                throw new ArgumentException("Назва документа не може бути порожньою.", nameof(documentName));

            // Захист від виходу за межі репозиторію (../../file).
            return Path.Combine(RootDirectory, Path.GetFileName(documentName));
        }

        /// <summary>Зберегти (перезаписати) документ.</summary>
        public void Save(string documentName, string content)
        {
            lock (_sync)
                File.WriteAllText(GetFullPath(documentName), content, Encoding.UTF8);
        }

        /// <summary>Дописати текст у кінець документа.</summary>
        public void Append(string documentName, string content)
        {
            lock (_sync)
                File.AppendAllText(GetFullPath(documentName), content, Encoding.UTF8);
        }

        /// <summary>Прочитати документ (порожній рядок, якщо його немає).</summary>
        public string Load(string documentName)
        {
            lock (_sync)
            {
                string path = GetFullPath(documentName);
                return File.Exists(path) ? File.ReadAllText(path, Encoding.UTF8) : string.Empty;
            }
        }

        public bool Exists(string documentName) => File.Exists(GetFullPath(documentName));

        /// <summary>Список усіх документів у репозиторії.</summary>
        public IReadOnlyList<string> ListDocuments() =>
            Directory.GetFiles(RootDirectory).Select(Path.GetFileName).OfType<string>().ToList();
    }
}
