using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObjects
{
    [Table("NewsArticle")]
    public class NewsArticle
    {
        [Key]
        [StringLength(20)]
        public string NewsArticleID { get; set; }

        [StringLength(400)]
        public string? NewsTitle { get; set; }

        [Required]
        [StringLength(150)]
        public string Headline { get; set; }

        public DateTime? CreatedDate { get; set; }

        [StringLength(4000)]
        public string? NewsContent { get; set; }

        public bool? NewsStatus { get; set; }

        [ForeignKey("SystemAccount")]
        public short? CreatedByID { get; set; }

        public DateTime? ModifiedDate { get; set; }

        [ForeignKey("Category")]
        public short? CategoryID { get; set; }

        public virtual Category? Category { get; set; }
        public virtual SystemAccount? CreatedBy { get; set; }
        public virtual ICollection<NewsTag> NewsTags { get; set; } = new List<NewsTag>();
    }
}