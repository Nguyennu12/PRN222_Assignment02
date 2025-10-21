using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObjects
{
    public class NewsTag
    {
        [ForeignKey("NewsArticle")]
        public string NewsArticleID { get; set; }

        [ForeignKey("Tag")]
        public int TagID { get; set; }

        public virtual NewsArticle NewsArticle { get; set; }
        public virtual Tag Tag { get; set; }
    }
}
