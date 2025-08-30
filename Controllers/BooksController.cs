using BookstoreApp.DAL;
using BookstoreApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace BookstoreApp.Controllers
{
    public class BooksController : Controller
    {
        private readonly BookDataAccessLayer _db;

        public BooksController(BookDataAccessLayer db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            var books = _db.GetAllBooks();
            return View(books);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Book book)
        {
            _db.AddBook(book);
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var book = _db.GetBookById(id);
            return View(book);
        }

        [HttpPost]
        public IActionResult Edit(Book book)
        {
            _db.UpdateBook(book);
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var book = _db.GetBookById(id);
            return View(book);
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            _db.DeleteBook(id);
            return RedirectToAction("Index");
        }
    }
}