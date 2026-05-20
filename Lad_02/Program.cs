using Laboratorna2;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== ТЕСТУВАННЯ СИСТЕМИ ПІДПИСОК (Фабричний метод) ===\n");

// 1. Через сайт (створюємо Domestic)
SubscriptionCreator webCreator = new WebSite();
ISubscription sub1 = webCreator.CreateSubscription();
sub1.PrintDetails();

// 2. Через мобільний додаток (створюємо Educational) - ОСЬ ВОНА!
SubscriptionCreator mobileCreator = new MobileApp();
ISubscription sub2 = mobileCreator.CreateSubscription();
sub2.PrintDetails();

// 3. Через дзвінок менеджеру (створюємо Premium)
SubscriptionCreator managerCreator = new ManagerCall();
ISubscription sub3 = managerCreator.CreateSubscription();
sub3.PrintDetails();

Console.WriteLine("\nВсі типи підписок успішно створені!");
Task6_Flyweight.Run();
Console.ReadKey();