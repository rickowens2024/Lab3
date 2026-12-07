namespace Lab3
{
    public enum ViolationType
    {
        Speeding,
        RedLight,
        NoSeatBelt,
        PhoneWhileDriving,
        IllegalParking,
        DrunkDriving,
        NoInsurance,
        WrongOvertaking
    }

    public static class ViolationTypeInfo
    {
        private static readonly Dictionary<ViolationType, (string Name, decimal Fine)> _info = new()
        {
            [ViolationType.Speeding] = ("Перевищення швидкості", 340m),
            [ViolationType.RedLight] = ("Проїзд на червоне світло", 510m),
            [ViolationType.NoSeatBelt] = ("Не пристебнутий ремінь безпеки", 510m),
            [ViolationType.PhoneWhileDriving] = ("Телефон під час руху", 425m),
            [ViolationType.IllegalParking] = ("Неправильне паркування", 340m),
            [ViolationType.DrunkDriving] = ("Керування у стані сп'яніння", 17000m),
            [ViolationType.NoInsurance] = ("Відсутність страхового полісу", 850m),
            [ViolationType.WrongOvertaking] = ("Порушення правил обгону", 680m),
        };

        public static string GetName(this ViolationType type) => _info[type].Name;

        /// <summary>Штраф за замовчуванням, грн.</summary>
        public static decimal GetDefaultFine(this ViolationType type) => _info[type].Fine;
    }

    /// <summary>Запис про порушення ПДР.</summary>
    public class Violation
    {
        public int Id { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public string DriverName { get; set; } = string.Empty;
        public string LicenseNumber { get; set; } = string.Empty;
        public string CarPlate { get; set; } = string.Empty;
        public ViolationType Type { get; set; }
        public string Location { get; set; } = string.Empty;
        public decimal Fine { get; set; }
        public bool IsPaid { get; set; }
        public string Inspector { get; set; } = string.Empty;

        public Violation Clone() => (Violation)MemberwiseClone();

        public override string ToString() =>
            $"#{Id} {Date:dd.MM.yyyy HH:mm} {CarPlate} ({DriverName}) — {Type.GetName()}, {Fine:N2} грн";
    }
}
