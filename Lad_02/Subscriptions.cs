namespace Laboratorna2
{
    public class DomesticSubscription : ISubscription
    {
        public decimal MonthlyFee => 100.00m;
        public int MinimumPeriodMonths => 1;
        public List<string> Channels => new List<string> { "Новини", "Кіно" };

        public void PrintDetails() =>
            Console.WriteLine($"[Domestic] Ціна: {MonthlyFee} грн, Термін: {MinimumPeriodMonths} міс.");
    }

    public class EducationalSubscription : ISubscription
    {
        public decimal MonthlyFee => 50.00m;
        public int MinimumPeriodMonths => 3;
        public List<string> Channels => new List<string> { "Discovery", "Курси" };

        public void PrintDetails() =>
            Console.WriteLine($"[Educational] Ціна: {MonthlyFee} грн, Термін: {MinimumPeriodMonths} міс.");
    }

    public class PremiumSubscription : ISubscription
    {
        public decimal MonthlyFee => 300.00m;
        public int MinimumPeriodMonths => 12;
        public List<string> Channels => new List<string> { "4K", "Спорт", "Netflix" };

        public void PrintDetails() =>
            Console.WriteLine($"[Premium] Ціна: {MonthlyFee} грн, Термін: {MinimumPeriodMonths} міс.");
    }
}