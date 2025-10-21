using BusinessObjects;
using DataAccess;
using Microsoft.EntityFrameworkCore;
using Repository.Interfaces;

namespace Repository.Repositories
{
    public class NewsArticleRepository : INewsArticleRepository
    {
        private readonly FUNewsManagementDbContext _context;

        public NewsArticleRepository(FUNewsManagementDbContext context)
        {
            _context = context;
        }

        public void SaveArticle(NewsArticle article)
        {
            _context.NewsArticles.Add(article);
            _context.SaveChanges();
        }

        public void UpdateArticle(NewsArticle articleFromForm)
        {
            var existingArticle = _context.NewsArticles.Find(articleFromForm.NewsArticleID);
            if (existingArticle != null)
            {
                existingArticle.NewsTitle = articleFromForm.NewsTitle;
                existingArticle.Headline = articleFromForm.Headline;
                existingArticle.NewsContent = articleFromForm.NewsContent;
                existingArticle.CategoryID = articleFromForm.CategoryID;
                existingArticle.NewsStatus = articleFromForm.NewsStatus;
                existingArticle.ModifiedDate = DateTime.Now;
                _context.SaveChanges();
            }
        }

        public List<NewsArticle> GetNewsArticles()
        {
            return _context.NewsArticles
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .OrderByDescending(n => n.CreatedDate)
                .ToList();
        }

        public NewsArticle? GetNewsArticleById(string id)
        {
            return _context.NewsArticles.AsNoTracking()
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .FirstOrDefault(x => x.NewsArticleID.Equals(id));
        }

        public void DeleteArticle(string articleId)
        {
            var article = _context.NewsArticles.Find(articleId);
            if (article != null)
            {
                _context.NewsArticles.Remove(article);
                _context.SaveChanges();
            }
        }

        public List<NewsArticle> GetNewsArticlesByPeriod(DateTime startDate, DateTime endDate)
        {
            return _context.NewsArticles
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .Where(n => n.CreatedDate >= startDate && n.CreatedDate <= endDate.AddDays(1).AddTicks(-1))
                .OrderByDescending(n => n.CreatedDate)
                .ToList();
        }
        public List<NewsArticle> Search(string searchTerm)
        {
            return _context.NewsArticles
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .Where(n => n.NewsTitle.Contains(searchTerm) || n.Headline.Contains(searchTerm))
                .OrderByDescending(n => n.CreatedDate)
                .ToList();
        }
    }
}