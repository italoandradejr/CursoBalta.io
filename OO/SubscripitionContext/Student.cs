using OO.NotificationContext;
using OO.SharedContext;

namespace OO.SubscripitionContext
{
    public class Student : BaseNoti
    {

        public Student()
        {
            Subscriptions = new List<Subscription>();
        }

        public string Nome { get; set; }
        public string Email { get; set; }
        public User user { get; set; }

        public IList<Subscription> Subscriptions { get; set; }

        public void CreateSubscription(Subscription subscription)
        {
            if (IsPremium)
            {
                AddNotification(new Notification("Premium", "Aluno já tem uma assintura"));
                return;
            }

            Subscriptions.Add(subscription);
        }

        public bool IsPremium => Subscriptions.Any(x => !x.IsInactive);
    }
}