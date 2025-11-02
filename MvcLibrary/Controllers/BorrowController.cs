using Microsoft.AspNetCore.Mvc;
using MvcLibrary.Models;

namespace MvcLibrary.Controllers
{
    public class BorrowController : Controller
    {
        private static List<Borrow> _borrows = new ();
        private static List<Book>_books = BooksController._books;
        private static List<Member>_members = MembersController._members;
        public IActionResult Index()
        {
            return View(_borrows);
        }
        [HttpGet]
        public IActionResult BorrowBook()
        {
            ViewBag.Books = _books.Where(b => b.IsAvailable).ToList();
            ViewBag.Members = _members;
            return View();
        }
        [HttpPost]
        public IActionResult BorrowBook(int bookId,int memberId)
        {
            var book = _books.Find(b => b.Id == bookId);
            var member = _members.Find(m => m.Id == memberId);
            if(book == null || member==null || !book.IsAvailable)
            {
                return BadRequest("The information is not valid!");
            }
             book.IsAvailable = false;

            var borrow = new Borrow()
            {
                Id = _borrows.Count + 1,
                BookId = book.Id,
                BookTitle = book.Title,
                MemberId = member.Id,
                MemberName = member.FullName,
                BorrowDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(7)
            }; 
            _borrows.Add(borrow);
            return RedirectToAction("Index");
        } 
        public IActionResult ReturnBook(int id)
        {
            var borrow = _borrows.Find(bor => bor.Id == id);
            if(borrow == null)
            {
                return NotFound();
            }
            borrow.IsReturned = true;
            borrow.ReturnDate = DateTime.Now;
            if(DateTime.Now > borrow.DueDate)
            {
                var DaysLate = (DateTime.Now - borrow.DueDate).Days;
                borrow.Fine = DaysLate*5000;

                var book = _books.Find(b => b.Id == borrow.BookId);
                if(book != null)
                {
                    book.IsAvailable = true;
                }
            }
                return RedirectToAction("Index");
        }
    }
}
