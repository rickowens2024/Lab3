using Lab3;

namespace TrafficViolations.App;

/// <summary>Окремий модуль, який наповнює базу демонстраційними даними через DbManager.Instance.</summary>
internal static class SeedData
{
    public static void EnsureDemoData()
    {
        var db = DbManager.Instance;
        if (db.GetAll().Count > 0)
            return;

        Logger.Instance.Info("База порожня — додаються демонстраційні записи");

        db.Add(new Violation
        {
            Date = DateTime.Today.AddDays(-5).AddHours(9.5),
            DriverName = "Петренко Іван Олегович",
            LicenseNumber = "ВХК123456",
            CarPlate = "АА1234ВС",
            Type = ViolationType.Speeding,
            Location = "м. Київ, просп. Перемоги, 40",
            Fine = ViolationType.Speeding.GetDefaultFine(),
            Inspector = "Коваленко О.М.",
            IsPaid = true
        });
        db.Add(new Violation
        {
            Date = DateTime.Today.AddDays(-2).AddHours(18.25),
            DriverName = "Шевчук Марія Петрівна",
            LicenseNumber = "ВХМ654321",
            CarPlate = "КА7777ІК",
            Type = ViolationType.RedLight,
            Location = "м. Київ, вул. Хрещатик / Б. Хмельницького",
            Fine = ViolationType.RedLight.GetDefaultFine(),
            Inspector = "Бондар С.В."
        });
        db.Add(new Violation
        {
            Date = DateTime.Today.AddDays(-1).AddHours(13),
            DriverName = "Петренко Іван Олегович",
            LicenseNumber = "ВХК123456",
            CarPlate = "АА1234ВС",
            Type = ViolationType.IllegalParking,
            Location = "м. Київ, вул. Саксаганського, 12",
            Fine = ViolationType.IllegalParking.GetDefaultFine(),
            Inspector = "Коваленко О.М."
        });
    }
}
