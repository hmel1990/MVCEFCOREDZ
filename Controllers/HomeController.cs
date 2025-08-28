using System.Diagnostics;
using System.Xml.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVCEFCOREDZ.Data;
using MVCEFCOREDZ.Models;
using MVCEFCOREDZ.ViewModel;

namespace MVCEFCOREDZ.Controllers
{
    
    public class HomeController : Controller
    {
        private readonly ApplicationContext _context;
        public HomeController(ApplicationContext context)
        {
            _context = context;
        }

        //================================================================================
        public async Task <IActionResult> Index()
        {
            var books = await _context.Books.Include(b=>b.Coments).ToListAsync();
            return View(books);
        }

        //================================================================================

        public async Task<IActionResult> Details(int id)
        {
            var book = await _context.Books
                .Include(b => b.Coments)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book == null)
            {
                return NotFound();
            }

            return View(new DetailsViewModel { Book = book, Coments = book.Coments, BookId = book.Id });

        }

        [HttpPost]
        public async Task <IActionResult> AddComent (DetailsViewModel model)
        {
            if (ModelState.IsValid)
            {
                var coment = new Coments
                {
                    BookId = model.BookId,
                    Coment = model.Coment,
                    
                };
                _context.Coments.Add(coment);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof (Details), new { id = model.BookId });
            }

            var book = await _context.Books
                .Include(b => b.Coments)
                .FirstOrDefaultAsync(b => b.Id == model.BookId);

            var detailsViewModel = new DetailsViewModel
            {
                Book = book,
                Coments = book?.Coments,
                Coment = model.Coment,
                BookId = book.Id
            };

            return View(nameof(Details), detailsViewModel);



        }

    }
}
