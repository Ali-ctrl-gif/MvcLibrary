using Microsoft.AspNetCore.Mvc;
using MvcLibrary.Models;

namespace MvcLibrary.Controllers
{
    public class BooksController : Controller
    {
        public static List<Book>_books=new()
        {
            new Book{Id = 1 , Title = "Clean Code",Genre = "Programming" , Year = 2008},
            new Book{Id = 2 , Title = "1984",Genre = "Novel" , Year = 1949}
        };
        public IActionResult Index()
        {
            return View(_books);
        }
        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Add(Book book)
        {
            book.Id = _books.Count+1;
            _books.Add(book);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var book = _books.Find(i => i.Id == id);
            return View(book);
        }
        [HttpPost]
        public IActionResult Edit(Book Updated)
        {
            var book = _books.Find(j => j.Id == Updated.Id);
            if(book != null)
            {
                book.Title = Updated.Title;
                book.Year = Updated.Year;
                book.Genre = Updated.Genre;
                book.IsAvailable = Updated.IsAvailable;
            }
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var book = _books.Find(b => b.Id == id);
            if(book == null)
            {
                return NotFound();
            }
            return View(book);
        }
        [HttpPost,ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var book = _books.Find(b => b.Id ==id);
            if(book != null)
            {
                _books.Remove(book);
            }
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Details(int id)
        {
            var book = _books.Find(b =>b.Id == id);
            return book == null ? NotFound() : View(book);
            {
                
            }
        }
    }
}
