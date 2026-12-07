using System.Text.Json;
using System.Text.Json.Serialization;

namespace Lab3
{
    /// <summary>
    /// Singleton: глобальна точка доступу до бази даних порушень ПДР.
    /// Усі операції логуються через Logger (DbManager → Logger).
    /// Дані зберігаються у JSON-файлі Data/violations.json.
    /// </summary>
    public sealed class DbManager
    {
        private static readonly Lazy<DbManager> _instance =
            new(() => new DbManager(), LazyThreadSafetyMode.ExecutionAndPublication);

        /// <summary>Єдиний екземпляр класу.</summary>
        public static DbManager Instance => _instance.Value;

        /// <summary>Посилання на клас, який використовує DbManager.</summary>
        private readonly Logger _logger;

        private readonly object _sync = new();
        private readonly List<Violation> _violations;
        private int _nextId;

        private static readonly JsonSerializerOptions _json = new()
        {
            WriteIndented = true,
            Converters = { new JsonStringEnumConverter() }
        };

        public Guid InstanceId { get; } = Guid.NewGuid();

        public string DatabasePath { get; }

        /// <summary>Подія про зміну даних (щоб усі форми оновлювались).</summary>
        public event Action? DataChanged;

        private DbManager()
        {
            _logger = Logger.Instance;

            string dir = Path.Combine(AppContext.BaseDirectory, "Data");
            Directory.CreateDirectory(dir);
            DatabasePath = Path.Combine(dir, "violations.json");

            _violations = LoadFromFile();
            _nextId = _violations.Count == 0 ? 1 : _violations.Max(v => v.Id) + 1;

            _logger.Info($"DbManager: підключено до бази «{DatabasePath}», записів: {_violations.Count}");
        }

        public Logger Logger => _logger;

        // ---------- Читання ----------

        public IReadOnlyList<Violation> GetAll()
        {
            lock (_sync)
                return _violations.Select(v => v.Clone()).ToList();
        }

        public Violation? GetById(int id)
        {
            lock (_sync)
                return _violations.FirstOrDefault(v => v.Id == id)?.Clone();
        }

        /// <summary>Пошук за номером авто, ПІБ або посвідченням водія.</summary>
        public IReadOnlyList<Violation> Search(string text)
        {
            text = text.Trim();
            lock (_sync)
            {
                var result = _violations
                    .Where(v => text.Length == 0
                             || v.CarPlate.Contains(text, StringComparison.OrdinalIgnoreCase)
                             || v.DriverName.Contains(text, StringComparison.OrdinalIgnoreCase)
                             || v.LicenseNumber.Contains(text, StringComparison.OrdinalIgnoreCase))
                    .Select(v => v.Clone())
                    .ToList();

                if (text.Length > 0)
                    _logger.Info($"DbManager: пошук «{text}», знайдено {result.Count}");
                return result;
            }
        }

        // ---------- Зміна даних ----------

        public Violation Add(Violation violation)
        {
            Validate(violation);
            Violation copy;
            lock (_sync)
            {
                copy = violation.Clone();
                copy.Id = _nextId++;
                _violations.Add(copy);
                SaveToFile();
            }
            _logger.Info($"DbManager: додано порушення {copy}");
            DataChanged?.Invoke();
            return copy.Clone();
        }

        public void Update(Violation violation)
        {
            Validate(violation);
            lock (_sync)
            {
                int index = _violations.FindIndex(v => v.Id == violation.Id);
                if (index < 0)
                {
                    _logger.Error($"DbManager: спроба змінити неіснуючий запис #{violation.Id}");
                    throw new KeyNotFoundException($"Запис #{violation.Id} не знайдено.");
                }
                _violations[index] = violation.Clone();
                SaveToFile();
            }
            _logger.Info($"DbManager: змінено порушення {violation}");
            DataChanged?.Invoke();
        }

        public bool Delete(int id)
        {
            Violation? removed;
            lock (_sync)
            {
                removed = _violations.FirstOrDefault(v => v.Id == id);
                if (removed is null)
                {
                    _logger.Warning($"DbManager: запис #{id} для видалення не знайдено");
                    return false;
                }
                _violations.Remove(removed);
                SaveToFile();
            }
            _logger.Info($"DbManager: видалено порушення {removed}");
            DataChanged?.Invoke();
            return true;
        }

        public void MarkAsPaid(int id)
        {
            lock (_sync)
            {
                var v = _violations.FirstOrDefault(x => x.Id == id)
                        ?? throw new KeyNotFoundException($"Запис #{id} не знайдено.");
                v.IsPaid = true;
                SaveToFile();
                _logger.Info($"DbManager: штраф за порушенням #{id} ({v.Fine:N2} грн) сплачено");
            }
            DataChanged?.Invoke();
        }

        // ---------- Статистика ----------

        public ViolationStatistics GetStatistics()
        {
            lock (_sync)
            {
                var stats = new ViolationStatistics
                {
                    Total = _violations.Count,
                    Paid = _violations.Count(v => v.IsPaid),
                    TotalFines = _violations.Sum(v => v.Fine),
                    PaidFines = _violations.Where(v => v.IsPaid).Sum(v => v.Fine),
                    ByType = _violations.GroupBy(v => v.Type)
                                        .ToDictionary(g => g.Key, g => g.Count()),
                    TopOffenders = _violations.GroupBy(v => v.CarPlate)
                                              .Select(g => (g.Key, g.Count()))
                                              .OrderByDescending(x => x.Item2)
                                              .Take(5)
                                              .ToList()
                };
                _logger.Info("DbManager: сформовано статистику");
                return stats;
            }
        }

        // ---------- Службові методи ----------

        private static void Validate(Violation v)
        {
            if (string.IsNullOrWhiteSpace(v.DriverName))
                throw new ArgumentException("Вкажіть ПІБ водія.");
            if (string.IsNullOrWhiteSpace(v.CarPlate))
                throw new ArgumentException("Вкажіть номерний знак.");
            if (v.Fine < 0)
                throw new ArgumentException("Сума штрафу не може бути від'ємною.");
        }

        private List<Violation> LoadFromFile()
        {
            if (!File.Exists(DatabasePath))
                return new List<Violation>();
            try
            {
                string json = File.ReadAllText(DatabasePath);
                return JsonSerializer.Deserialize<List<Violation>>(json, _json) ?? new List<Violation>();
            }
            catch (Exception ex)
            {
                _logger.Error($"DbManager: помилка читання бази: {ex.Message}");
                return new List<Violation>();
            }
        }

        private void SaveToFile()
        {
            File.WriteAllText(DatabasePath, JsonSerializer.Serialize(_violations, _json));
        }
    }

    public class ViolationStatistics
    {
        public int Total { get; init; }
        public int Paid { get; init; }
        public int Unpaid => Total - Paid;
        public decimal TotalFines { get; init; }
        public decimal PaidFines { get; init; }
        public decimal UnpaidFines => TotalFines - PaidFines;
        public Dictionary<ViolationType, int> ByType { get; init; } = new();
        public List<(string CarPlate, int Count)> TopOffenders { get; init; } = new();
    }
}
