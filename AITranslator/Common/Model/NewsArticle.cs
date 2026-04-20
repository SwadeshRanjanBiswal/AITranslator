using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2.Common.Model
{
    public class NewsArticle
    {
        public string Title { get; set; }
        public string Link { get; set; }
        public string Content { get; set; }
        public string Sector { get; set; }
        public string Summary { get; set; }
        public string Importance { get; set; }
        public string InfoSource { get; set; }
        public float relevance_score { get; set; }
        public string is_stock_market_relevant { get; set; }
        
        public DateTime PublicationDate { get; set; }
    }
}
