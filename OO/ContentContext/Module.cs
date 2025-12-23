
using OO.SharedContext;

namespace OO.ContentContext
{
    public class Module : BaseNoti
    {
        public Module()
        {
            Lectures = new List<Lecture>();
        }

        public int Order { get; set; }
        public string Title { get; set; }

        public IList<Lecture> Lectures { get; set; }
    }

}