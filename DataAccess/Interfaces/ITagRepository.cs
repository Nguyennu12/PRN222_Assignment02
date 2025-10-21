using BusinessObjects;
using System.Collections.Generic;

namespace Repository.Interfaces
{
    public interface ITagRepository
    {
        List<Tag> GetAllTags();
    }
}