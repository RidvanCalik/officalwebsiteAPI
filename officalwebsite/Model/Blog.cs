
namespace officalwebsite.Model
{

    public class Blog
    {
        public int BlogID { get; set; }
        public required string SubTitle { get; set; }
        public required string Title { get; set; }
        public required string ThumbnailPath { get; set; }
        public required string Content { get; set; }

    }

}
