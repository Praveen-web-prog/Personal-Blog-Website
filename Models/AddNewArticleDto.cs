namespace Personal_Blog_Api1.Models
{
    public class AddNewArticleDto
    {
        public string ArticleTitle { get; set; } = string.Empty;
        public string Date { get; set; }
        public string Content { get; set; } = string.Empty;
    }
}
