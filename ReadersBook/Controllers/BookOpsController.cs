using Microsoft.AspNetCore.Mvc;
using DataAccessLayer.IRepository;
using DataAccessLayer.Models;

namespace ReadersBook.Controllers
{
    public class BookOpsController : Controller
    {
        public readonly IBookDetail _bookDetail;
        public BookOpsController(IBookDetail bookDetail)
        {
            _bookDetail = bookDetail;
        }

        [HttpGet]
        public async Task<IActionResult> ViewAllBooks()
        {
            var res = await _bookDetail.ViewAllBooks();
            return View(res);
        }
        [HttpGet]
        public async Task<IActionResult> AddBook()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> AddBook(BookDetail book)
        {
            var res = new BookDetail
            {
                BookName = book.BookName,
                Genre = book.Genre,
                AvailabilityStatus = book.AvailabilityStatus
            };
            await _bookDetail.AddBook(res);
            return RedirectToAction("ViewAllBooks");

        }
        [HttpGet]
        public async Task<IActionResult> RemoveBook(int Id)
        {
            var res = await _bookDetail.ViewBookById(Id);
            return View(res);
        }
        [HttpPost, ActionName("RemoveBook")]
        public async Task<IActionResult> RemoveBookConfirmed(int Id)
        {
            await _bookDetail.RemoveBook(Id);
            return RedirectToAction("ViewAllBooks");
        }
    }
}
