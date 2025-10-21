using BusinessObjects;
using DataAccess;
using Microsoft.EntityFrameworkCore;
using Repository.Interfaces;

namespace Repository.Repositories
{
    public class SystemAccountRepository : ISystemAccountRepository
    {
        private readonly FUNewsManagementDbContext _context;

      
        public SystemAccountRepository()
        {
            _context = new FUNewsManagementDbContext();
        }

        public SystemAccount? GetAccount(string email, string password)
        {
            return _context.SystemAccounts.FirstOrDefault(a => a.AccountEmail == email && a.AccountPassword == password);
        }

        public List<SystemAccount> GetAccounts()
        {
            
            return _context.SystemAccounts.Include(a => a.NewsArticles).ToList();
        }

        public void AddAccount(SystemAccount account)
        {
            _context.SystemAccounts.Add(account);
            _context.SaveChanges();
        }

        public void UpdateAccount(SystemAccount account)
        {
            _context.SystemAccounts.Update(account);
            _context.SaveChanges();
        }

        public void DeleteAccount(short accountId)
        {
            var account = GetAccountById(accountId);
            if (account != null)
            {
                _context.SystemAccounts.Remove(account);
                _context.SaveChanges();
            }
        }

        public SystemAccount? GetAccountById(short accountId)
        {
            return _context.SystemAccounts.Find(accountId);
        }
    }
}