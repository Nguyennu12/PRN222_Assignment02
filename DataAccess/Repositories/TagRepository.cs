using BusinessObjects;
using DataAccess;
using Repository.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace Repository.Repositories
{
    public class TagRepository : ITagRepository
    {
        private readonly FUNewsManagementDbContext _context;

        public TagRepository(FUNewsManagementDbContext context)
        {
            _context = context;
        }

        public List<Tag> GetAllTags()
        {
            return _context.Tags.ToList();
        }
    }
}