using ConsoleApp2.Common.Model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2.Common
{
    public static class DatabaseCode
    {
        public static void InsertArticlesIntoDatabase(List<NewsArticle> articles)
        {
            string connectionString = "Data Source=SWADESH-PC\\SQLEXPRESS;Initial Catalog=StockNews;Integrated Security=True";
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                foreach (var article in articles)
                {
                    var command = new SqlCommand(@"
                    IF NOT EXISTS (SELECT 1 FROM NewsArticles WHERE Title = @Title AND Link = @Link)
                    BEGIN
                        INSERT INTO NewsArticles (Title, Link, Sector, Summary, PublicationDate, Importance, InfoSource) VALUES (@Title, @Link, @Sector, @Summary, @PublicationDate, @Importance, @InfoSource)
                    END", connection);

                    command.Parameters.AddWithValue("@Title", PathSanitizer.SanitizeFilePath(article.Title));
                    command.Parameters.AddWithValue("@Link", article.Link);
                    command.Parameters.AddWithValue("@Sector", article.Sector);
                    command.Parameters.AddWithValue("@Summary", article?.Summary ?? "");
                    command.Parameters.AddWithValue("@PublicationDate", article.PublicationDate);
                    command.Parameters.AddWithValue("@Importance", article.Importance ?? "");
                    command.Parameters.AddWithValue("@InfoSource", article.InfoSource ?? "");
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
