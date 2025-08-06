namespace Personal_Blog_Api1.Models.Entity
{
    public class AddNewArticleEntity
    {
        public Guid Id { get; set; }
        public string ArticleTitle { get; set; } = string.Empty;
        public string Date { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
    }
}
