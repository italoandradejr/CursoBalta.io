
using OO.SharedContext;

namespace OO.SubscripitionContext
{
    public class Subscription: BaseNoti
    {
        public Plan plan { get; set; }
        public DateTime? EndDate { get; set; }

        public bool IsInactive => EndDate <= DateTime.Now;
    } 
}