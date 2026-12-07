# Лабораторна робота №3. Патерн Singleton

**Індивідуальне завдання:** облік порушень правил дорожнього руху.

## Структура рішення

| Проєкт | Тип | Призначення |
|---|---|---|
| `Lab3` | бібліотека класів (**Lab3.dll**) | класи, реалізовані за патерном Singleton, і модель даних |
| `TrafficViolations.App` | Windows Forms | програма з кількома формами, що використовує dll |

### Бібліотека `Lab3.dll`

| Клас | Роль | Використовує |
|---|---|---|
| `DbManager` | глобальна точка доступу до бази даних порушень (`Data/violations.json`) | `Logger` |
| `Logger` | журнал усіх дій користувача (`Documents/operations.log`) | `DocumentSaver` |
| `DocumentSaver` | глобальна точка доступу до репозиторію документів (тека `Documents`) | — |

```
DbManager ──► Logger ──► DocumentSaver ──► файли
```

Кожен клас:
- має `private`-конструктор (створити екземпляр через `new` неможливо);
- надає єдиний екземпляр через статичну властивість `Instance`;
- створюється ліниво й потокобезпечно через `Lazy<T>`;
- зберігає посилання на клас, який використовує (`DbManager._logger`, `Logger._documentSaver`).

```csharp
public sealed class Logger
{
    private static readonly Lazy<Logger> _instance = new(() => new Logger());
    public static Logger Instance => _instance.Value;

    private readonly DocumentSaver _documentSaver;
    private Logger() { _documentSaver = DocumentSaver.Instance; }
    ...
}
```

### Програма `TrafficViolations.App`

Модулі й форми, кожна з яких сама звертається до `DbManager.Instance`, `Logger.Instance`, `DocumentSaver.Instance`:

- `Program` — запуск, логування старту і завершення;
- `SeedData` — заповнення порожньої бази демонстраційними записами;
- `MainForm` — таблиця порушень, пошук, видалення, позначка «сплачено»;
- `ViolationEditForm` — додавання та редагування порушення;
- `StatisticsForm` — статистика і збереження звіту через `DocumentSaver`;
- `LogViewerForm` — перегляд журналу в реальному часі.

Унизу кожної форми є рядок стану з ідентифікаторами трьох об'єктів-одинаків. У всіх формах вони однакові, отже екземпляр у програмі один. Підказка над рядком стану показує також, що `DbManager.Logger` і `Logger.DocumentSaver` посилаються на ті самі екземпляри.

## Запуск

Потрібен .NET 10 SDK і Windows.

```
dotnet run --project TrafficViolations.App
```

Файли бази, журналу та звітів створюються поруч із exe-файлом у теках `Data` і `Documents`.
