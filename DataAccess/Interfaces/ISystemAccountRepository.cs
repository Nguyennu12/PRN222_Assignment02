using BusinessObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Interfaces
{
    public interface ISystemAccountRepository
    {
      
        SystemAccount? GetAccount(string email, string password);

        
        List<SystemAccount> GetAccounts();

       
        void AddAccount(SystemAccount account);

        
        void UpdateAccount(SystemAccount account);

        
        void DeleteAccount(short accountId);

        
        SystemAccount? GetAccountById(short accountId);
    }
}
