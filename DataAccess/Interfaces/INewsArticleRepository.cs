using BusinessObjects;

namespace Repository.Interfaces
{
    public interface INewsArticleRepository
    {
        List<NewsArticle> GetNewsArticles();
        void SaveArticle(NewsArticle article);
        void DeleteArticle(string articleId);
        void UpdateArticle(NewsArticle article);
        NewsArticle? GetNewsArticleById(string id);
        List<NewsArticle> GetNewsArticlesByPeriod(DateTime startDate, DateTime endDate);
        List<NewsArticle> Search(string searchTerm);
    }
}