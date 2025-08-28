using MVCEFCOREDZ.Models;
namespace MVCEFCOREDZ.Data
{
    public class DBinit
    {
        public static async Task InitializeContextAsync(ApplicationContext context)
        {
            if (!context.Books.Any())
            {
                var books = new List<Book>
                {
                    new Book { Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", Genre = "Fiction", Price = 10.99M },
                    new Book { Title = "To Kill a Mockingbird", Author = "Harper Lee", Genre = "Fiction", Price = 8.99M },
                    new Book { Title = "1984", Author = "George Orwell", Genre = "Dystopian", Price = 9.99M }
                };
                await context.Books.AddRangeAsync(books);
                await context.SaveChangesAsync();
            }

            if (!context.Coments.Any())
            {
                var coments = new List<Models.Coments>
                {
                    new Coments { BookId = 1, Coment = "A timeless classic." },
                    new Coments { BookId = 2, Coment = "A thought-provoking novel." },
                    new Coments { BookId = 3, Coment = "A chilling depiction of the future." }
                };
                await context.Coments.AddRangeAsync(coments);
                await context.SaveChangesAsync();
            }
        }
    }
}
