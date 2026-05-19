namespace Laboratorna2
{
    // Абстрактний батько для всіх способів підписки
    public abstract class SubscriptionCreator
    {
        public abstract ISubscription CreateSubscription();
    }

    public class WebSite : SubscriptionCreator
    {
        public override ISubscription CreateSubscription() => new DomesticSubscription();
    }

    public class MobileApp : SubscriptionCreator
    {
        public override ISubscription CreateSubscription() => new EducationalSubscription();
    }

    public class ManagerCall : SubscriptionCreator
    {
        public override ISubscription CreateSubscription() => new PremiumSubscription();
    }
}