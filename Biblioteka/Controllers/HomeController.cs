using System.Diagnostics;
using Biblioteka.Data;
using Biblioteka.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Biblioteka.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(
            ILogger<HomeController> logger,
            ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var books = await _context.Books
                .Include(b => b.Reader)
                .ToListAsync();

            ViewBag.Readers = await _context.Readers.ToListAsync();

            return View(books);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddBook(Book book)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Моля, въведете коректни данни за книгата.";
                return RedirectToAction(nameof(Index));
            }

            book.IsAvailable = true;
            book.ReaderID = null;

            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Книгата беше добавена успешно.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var book = await _context.Books.FindAsync(id);

            if (book == null)
            {
                TempData["ErrorMessage"] = "Книгата не беше намерена.";
                return NotFound();
            }

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Книгата беше премахната успешно.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReader(Reader reader)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Моля, въведете коректни данни за читателя. Проверете и формата на класа.";
                return RedirectToAction(nameof(Index));
            }

            _context.Readers.Add(reader);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Читателят беше добавен успешно.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteReader(int id)
        {
            var reader = await _context.Readers.FindAsync(id);

            if (reader == null)
            {
                TempData["ErrorMessage"] = "Читателят не беше намерен.";
                return NotFound();
            }

            var borrowedBooks = await _context.Books
                .Where(b => b.ReaderID == id)
                .ToListAsync();

            foreach (var book in borrowedBooks)
            {
                book.IsAvailable = true;
                book.ReaderID = null;
            }

            _context.Readers.Remove(reader);

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Читателят беше премахнат успешно.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BorrowBook(int bookId, int readerId)
        {
            var book = await _context.Books.FindAsync(bookId);

            if (book == null)
            {
                TempData["ErrorMessage"] = "Книгата не беше намерена.";
                return NotFound();
            }
            ;

            if (!book.IsAvailable)
            {
                TempData["ErrorMessage"] = "Тази книга вече е заета.";
                return RedirectToAction(nameof(Index));
            }

            var reader = await _context.Readers.FindAsync(readerId);

            if (reader == null)
            {
                TempData["ErrorMessage"] = "Избраният читател не беше намерен.";
                return RedirectToAction(nameof(Index));
            }

            book.IsAvailable = false;
            book.ReaderID = readerId;

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Книгата беше заета успешно.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReturnBook(int id)
        {
            var book = await _context.Books.FindAsync(id);

            if (book == null)
            {
                TempData["ErrorMessage"] = "Книгата не беше намерена.";
                return NotFound();
            }

            book.IsAvailable = true;
            book.ReaderID = null;

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Книгата беше отпусната успешно.";

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}