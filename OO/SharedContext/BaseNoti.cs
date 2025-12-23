using OO.NotificationContext;

namespace OO.SharedContext
{
    public abstract class BaseNoti : Notifiable
    {
        public BaseNoti()
        {
            Id = Guid.NewGuid();
        }

        public Guid Id { get; set; }
    }
}