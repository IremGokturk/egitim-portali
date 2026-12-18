using Internet_1.Models;

namespace Internet_1.Mappings
{
    public static class AnnouncementMapper
    {
        public static Announcement ToAnnouncement(string date, string text)
        {
            var news = new Announcement();
            news.NewsDate = date;
            news.Text = text;
            news.Color = "primary";
            return news;
        }
    }
}
