using OO.ContentContext.Enums;

namespace OO.ContentContext
{
    public class Course : Content
    {
        public Course(string title, string url) : base(title,url) // passa os paramentros para o construtor do content
        {
            Modules = new List<Module>();
        }

        public string Tag { get; set; }
        public IList<Module> Modules { get; set; }
        public int DurationInMinutes { get; set; }
        public EContentLevel Level { get; set; }
    }
}