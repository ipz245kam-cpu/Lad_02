namespace Laboratorna2
{
    public interface ISubscription
    {
        decimal MonthlyFee { get; }
        int MinimumPeriodMonths { get; }
        List<string> Channels { get; }
        void PrintDetails(); // Метод для виводу інформації
    }
}