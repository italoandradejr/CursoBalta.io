namespace OO.ContentContext
{
    public class Career : Content
    {
        public Career(string title, string url) : base(title,url) // passa os paramentros para o construtor do content
        {
            Items = new List<CareerItem>(); // inicia a lista, sempre de ser iniciada
        }
        public IList<CareerItem> Items { get; set; } // instancia um lista
        public int TotalCourses
        {
            get
            {
                return Items.Count;
            }
        }
    }
}