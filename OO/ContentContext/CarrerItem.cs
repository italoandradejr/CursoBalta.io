
using System.Runtime.Versioning;
using OO.NotificationContext;
using OO.SharedContext;

namespace OO.ContentContext
{
    public class CareerItem : BaseNoti
    {
        public CareerItem(int order, string title, string description, Course course)
        {

            if(course ==null)
                AddNotification(new Notification("Course", "Curso inválido"));

            Order = order;
            Title = title;
            Description = description;
            Course = course;
        }

        public int Order { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public Course Course { get; set; }
    }
}