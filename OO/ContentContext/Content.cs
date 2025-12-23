using OO.SharedContext;

namespace OO.ContentContext
{
    public abstract class Content : BaseNoti
    {

        public Content(string title, string url)
        {
            
            Title = title;
            Url = url;
        }

        
        public string Title { get; set; }
        public string Url { get; set; }
    }
}